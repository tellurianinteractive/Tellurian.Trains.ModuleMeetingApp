using System.Reflection;

namespace Tellurian.Trains.MeetingApp.Clocks.Implementations;

public sealed partial class ClockServer : IDisposable, IClock
{
    // The clock checks this often for a new fast minute, so minute changes come within this time of the exact one.
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);

    private readonly ClockServerOptions Options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ClockServer> Logger;
    private readonly ITimer ClockTimer;
    // Guards the clock's state, changed by the timer and by requests. Re-entrant, so locked members can call each other.
    private readonly Lock _stateLock = new();
    private readonly Lock _usersLock = new();
    private readonly List<User> Clients = [];
    private long _lastTickTimestamp;
    public event EventHandler? OnUpdate;

    public static Version? ServerVersion => Assembly.GetAssembly(typeof(ClockServer))?.GetName().Version;

    public ClockServer(IOptions<ClockServerOptions> options, TimeProvider timeProvider, ILogger<ClockServer> logger)
    {
        Options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        ClockTimer = _timeProvider.CreateTimer(_ => OnTimer(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        Name = Options.Name;
        AdministratorPassword = Options.Password;
        UserPassword = string.Empty;
        UpdateSettings(Options.AsSettings());
        Elapsed = TimeSpan.Zero;
        LogCreated(Name);
    }
    public string Name { get; internal set; }
    public TimeSpan UtcOffset => TimeZoneInfo.FindSystemTimeZoneById(Options.TimeZoneId).GetUtcOffset(UtcNow);
    public Settings Settings
    {
        get
        {
            using var scope = _stateLock.EnterScope();
            return this.AsSettings();
        }
        set => UpdateSettings(value);
    }

    public Status Status
    {
        get
        {
            using var scope = _stateLock.EnterScope();
            return this.AsStatus();
        }
    }

    public ClockEventSnapshot EventSnapshot
    {
        get
        {
            using var scope = _stateLock.EnterScope();
            return this.AsEventSnapshot();
        }
    }

    public IEnumerable<User> ClockUsers
    {
        get
        {
            using var scope = _usersLock.EnterScope();
            return [.. Clients];
        }
    }

    public DateTimeOffset LastAccessedTime
    {
        get
        {
            using var scope = _usersLock.EnterScope();
            return Clients.Count > 0 ? Clients.Max(c => c.LastUsedTime) : UtcNow;
        }
    }
    internal DateTimeOffset UtcNow => _timeProvider.GetUtcNow();

    public bool IsUser(string? password) =>
        string.IsNullOrWhiteSpace(UserPassword) && string.IsNullOrWhiteSpace(password) ||
        IsAdministrator(password) ||
        !string.IsNullOrWhiteSpace(password) && password.Equals(UserPassword, StringComparison.OrdinalIgnoreCase);

    private bool IsStoppingUser(string? userName, string? password) =>
        IsUser(password) &&
        !string.IsNullOrWhiteSpace(userName) && userName.Equals(StoppingUser, StringComparison.OrdinalIgnoreCase);

    public bool IsAdministrator(string? password) =>
        !string.IsNullOrWhiteSpace(password) && password.Equals(AdministratorPassword, StringComparison.OrdinalIgnoreCase);

    internal bool IsPaused { get; private set; }
    internal bool IsBreak { get; private set; }
    internal bool IsRunning { get; private set; }
    internal bool IsRealtime { get; private set; }
    internal bool IsCompleted => Elapsed >= Duration;
    internal Message Message { get; private set; } = new Message();
    internal bool ShowRealTimeWhenPaused { get; private set; }
    internal double Speed { get;  set; }
    internal PauseReason PauseReason { get; private set; }
    internal StopReason StopReason { get; private set; }
    internal string? StoppingUser { get; private set; }
    internal TimeSpan? BreakTime { get; private set; }
    internal Weekday StartWeekday { get; private set; }
    internal DayMode DayMode { get; private set; }
    internal Weekday Weekday =>
        IsRealtime ? (Weekday)RealDayAndTime.WeekdayNumber() :
        WeekdayOf(FastTime);
    internal string AdministratorPassword { get; set; }
    internal string UserPassword { get; set; }
    internal TimeSpan StartDayAndTime { get; set; }
    internal TimeSpan StartTime => StartDayAndTime - TimeSpan.FromDays(StartDayAndTime.Days);
    internal TimeSpan Duration { get; set; }
    internal TimeSpan Elapsed { get; private set; }
    internal TimeSpan FastTime => StartDayAndTime + Elapsed;
    internal int StartSession => DayMode == DayMode.Sessions ? StartDayAndTime.Days : 1;
    internal int Session => IsRealtime ? 0 : SessionOf(FastTime);

    // The fast time's days start at the start weekday's or start session's number and count each midnight.
    // A clock has either a session number or a weekday, never both; without either, days are not used.
    internal int SessionOf(TimeSpan dayAndTime) => DayMode == DayMode.Sessions ? dayAndTime.Days : 0;

    internal Weekday WeekdayOf(TimeSpan dayAndTime) =>
        DayMode == DayMode.Sessions || StartWeekday == Weekday.NoDay ? Weekday.NoDay :
        (Weekday)dayAndTime.WeekdayNumber();
    internal TimeSpan Time { get { return IsRealtime ? RealDayAndTime : FastTime; } }
    internal TimeSpan RealEndDayAndTime => RealDayAndTime + TimeSpan.FromHours((Duration - Elapsed).TotalHours / Speed);
    internal TimeSpan RealEndAndDayTimeWithPause => RealEndDayAndTime + (PauseDayAndTime.HasValue && PauseDayAndTime.Value < RealEndDayAndTime ? PauseDuration : TimeSpan.Zero);
    internal TimeSpan FastEndAndDayTime => StartDayAndTime + Duration;
    internal TimeSpan? PauseTime { get => _PauseTime; private set { _PauseTime = value; PauseAt = NearestRealTimeOf(value); } }
    private TimeSpan? _PauseTime;
    /// <summary>
    /// The real point in time when the pause starts, fixed when the <see cref="PauseTime"/> is set,
    /// so that a pause after midnight is in the next day.
    /// </summary>
    internal DateTimeOffset? PauseAt { get; private set; }
    private TimeSpan? PauseDayAndTime => PauseAt.HasValue ? RealDayAndTime + (PauseAt.Value - UtcNow) : null;
    internal TimeSpan? ExpectedResumeTime { get; private set; }
    internal TimeSpan PauseDuration => ExpectedResumeTime.HasValue && PauseTime.HasValue ? (ExpectedResumeTime.Value - PauseTime.Value).TimeOfDay() : TimeSpan.Zero;
    internal TimeSpan RealDayAndTime { get { var now = UtcNow + UtcOffset; var day = (int)now.DayOfWeek; return new TimeSpan(day == 0 ? 7 : day, now.Hour, now.Minute, now.Second); } }
    internal TimeSpan RealTime => RealDayAndTime.AsTimeOnly();

    public override string ToString() => Name;

    public ClockServer StartServer(Settings settings)
    {
        UpdateSettings(settings);
        return this;
    }

    public void StopServer()
    {
        using var scope = _stateLock.EnterScope();
        StopTimer();
    }

    public bool TryStartTick(string? userName, string? password)
    {
        using var scope = _stateLock.EnterScope();
        if (IsRunning) return true;
        if (IsStoppingUser(userName, password) || IsAdministrator(password))
        {
            if (IsAdministrator(password)) ResetPause();
            ResetStopping();
            IsBreak = false;
            _lastTickTimestamp = _timeProvider.GetTimestamp();
            ClockTimer.Change(TickInterval, TickInterval);
            IsRunning = true;
            LogStarted(Name, userName);
            NotifyUpdate();
            return true;
        }
        return false;
    }

    public bool TryStopTick(string? userName, string? password, StopReason reason)
    {
        using var scope = _stateLock.EnterScope();
        if (IsRunning && IsUser(password) && !string.IsNullOrWhiteSpace(userName))
        {
            StopTick(reason, userName);
            LogStopped(Name, userName);
            return true;
        }
        return false;
    }

    public void StopTick(StopReason reason, string user)
    {
        using var scope = _stateLock.EnterScope();
        if (!IsRunning) return;
        StopReason = reason;
        StoppingUser = user;
        StopTick();
    }

    public void StopTick()
    {
        using var scope = _stateLock.EnterScope();
        if (!IsRunning) return;
        StopTimer();
        IsRunning = false;
        NotifyUpdate();
    }

    private void StopTimer() => ClockTimer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);

    private void NotifyUpdate() => OnUpdate?.Invoke(this, EventArgs.Empty);

    // The fast time advances by the measured real time since the previous tick, so timer delays do not add up.
    internal void OnTimer()
    {
        using var scope = _stateLock.EnterScope();
        var now = _timeProvider.GetTimestamp();
        var realTime = _timeProvider.GetElapsedTime(_lastTickTimestamp, now);
        _lastTickTimestamp = now;
        Advance(realTime);
    }

    /// <summary>
    /// Advances the clock as for one second of real time.
    /// </summary>
    internal void Tick()
    {
        using var scope = _stateLock.EnterScope();
        Advance(TimeSpan.FromSeconds(1));
    }

    private void Advance(TimeSpan realTime)
    {
        var previousFastTime = FastTime;
        IncreaseTime(realTime * Speed);
        if (UtcNow >= PauseAt)
        {
            IsPaused = true;
            IsRealtime = ShowRealTimeWhenPaused;
            StopTick();
        }
        if (BreakTime.HasValue && BreakTime.Value.IsPassedBetween(previousFastTime, FastTime))
        {
            IsBreak = true;
            StopTick();
        }
        if (IsCompleted)
        {
            StopTick();
            LogCompleted(Name);
        }
    }

    private void IncreaseTime(TimeSpan fastTime)
    {
        var previousElapsed = Elapsed;
        Elapsed += fastTime;
        if (Elapsed > Duration) Elapsed = Duration;
        if (Elapsed.Minutes != previousElapsed.Minutes) NotifyUpdate();
    }
    public bool UpdateSettings(IPAddress? ipAddress, string? userName, string? password, Settings settings)
    {
        using var scope = _stateLock.EnterScope();
        if (!IsAdministrator(password)) return false;
        UpdateUser(ipAddress, userName);
        var updated = UpdateSettings(settings);
        if (updated)
        {
            NotifyUpdate();
            LogSettingsUpdated(Name, userName);
        }
        return updated;
    }

    private bool UpdateSettings(Settings settings)
    {
        using var scope = _stateLock.EnterScope();
        if (settings == null) return false;
        if (Name?.Equals(settings.Name, StringComparison.OrdinalIgnoreCase) != true) return false;
        if (!string.IsNullOrWhiteSpace(settings.AdministratorPassword)) AdministratorPassword = settings.AdministratorPassword;
        if (!string.IsNullOrWhiteSpace(settings.UserPassword)) UserPassword = settings.UserPassword;
        IsRealtime = settings.IsRealtime;
        StartDayAndTime = SetStartDayAndTime(settings);
        Speed = settings.Speed ?? Speed;
        Duration = settings.Duration ?? Duration;
        PauseTime = settings.PauseTime;
        PauseReason = settings.PauseReason;
        ExpectedResumeTime = settings.ExpectedResumeTime;
        ShowRealTimeWhenPaused = settings.ShowRealTimeWhenPaused;
        BreakTime = settings.BreakTime;
        Elapsed = settings.OverriddenElapsedTime.HasValue ? ElapsedUntil(settings.OverriddenElapsedTime.Value) : Elapsed;
        Message = settings.Message ?? Message;
        if (settings.ShouldRestart)
        {
            Reset();
        }
        if (settings.IsRunning) TryStartTick(StoppingUser, AdministratorPassword); else { StopTick(); }

        TimeSpan SetStartDayAndTime(Settings settings)
        {
            DayMode = settings.DayMode;
            StartWeekday = DayMode == DayMode.Sessions ? Weekday.NoDay : settings.StartWeekday ?? Weekday.NoDay;
            var startTime = settings.StartTime;
            return new(settings.StartDay, startTime?.Hours ?? Options.StartTime.Hours, startTime?.Minutes ?? Options.StartTime.Minutes, 0);
        }

        return true;
    }

    /// <summary>
    /// The real point in time nearest to now (within 12 hours back or forward) that has the given time of day.
    /// A time of day up to 12 hours ago is in the past, otherwise it is in the future, possibly after midnight.
    /// </summary>
    private DateTimeOffset? NearestRealTimeOf(TimeSpan? timeOfDay)
    {
        if (!timeOfDay.HasValue) return null;
        var now = UtcNow;
        var difference = (timeOfDay.Value - (now + UtcOffset).TimeOfDay).TimeOfDay();
        if (difference > TimeSpan.FromHours(12)) difference -= TimeSpan.FromDays(1);
        return now + difference;
    }

    /// <summary>
    /// Elapsed time from start until the given time of day. A time of day earlier than start time is interpreted as after midnight.
    /// </summary>
    private TimeSpan ElapsedUntil(TimeSpan timeOfDay)
    {
        var elapsed = timeOfDay.TimeOfDay() - StartTime;
        return elapsed < TimeSpan.Zero ? elapsed + TimeSpan.FromDays(1) : elapsed;
    }

    private void Reset()
    {
        Elapsed = TimeSpan.Zero;
        IsRunning = false;
        ResetPause();
        ResetStopping();
        ResetBreak();
        LogReset(Name);
    }

    public bool UpdateUser(IPAddress? ipAddress, string? userName, string? clientVersion = "")
    {
        RemoveInactiveUsers(TimeSpan.FromMinutes(60));
        const string Unknown = ClockSettings.UnknownUserName;
        if (string.IsNullOrWhiteSpace(userName)) userName = Unknown;
        using (_usersLock.EnterScope())
        {
            if (ipAddress is null) return false;
            var unknown = Clients.FirstOrDefault(e => ipAddress.Equals(e.IPAddress) && Unknown.Equals(e.UserName, StringComparison.OrdinalIgnoreCase));
            if (unknown is not null)
            {
                unknown.Update(userName, clientVersion, UtcNow);
                return true;
            }

            var existing = Clients.Where(c => ipAddress.Equals(c.IPAddress) && userName.Equals(c.UserName, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (existing.Length == 0)
            {
                Clients.Add(new User(ipAddress, userName, clientVersion, UtcNow));
                LogNewUser(Name, userName, ipAddress);
                return true;
            }
            if (existing.Length >= 1) existing[0].Update(userName, clientVersion, UtcNow);
            return true;
        }
    }

    public void RemoveInactiveUsers(TimeSpan age)
    {
        using (_usersLock.EnterScope())
        {
            var now = UtcNow;
            foreach (var user in Clients.Where(c => c.LastUsedTime + age < now).ToList()) Clients.Remove(user);
        }
    }

    private void ResetPause()
    {
        if (IsPaused)
        {
            IsPaused = false;
            ShowRealTimeWhenPaused = false;
            PauseTime = null;
            ExpectedResumeTime = null;
            PauseReason = PauseReason.NoReason;
            IsRealtime = false;
        }
    }

    private void ResetStopping()
    {
        StoppingUser = string.Empty;
        StopReason = StopReason.SelectStopReason;
    }

    private void ResetBreak()
    {
        IsBreak = false;
        BreakTime = null;
    }


    public void Dispose() => ClockTimer.Dispose();

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' created.")]
    private partial void LogCreated(string clockName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' was started by {UserName}.")]
    private partial void LogStarted(string clockName, string? userName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' was stopped by {UserName}.")]
    private partial void LogStopped(string clockName, string? userName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' session was completed.")]
    private partial void LogCompleted(string clockName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' settings were updated by {UserName}.")]
    private partial void LogSettingsUpdated(string clockName, string? userName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' was reset.")]
    private partial void LogReset(string clockName);

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' has new user '{UserName}' from IP address {IPAddress}.")]
    private partial void LogNewUser(string clockName, string userName, IPAddress ipAddress);
}

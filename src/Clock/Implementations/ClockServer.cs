using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Timers;
using Timer = System.Timers.Timer;

[assembly: InternalsVisibleTo("Tellurian.Trains.MeetingApp.Clocks.Tests")]

namespace Tellurian.Trains.MeetingApp.Clocks.Implementations;

public sealed class ClockServer : IDisposable, IClock
{
    private readonly ClockServerOptions Options;
    internal readonly ITimeProvider TimeProvider;
    private readonly ILogger<ClockServer> Logger;
    private readonly Timer ClockTimer;
    private readonly List<User> Clients = [];
    public event EventHandler<string>? OnUpdate;

    public static Version? ServerVersion => Assembly.GetAssembly(typeof(ClockServer))?.GetName().Version;

    public ClockServer(IOptions<ClockServerOptions> options, ITimeProvider timeProvider, ILogger<ClockServer> logger)
    {
        Options = options?.Value ?? throw new ArgumentNullException(nameof(options));
        TimeProvider = timeProvider;
        Logger = logger ?? throw new ArgumentNullException(nameof(logger));
        Name = Options.Name;
        AdministratorPassword = Options.Password;
        UserPassword = string.Empty;
        UpdateSettings(Options.AsSettings());
        Elapsed = TimeSpan.Zero;
        ClockTimer = new Timer(1000);
        ClockTimer.Elapsed += Tick;
        Logger.LogInformation("Clock '{clockname}' created.", Name);
    }
    public string Name { get; internal set; }
    public TimeSpan UtcOffset => TimeZoneInfo.FindSystemTimeZoneById(Options.TimeZoneId).GetUtcOffset(DateTime.Today);
    public Settings Settings { get => this.AsSettings(); set => UpdateSettings(value); }
    public Status Status => this.AsStatus();
    public ClockEventSnapshot EventSnapshot => this.AsEventSnapshot();
    public IEnumerable<User> ClockUsers => [.. Clients];
    public DateTimeOffset LastAccessedTime => Clients.Count > 0 ? Clients.Max(c => c.LastUsedTime) : DateTimeOffset.Now;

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
    internal Weekday Weekday =>
        IsRealtime ? (Weekday)RealDayAndTime.WeekdayNumber() :
        StartWeekday == Weekday.NoDay ? Weekday.NoDay :
        (Weekday)FastTime.WeekdayNumber();
    internal string AdministratorPassword { get; set; }
    internal string UserPassword { get; set; }
    internal TimeSpan StartDayAndTime { get; set; }
    internal TimeSpan StartTime => StartDayAndTime - TimeSpan.FromDays(StartDayAndTime.Days);
    internal TimeSpan Duration { get; set; }
    internal TimeSpan Elapsed { get; private set; }
    internal TimeSpan FastTime => StartDayAndTime + Elapsed;
    // The fast time's days start at the start weekday's number and count each midnight.
    // Without weekdays (NoDay), days are not used, so no session number can be determined.
    internal int Session => IsRealtime || StartWeekday == Weekday.NoDay ? 0 : FastTime.Days - (int)StartWeekday + 1;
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
    private TimeSpan? PauseDayAndTime => PauseAt.HasValue ? RealDayAndTime + (PauseAt.Value - TimeProvider.UtcNow) : null;
    internal TimeSpan? ExpectedResumeTime { get; private set; }
    internal TimeSpan PauseDuration => ExpectedResumeTime.HasValue && PauseTime.HasValue ? (ExpectedResumeTime.Value - PauseTime.Value).TimeOfDay() : TimeSpan.Zero;
    internal TimeSpan RealDayAndTime { get { var now = TimeProvider.UtcNow + UtcOffset; var day = (int)now.DayOfWeek; return new TimeSpan(day == 0 ? 7 : day, now.Hour, now.Minute, now.Second); } }
    internal TimeSpan RealTime => RealDayAndTime.AsTimeOnly();

    public override string ToString() => Name;

    #region Clock control
    public ClockServer StartServer(Settings settings)
    {
        UpdateSettings(settings);
        return this;
    }

    public void StopServer()
    {
        ClockTimer.Stop();
    }

    public bool TryStartTick(string? user, string? password)
    {
        if (IsRunning) return true;
        if (IsStoppingUser(user, password) || IsAdministrator(password))
        {
            if (IsAdministrator(password)) ResetPause();
            ResetStopping();
            IsBreak = false;
            ClockTimer.Start();
            IsRunning = true;
            Logger.LogInformation("Clock '{ClockName}' was started by {username}.", Name, user);
            NotifyUpdate();
            return true;
        }
        return false;
    }

    public bool TryStopTick(string? user, string? password, StopReason reason)
    {
        if (IsRunning && IsUser(password) && !string.IsNullOrWhiteSpace(user))
        {
            StopTick(reason, user);
            Logger.LogInformation("Clock '{ClockName}' was stopped by {username}.", Name, user);
            return true;
        }
        return false;
    }

    public void StopTick(StopReason reason, string user)
    {
        if (!IsRunning) return;
        StopReason = reason;
        StoppingUser = user;
        StopTick();
    }

    public void StopTick()
    {
        if (!IsRunning) return;
        ClockTimer.Stop();
        IsRunning = false;
        NotifyUpdate();
    }

    private void NotifyUpdate() => OnUpdate?.Invoke(this, Name);

    #endregion Clock control

    private void Tick(object? me, ElapsedEventArgs args) => Tick();

    internal void Tick()
    {
        var previousFastTime = FastTime;
        IncreaseTime();
        if (TimeProvider.UtcNow >= PauseAt)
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
            Logger.LogInformation("Clock '{ClockName}' session was completed.", Name);
        }
    }

    private void IncreaseTime()
    {
        var previousElapsed = Elapsed;
        Elapsed = Elapsed.Add(TimeSpan.FromSeconds(Speed));
        if (Elapsed.Minutes != previousElapsed.Minutes)
            if (OnUpdate is not null) OnUpdate(this, Name);
    }
    public bool UpdateSettings(IPAddress? ipAddress, string? userName, string? password, Settings settings)
    {
        if (!IsAdministrator(password)) return false;
        UpdateUser(ipAddress, userName);
        var updated = UpdateSettings(settings);
        if (updated)
        {
            if (OnUpdate is not null) OnUpdate(this, Name);
            Logger.LogInformation("Clock '{ClockName}' settings was updated by {Username}.", Name, userName);
        }
        return updated;
    }

    private bool UpdateSettings(Settings settings)
    {
        if (settings == null) return false;
        if (Name?.Equals(settings.Name, StringComparison.OrdinalIgnoreCase) != true) return false;
        if (!string.IsNullOrWhiteSpace(settings.AdministratorPassword)) AdministratorPassword = settings.AdministratorPassword;
        if (!string.IsNullOrWhiteSpace(settings.UserPassword)) UserPassword = settings.UserPassword;
        IsRealtime = settings.IsRealtime;
        StartDayAndTime = SetStartDayAndTime(settings.StartTime, settings.StartWeekday);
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

        TimeSpan SetStartDayAndTime(TimeSpan? startTime, Weekday? startDay)
        {
            StartWeekday = startDay ?? Weekday.NoDay;
            return new((int)(StartWeekday), startTime?.Hours ?? Options.StartTime.Hours, startTime?.Minutes ?? Options.StartTime.Minutes, 0);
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
        var now = TimeProvider.UtcNow;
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
        Logger.LogInformation("Clock {ClockName} was resetted", Name);
    }

    public bool UpdateUser(IPAddress? ipAddress, string? userName, string? clientVersion = "")
    {
        RemoveInactiveUsers(TimeSpan.FromMinutes(60));
        const string Unknown = ClockSettings.UnknownUserName;
        if (string.IsNullOrWhiteSpace(userName)) userName = Unknown;
        lock (Clients)
        {
            if (ipAddress is null) return false;
            var unknown = Clients.FirstOrDefault(e => ipAddress.Equals(e.IPAddress) && Unknown.Equals(e.UserName, StringComparison.OrdinalIgnoreCase));
            if (unknown is not null)
            {
                unknown.Update(userName, clientVersion);
                return true;
            }

            var existing = Clients.Where(c => ipAddress.Equals(c.IPAddress) && userName.Equals(c.UserName, StringComparison.OrdinalIgnoreCase)).ToArray();
            if (existing.Length == 0)
            {
                Clients.Add(new User(ipAddress, userName, clientVersion));
                Logger.LogInformation("Clock '{ClockName}' has new user '{Username}' from IP-address '{ClientIPadress}'", Name, userName, ipAddress);
                return true;
            }
            if (existing.Length >= 1) existing[0].Update(userName, clientVersion);
            return true;
        }
    }

    public void RemoveInactiveUsers(TimeSpan age)
    {
        lock (Clients)
        {
            foreach (var user in Clients.Where(c => c.LastUsedTime + age < DateTimeOffset.Now).ToList()) Clients.Remove(user);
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

    public static IPAddress GetLocalIPAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());
        var ip = host.AddressList.Where(a => a.AddressFamily == AddressFamily.InterNetwork && a.ToString().StartsWith("192.", StringComparison.OrdinalIgnoreCase));
        return ip.Any() ? ip.First() : IPAddress.Loopback;
    }


    #region IDisposable Support
    private bool disposedValue; // To detect redundant calls

    private void Dispose(bool disposing)
    {
        if (!disposedValue)
        {
            if (disposing)
            {
                ClockTimer?.Dispose();
            }
            disposedValue = true;
        }
    }
    // This code added to correctly implement the disposable pattern.
    public void Dispose()
    {
        // Do not change this code. Put cleanup code in Dispose(bool disposing) above.
        Dispose(true);
    }
    #endregion
}

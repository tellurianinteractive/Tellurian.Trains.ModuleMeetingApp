namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Builds a <see cref="ClockStatus"/> from the clock's events, for clients that present the clock with the data the
/// polling API GET /api/clocks/{clock}/Time gives.
/// </summary>
/// <remarks>
/// <para>
/// Apply every event read from the stream. Every event carries its whole data, so the status is always the latest
/// known. Start with a new builder for each connection; the snapshot sent on connect rebuilds everything.
/// </para>
/// <para>
/// Differences from the polling API: <see cref="ClockStatus.IsRunning"/> is false while the clock is paused, also
/// when it shows real time during the pause, and <see cref="ClockStatus.StoppingReason"/> is empty unless the clock
/// is stopped.
/// </para>
/// </remarks>
public sealed class ClockStatusBuilder
{
    private const string TimeFormat = "HH:mm";

    private ClockConnectedEvent? _connected;
    private ClockConfigurationEvent? _configuration;
    private ClockStateEvent? _state;
    private ClockMessageEvent? _message;
    private ClockTimeEvent? _time;

    /// <summary>
    /// True when the events of the snapshot sent on connect have been applied, so <see cref="Build"/> gives a status.
    /// </summary>
    public bool HasSnapshot => _connected is not null && _configuration is not null && _state is not null && _message is not null && _time is not null;

    /// <summary>
    /// Applies an event.
    /// </summary>
    /// <returns>True if the event changes the status; false for a heartbeat.</returns>
    public bool Apply(ClockEvent clockEvent)
    {
        switch (clockEvent)
        {
            case ClockConnectedEvent connected: _connected = connected; return true;
            case ClockConfigurationEvent configuration: _configuration = configuration; return true;
            case ClockStateEvent state: _state = state; return true;
            case ClockMessageEvent message: _message = message; return true;
            case ClockTimeEvent time: _time = time; return true;
            case ClockHeartbeatEvent: return false;
        }
        return false;
    }

    /// <summary>
    /// Builds the status from the applied events.
    /// </summary>
    /// <returns>The status, or null until <see cref="HasSnapshot"/>.</returns>
    public ClockStatus? Build()
    {
        if (_connected is null || _configuration is null || _state is null || _message is null || _time is null) return null;
        var isPaused = _state.State == ClockState.Paused;
        var scheduledPause = _configuration.ScheduledPause;
        return new ClockStatus
        {
            Name = _connected.ClockName,
            ServerVersionNumber = _connected.ServerVersion,
            HostAddress = _connected.HostAddress,
            Weekday = _time.Time.Weekday == Weekday.NoDay ? string.Empty : _time.Time.Weekday.ToString(),
            Session = _time.Time.Session,
            Time = _time.Time.Time,
            IsRealtime = _time.Kind == TimeKind.Real,
            Duration = DurationHours(_configuration.Start, _configuration.End),
            Speed = _configuration.Speed,
            FastEndTime = _configuration.End.Time,
            RealEndTime = Format(_configuration.RealEndTime),
            IsRunning = _state.State == ClockState.Running,
            IsElapsed = _state.State != ClockState.NotStarted,
            IsCompleted = _state.State == ClockState.Completed,
            IsBreak = _state.State == ClockState.Break,
            IsPaused = isPaused,
            PauseReason = ((isPaused ? _state.PauseReason : scheduledPause?.Reason) ?? PauseReason.NoReason).ToString(),
            PauseTime = Format(scheduledPause?.At),
            ExpectedResumeTimeAfterPause = Format(isPaused ? _state.ExpectedResume : scheduledPause?.ExpectedResume),
            StoppedByUser = _state.StoppedBy ?? string.Empty,
            StoppingReason = _state.State == ClockState.Running ? string.Empty : _state.StopReason?.ToString() ?? string.Empty,
            Message = _message.Text,
        };
    }

    private static string Format(DateTimeOffset? time) => time?.ToString(TimeFormat, CultureInfo.InvariantCulture) ?? string.Empty;

    private static double DurationHours(GameTime start, GameTime end)
    {
        var hasWeekdays = start.Weekday != Weekday.NoDay && end.Weekday != Weekday.NoDay;
        var days =
            start.Session > 0 ? end.Session - start.Session :
            hasWeekdays ? ((int)end.Weekday - (int)start.Weekday + 7) % 7 :
            0;
        var duration = TimeSpan.FromDays(days) + TimeOf(end) - TimeOf(start);
        // A duration is at least an hour. With weekdays, a whole week ends on the start weekday;
        // without days, a session over midnight ends at an earlier time of day.
        if (duration <= TimeSpan.Zero) duration += TimeSpan.FromDays(hasWeekdays ? 7 : 1);
        return duration.TotalHours;
    }

    private static TimeSpan TimeOf(GameTime gameTime) => TimeSpan.ParseExact(gameTime.Time, @"hh\:mm", CultureInfo.InvariantCulture);
}

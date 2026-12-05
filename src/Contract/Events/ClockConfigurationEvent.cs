namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// How the session is set up. Sent in the snapshot and after every settings change.
/// </summary>
/// <param name="IsRealtime">True if the clock shows real time instead of game time.</param>
/// <param name="Speed">Clock speed, where values over 1 are faster than real time.</param>
/// <param name="Start">Game time when the session starts.</param>
/// <param name="End">
/// Game time when the session ends. A session longer than 24 hours has a higher <see cref="GameTime.Session"/> than
/// <paramref name="Start"/>.
/// </param>
/// <param name="BreakAt">Game time when the clock stops for a break, or null if not set.</param>
/// <param name="ScheduledPause">Pause set to start at a real time, or null if not set.</param>
/// <param name="RealEndTime">
/// Forecasted real end time of the session, including pause and break, or null when it cannot be forecasted.
/// </param>
/// <param name="ShowRealTimeWhenPaused">True if the clock shows real time while paused.</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockConfigurationEvent(
    bool IsRealtime,
    double Speed,
    GameTime Start,
    GameTime End,
    GameTime? BreakAt,
    ScheduledPause? ScheduledPause,
    DateTimeOffset? RealEndTime,
    bool ShowRealTimeWhenPaused) : ClockEvent;

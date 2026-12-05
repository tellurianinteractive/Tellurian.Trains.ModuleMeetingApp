namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// The time to display. Minutes only: like a real station clock, the second hand starts to move at each minute pulse.
/// </summary>
/// <param name="Kind">Whether <paramref name="Time"/> is game time or real time.</param>
/// <param name="Time">
/// The time. For <see cref="TimeKind.Real"/>, <see cref="GameTime.Session"/> is 0 and
/// <see cref="GameTime.Weekday"/> is the actual weekday.
/// </param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockTimeEvent(TimeKind Kind, GameTime Time) : ClockEvent;

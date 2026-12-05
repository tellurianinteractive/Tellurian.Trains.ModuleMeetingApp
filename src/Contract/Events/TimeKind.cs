namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// The kind of time in a <see cref="ClockTimeEvent"/>.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<TimeKind>))]
public enum TimeKind
{
    /// <summary>Game time, sent at every fast minute while the clock is running.</summary>
    Game,
    /// <summary>
    /// Real time, sent every real minute when the clock is in realtime mode, or when it is paused and shows real time.
    /// </summary>
    Real,
}

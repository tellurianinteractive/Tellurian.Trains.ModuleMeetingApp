namespace Tellurian.Trains.MeetingApp.Clocks;

/// <summary>
/// A clock's current configuration, state, message and time as Server Sent Events data.
/// </summary>
public sealed record ClockEventSnapshot(
    ClockConfigurationEvent Configuration,
    ClockStateEvent State,
    ClockMessageEvent Message,
    ClockTimeEvent Time)
{
    /// <summary>
    /// The forecasted real end time moves while the clock is stopped, and jitters by a second while it runs.
    /// A change smaller than this does not resend the configuration, so a forecast near a whole minute does not
    /// flap between two minutes.
    /// </summary>
    private static readonly TimeSpan RealEndTimeTolerance = TimeSpan.FromMinutes(2);

    /// <summary>
    /// All events of the snapshot, in the order they are sent when a client connects.
    /// </summary>
    public IReadOnlyList<ClockEvent> Events => [Configuration, State, Message, Time];

    /// <summary>
    /// Compares a current snapshot with this one, the last sent.
    /// </summary>
    /// <param name="current">The clock's current snapshot.</param>
    /// <returns>
    /// The events that have changed, in send order, and the snapshot to compare with next time. That snapshot keeps
    /// the last sent configuration when only a small change of the real end time was not sent.
    /// </returns>
    public (ClockEventSnapshot Sent, IReadOnlyList<ClockEvent> Changes) Compare(ClockEventSnapshot current)
    {
        List<ClockEvent> changes = [];
        var configuration = Configuration;
        if (IsChanged(Configuration, current.Configuration))
        {
            configuration = current.Configuration;
            changes.Add(configuration);
        }
        if (State != current.State) changes.Add(current.State);
        if (Message != current.Message) changes.Add(current.Message);
        if (Time != current.Time) changes.Add(current.Time);
        return (current with { Configuration = configuration }, changes);
    }

    private static bool IsChanged(ClockConfigurationEvent sent, ClockConfigurationEvent current) =>
        sent with { RealEndTime = current.RealEndTime } != current ||
        sent.RealEndTime.HasValue != current.RealEndTime.HasValue ||
        sent.RealEndTime.HasValue && current.RealEndTime.HasValue && (sent.RealEndTime.Value - current.RealEndTime.Value).Duration() >= RealEndTimeTolerance;
}

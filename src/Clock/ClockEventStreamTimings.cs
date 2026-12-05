namespace Tellurian.Trains.MeetingApp.Clocks;

/// <summary>
/// Timings of a clock's event stream. The defaults are for production; tests use shorter ones.
/// </summary>
public sealed record ClockEventStreamTimings
{
    /// <summary>A heartbeat is sent when no other event has been sent for this long.</summary>
    public TimeSpan Heartbeat { get; init; } = TimeSpan.FromSeconds(20);
    /// <summary>
    /// How often the clock is checked for changes that it does not notify, such as real time minutes. Short enough
    /// for a second hand to get its minute pulse within its pause at 12.
    /// </summary>
    public TimeSpan Check { get; init; } = TimeSpan.FromMilliseconds(250);
    /// <summary>How often a connected user is marked as active, so it stays in the clock's list of users.</summary>
    public TimeSpan UserRefresh { get; init; } = TimeSpan.FromMinutes(1);
    /// <summary>How long a client should wait before reconnecting, sent as the SSE retry field.</summary>
    public TimeSpan Reconnection { get; init; } = TimeSpan.FromSeconds(5);
}

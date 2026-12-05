namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Sent every <see cref="ClockConnectedEvent.HeartbeatSeconds"/> so the client can tell that the connection is alive.
/// </summary>
/// <param name="ServerTime">The server's current time, with the clock's UTC offset.</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockHeartbeatEvent(DateTimeOffset ServerTime) : ClockEvent;

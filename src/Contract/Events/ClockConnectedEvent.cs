namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Always the first event on a connection.
/// </summary>
/// <param name="ClockName">Name of the clock.</param>
/// <param name="ServerVersion">Current server application version. Can be used to verify client compatibility.</param>
/// <param name="HostAddress">IP address of the host running the clock.</param>
/// <param name="HeartbeatSeconds">
/// How often <see cref="ClockHeartbeatEvent"/> is sent. When two heartbeats are missed, the client should treat the
/// connection as lost and reconnect.
/// </param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockConnectedEvent(string ClockName, string ServerVersion, string HostAddress, int HeartbeatSeconds) : ClockEvent;

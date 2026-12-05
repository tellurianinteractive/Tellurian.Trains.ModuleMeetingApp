namespace Tellurian.Trains.MeetingApp.Clocks;

/// <summary>
/// The user connected to a clock's event stream, registered as a clock user while connected.
/// </summary>
public sealed record ClockStreamUser(IPAddress? IPAddress, string UserName, string? ClientVersion);

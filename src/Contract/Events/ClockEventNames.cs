namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// The SSE event names used on the clock's event stream.
/// </summary>
public static class ClockEventNames
{
    /// <summary>Event name of <see cref="ClockConnectedEvent"/>.</summary>
    public const string Connected = "connected";
    /// <summary>Event name of <see cref="ClockConfigurationEvent"/>.</summary>
    public const string Configuration = "configuration";
    /// <summary>Event name of <see cref="ClockStateEvent"/>.</summary>
    public const string State = "state";
    /// <summary>Event name of <see cref="ClockTimeEvent"/>.</summary>
    public const string Time = "time";
    /// <summary>Event name of <see cref="ClockMessageEvent"/>.</summary>
    public const string Message = "message";
    /// <summary>Event name of <see cref="ClockHeartbeatEvent"/>.</summary>
    public const string Heartbeat = "heartbeat";

    /// <summary>
    /// Gets the SSE event name of an event.
    /// </summary>
    public static string Of(ClockEvent clockEvent) => clockEvent switch
    {
        ClockConnectedEvent => Connected,
        ClockConfigurationEvent => Configuration,
        ClockStateEvent => State,
        ClockTimeEvent => Time,
        ClockMessageEvent => Message,
        ClockHeartbeatEvent => Heartbeat,
    };
}

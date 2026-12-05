namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// An event sent by the server on the clock's event stream, GET /api/clocks/{clock}/events.
/// The SSE event name is given by <see cref="ClockEventNames"/>, and the data is the event serialized
/// as JSON with <see cref="ClockEventJson"/>.
/// </summary>
/// <remarks>
/// <para>
/// On every connect the server first sends a full snapshot: <see cref="ClockConnectedEvent"/>,
/// <see cref="ClockConfigurationEvent"/>, <see cref="ClockStateEvent"/>, <see cref="ClockMessageEvent"/> and
/// <see cref="ClockTimeEvent"/>. After that only changes and <see cref="ClockHeartbeatEvent"/> are sent.
/// </para>
/// <para>
/// Serializing a value typed as <see cref="ClockEvent"/> writes the properties of the actual event, without any type
/// discriminator: the SSE event name tells which event it is.
/// </para>
/// </remarks>
[JsonDerivedType(typeof(ClockConnectedEvent))]
[JsonDerivedType(typeof(ClockConfigurationEvent))]
[JsonDerivedType(typeof(ClockStateEvent))]
[JsonDerivedType(typeof(ClockTimeEvent))]
[JsonDerivedType(typeof(ClockMessageEvent))]
[JsonDerivedType(typeof(ClockHeartbeatEvent))]
public closed record ClockEvent;

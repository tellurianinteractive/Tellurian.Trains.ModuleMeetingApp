namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// JSON serialization of the event data on the clock's event stream, using the source generated
/// <see cref="ClockEventJsonContext"/>: no reflection, so it works with trimming and native AOT.
/// </summary>
/// <remarks>
/// The JSON shape is set by attributes on the event types (enums as names, numbers as JSON numbers), so it is the
/// same whatever options an app uses, and the same as the schemas in the OpenAPI document.
/// </remarks>
public static class ClockEventJson
{
    private static readonly ClockEventJsonContext Context = ClockEventJsonContext.Default;

    /// <summary>
    /// Serializes an event to the JSON for an SSE data line.
    /// </summary>
    public static string Serialize(ClockEvent clockEvent) => JsonSerializer.Serialize(clockEvent, Context.ClockEvent);

    /// <summary>
    /// Deserializes the data of an SSE event.
    /// </summary>
    /// <param name="eventName">The SSE event name, one of <see cref="ClockEventNames"/>.</param>
    /// <param name="data">The SSE event data.</param>
    /// <returns>
    /// The event, or null when <paramref name="eventName"/> is unknown, so a client keeps working when a newer server
    /// sends events it does not know.
    /// </returns>
    /// <exception cref="JsonException">The data is not valid JSON for the event.</exception>
    public static ClockEvent? Deserialize(string eventName, string data) => eventName switch
    {
        ClockEventNames.Connected => JsonSerializer.Deserialize(data, Context.ClockConnectedEvent),
        ClockEventNames.Configuration => JsonSerializer.Deserialize(data, Context.ClockConfigurationEvent),
        ClockEventNames.State => JsonSerializer.Deserialize(data, Context.ClockStateEvent),
        ClockEventNames.Time => JsonSerializer.Deserialize(data, Context.ClockTimeEvent),
        ClockEventNames.Message => JsonSerializer.Deserialize(data, Context.ClockMessageEvent),
        ClockEventNames.Heartbeat => JsonSerializer.Deserialize(data, Context.ClockHeartbeatEvent),
        _ => null,
    };

    /// <summary>
    /// Deserializes the UTF-8 data of an SSE event, as given by <c>SseParser</c>.
    /// </summary>
    /// <param name="eventName">The SSE event name, one of <see cref="ClockEventNames"/>.</param>
    /// <param name="utf8Data">The SSE event data as UTF-8 bytes.</param>
    /// <returns>
    /// The event, or null when <paramref name="eventName"/> is unknown, so a client keeps working when a newer server
    /// sends events it does not know.
    /// </returns>
    /// <exception cref="JsonException">The data is not valid JSON for the event.</exception>
    public static ClockEvent? Deserialize(string eventName, ReadOnlySpan<byte> utf8Data) => eventName switch
    {
        ClockEventNames.Connected => JsonSerializer.Deserialize(utf8Data, Context.ClockConnectedEvent),
        ClockEventNames.Configuration => JsonSerializer.Deserialize(utf8Data, Context.ClockConfigurationEvent),
        ClockEventNames.State => JsonSerializer.Deserialize(utf8Data, Context.ClockStateEvent),
        ClockEventNames.Time => JsonSerializer.Deserialize(utf8Data, Context.ClockTimeEvent),
        ClockEventNames.Message => JsonSerializer.Deserialize(utf8Data, Context.ClockMessageEvent),
        ClockEventNames.Heartbeat => JsonSerializer.Deserialize(utf8Data, Context.ClockHeartbeatEvent),
        _ => null,
    };
}

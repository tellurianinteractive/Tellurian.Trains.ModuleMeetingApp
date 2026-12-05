namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Source generated JSON metadata for the clock events, so serialization needs no reflection and works with trimming
/// and native AOT. Uses web defaults: camelCase property names.
/// </summary>
/// <remarks>
/// An app that serializes events with its own options, such as an ASP.NET Core server, adds this context to its
/// <see cref="JsonSerializerOptions.TypeInfoResolverChain"/>.
/// </remarks>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ClockEvent))]
[JsonSerializable(typeof(ClockConnectedEvent))]
[JsonSerializable(typeof(ClockConfigurationEvent))]
[JsonSerializable(typeof(ClockStateEvent))]
[JsonSerializable(typeof(ClockTimeEvent))]
[JsonSerializable(typeof(ClockMessageEvent))]
[JsonSerializable(typeof(ClockHeartbeatEvent))]
public sealed partial class ClockEventJsonContext : JsonSerializerContext;

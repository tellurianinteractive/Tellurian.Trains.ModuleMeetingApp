namespace Tellurian.Trains.MeetingApp.Contracts.Services;

/// <summary>
/// Source generated JSON metadata for the data <see cref="ClocksService"/> sends and receives, so it needs no
/// reflection and works with trimming and native AOT. Uses web defaults, the same as the HttpClient JSON extensions.
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(ClockStatus))]
[JsonSerializable(typeof(ClockSettings))]
[JsonSerializable(typeof(ErrorMessage))]
[JsonSerializable(typeof(IEnumerable<ClockUser>))]
[JsonSerializable(typeof(IEnumerable<string>))]
internal sealed partial class ClocksApiJsonContext : JsonSerializerContext;

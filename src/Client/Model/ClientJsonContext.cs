using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tellurian.Trains.MeetingApp.Client.Model;

// Web defaults read property names case-insensitively, so registrations saved by earlier versions still load.
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Registration))]
internal sealed partial class ClientJsonContext : JsonSerializerContext;

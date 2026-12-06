using System.Text.Json;
using System.Text.Json.Serialization;

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class AppsettingsTests
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, Converters = { new TimeSpanConverter() } };

    [TestMethod]
    public void ClockServerOptionsSerializeAsAppsettings()
    {
        var json = JsonSerializer.Serialize(new AppSettings(), Options);

        using var document = JsonDocument.Parse(json);
        var clock = document.RootElement.GetProperty(nameof(ClockServerOptions));
        Assert.AreEqual("TellurianClock", clock.GetProperty(nameof(ClockServerOptions.Name)).GetString());
        Assert.AreEqual("06:00", clock.GetProperty(nameof(ClockServerOptions.StartTime)).GetString());
        Assert.AreEqual("15:00", clock.GetProperty(nameof(ClockServerOptions.Duration)).GetString());
        Assert.AreEqual(5.5, clock.GetProperty(nameof(ClockServerOptions.Speed)).GetDouble());
    }

    private sealed class AppSettings
    {
        public ClockServerOptions ClockServerOptions { get; set; } = new ClockServerOptions
        {
            Name = "TellurianClock",
            Duration = TimeSpan.FromHours(15),
            Speed = 5.5,
            StartTime = TimeSpan.FromHours(6),
        };
    }

    private sealed class TimeSpanConverter : JsonConverter<TimeSpan>
    {
        public override TimeSpan Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            throw new NotImplementedException();
        }

        public override void Write(Utf8JsonWriter writer, TimeSpan value, JsonSerializerOptions options)
        {
            writer?.WriteStringValue(value.ToString(@"hh\:mm", CultureInfo.InvariantCulture));
        }
    }
}

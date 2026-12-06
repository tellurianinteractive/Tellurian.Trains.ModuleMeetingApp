using System.Text.Json;

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockEventJsonTests
{
    private static readonly TimeSpan Offset = TimeSpan.FromHours(1);
    private static readonly GameTime Monday0600 = new(0, Weekday.Monday, "06:00");

    public static IEnumerable<object[]> AllEvents =>
    [
        [new ClockConnectedEvent("Demo", "3.10.0", "192.168.1.10", 20), ClockEventNames.Connected],
        [new ClockConfigurationEvent(false, 6.0, Monday0600, new GameTime(0, Weekday.Tuesday, "18:00"), new GameTime(0, Weekday.Monday, "12:00"),
            new ScheduledPause(new DateTimeOffset(2026, 12, 5, 12, 30, 0, Offset), PauseReason.Lunch, new DateTimeOffset(2026, 12, 5, 13, 30, 0, Offset)),
            new DateTimeOffset(2026, 12, 5, 15, 10, 0, Offset), true), ClockEventNames.Configuration],
        [new ClockStateEvent(ClockState.Stopped, "Station Munkeröd", StopReason.Derailment), ClockEventNames.State],
        [new ClockTimeEvent(TimeKind.Game, Monday0600), ClockEventNames.Time],
        [new ClockMessageEvent("Fika in the club room at 15:00"), ClockEventNames.Message],
        [new ClockHeartbeatEvent(new DateTimeOffset(2026, 12, 5, 10, 12, 20, Offset)), ClockEventNames.Heartbeat],
    ];

    [TestMethod]
    [DynamicData(nameof(AllEvents))]
    public void EventRoundTripsThroughItsEventName(ClockEvent clockEvent, string expectedName)
    {
        var name = ClockEventNames.Of(clockEvent);
        var actual = ClockEventJson.Deserialize(name, ClockEventJson.Serialize(clockEvent));

        Assert.AreEqual(expectedName, name);
        Assert.AreEqual(clockEvent, actual);
    }

    [TestMethod]
    [DynamicData(nameof(AllEvents))]
    public void AttributesGiveSameJsonWithOtherWebOptions(ClockEvent clockEvent, string _)
    {
        var expected = ClockEventJson.Serialize(clockEvent);

        var actual = JsonSerializer.Serialize(clockEvent, clockEvent.GetType(), JsonSerializerOptions.Web);

        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void ConfigurationRoundTripsNestedValues()
    {
        var expected = (ClockConfigurationEvent)AllEvents.Single(e => e[1] is ClockEventNames.Configuration)[0];

        var actual = (ClockConfigurationEvent?)ClockEventJson.Deserialize(ClockEventNames.Configuration, ClockEventJson.Serialize(expected));

        Assert.IsNotNull(actual);
        Assert.AreEqual(expected.End, actual.End);
        Assert.AreEqual(expected.BreakAt, actual.BreakAt);
        Assert.AreEqual(expected.ScheduledPause, actual.ScheduledPause);
        Assert.AreEqual(expected.RealEndTime, actual.RealEndTime);
    }

    [TestMethod]
    public void StateIsSerializedWithCamelCaseNamesAndEnumNames()
    {
        var json = ClockEventJson.Serialize(new ClockStateEvent(ClockState.Paused, PauseReason: PauseReason.CoffeBreak));

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        Assert.AreEqual("Paused", root.GetProperty("state").GetString());
        Assert.AreEqual("CoffeBreak", root.GetProperty("pauseReason").GetString());
        Assert.AreEqual(JsonValueKind.Null, root.GetProperty("stopReason").ValueKind);
    }

    [TestMethod]
    public void TimeIsSerializedAsAgreedInSchema()
    {
        var json = ClockEventJson.Serialize(new ClockTimeEvent(TimeKind.Game, new GameTime(3, Weekday.NoDay, "09:41")));

        Assert.AreEqual("""{"kind":"Game","time":{"session":3,"weekday":"NoDay","time":"09:41"}}""", json);
    }

    [TestMethod]
    public void RealTimesAreSerializedWithUtcOffset()
    {
        var json = ClockEventJson.Serialize(new ClockHeartbeatEvent(new DateTimeOffset(2026, 12, 5, 10, 12, 20, Offset)));

        Assert.AreEqual("""{"serverTime":"2026-12-05T10:12:20+01:00"}""", json);
    }

    [TestMethod]
    public void SchemaExampleStateIsDeserialized()
    {
        const string data = """{ "state": "Stopped", "stoppedBy": "Station Munkeröd", "stopReason": "Derailment" }""";

        var actual = ClockEventJson.Deserialize(ClockEventNames.State, data);

        Assert.AreEqual(new ClockStateEvent(ClockState.Stopped, "Station Munkeröd", StopReason.Derailment), actual);
    }

    [TestMethod]
    public void UnknownEventNameGivesNull()
    {
        Assert.IsNull(ClockEventJson.Deserialize("future", """{"value":1}"""));
    }

    [TestMethod]
    public void InvalidDataThrowsJsonException()
    {
        Assert.ThrowsExactly<JsonException>(() => ClockEventJson.Deserialize(ClockEventNames.State, """{"state":"Sleeping"}"""));
    }
}

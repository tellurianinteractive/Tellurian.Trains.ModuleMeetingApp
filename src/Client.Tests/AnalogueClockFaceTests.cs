namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class AnalogueClockFaceTests
{
    private static ClockStatus Status(string time = "06:00", string message = "", string weekday = "", bool isRunning = true, bool isElapsed = true) =>
        new() { Time = time, Message = message, Weekday = weekday, IsRunning = isRunning, IsElapsed = isElapsed };

    [TestMethod]
    [DataRow("00:00", "0.0", "0.0")]
    [DataRow("03:00", "90.0", "0.0")]
    [DataRow("06:30", "195.0", "180.0")]
    [DataRow("15:45", "112.5", "270.0")]
    public void HandsPointAtTheTime(string time, string hourDegrees, string minuteDegrees)
    {
        Assert.AreEqual(hourDegrees, AnalogueClockFace.HourRotation(Status(time)));
        Assert.AreEqual(minuteDegrees, AnalogueClockFace.MinuteRotation(Status(time)));
    }

    [TestMethod]
    [DataRow(0, "0.0")]
    [DataRow(15, "90.0")]
    [DataRow(60, "360.0")]
    public void SecondHandTurnsSixDegreesPerSecond(int second, string expected)
    {
        Assert.AreEqual(expected, AnalogueClockFace.SecondRotation(second));
    }

    [TestMethod]
    public void ClockUsesAllSpaceWithoutOtherContent()
    {
        Assert.AreEqual(1.0, AnalogueClockFace.Scaling(Status(), isMaximized: false));
        Assert.AreEqual(1.0, AnalogueClockFace.Scaling(null, isMaximized: true));
    }

    [TestMethod]
    [DataRow("Short", false, 0.8)]
    [DataRow("Short", true, 0.85)]
    [DataRow("A long message that needs much more space than a short one does.", false, 0.6)]
    [DataRow("A long message that needs much more space than a short one does.", true, 0.8)]
    public void ClockMakesRoomForMessages(string message, bool isMaximized, double expected)
    {
        Assert.AreEqual(expected, AnalogueClockFace.Scaling(Status(message: message), isMaximized), 0.0001);
    }

    [TestMethod]
    public void ClockMakesRoomForQrCodeAndWeekday()
    {
        Assert.AreEqual(0.5 * 0.95, AnalogueClockFace.Scaling(Status(weekday: "Monday", isRunning: false, isElapsed: false), isMaximized: false), 0.0001);
    }

    [TestMethod]
    public void HeightHasFallbackForBrowsersWithoutDynamicViewportUnits()
    {
        var style = AnalogueClockFace.HeightStyle(Status(message: "Short"), isMaximized: false);

        Assert.AreEqual("height: calc(0.8 * min(100vw, (100vh - 300px) * 0.8)); height: calc(0.8 * min(100vw, (100dvh - 300px) * 0.8))", style);
    }
}

namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class ClockStatusExtensionsTests
{
    [TestMethod]
    [DataRow("06:30", 6.5, 30)]
    [DataRow("23:45", 23.75, 45)]
    [DataRow("", 0.0, 0)]
    public void TimeIsReadAsHoursAndMinutes(string time, double hours, int minutes)
    {
        var status = new ClockStatus { Time = time };

        Assert.AreEqual(hours, status.Hours(), 0.0001);
        Assert.AreEqual(minutes, status.Minutes());
    }

    [TestMethod]
    [DataRow(6.0, 10.0, 0.0)]
    [DataRow(5.5, 10.0, 54.545)]
    public void GameHourIsShownInRealMinutesAndSeconds(double speed, double minutes, double seconds)
    {
        var status = new ClockStatus { Speed = speed };

        Assert.AreEqual(minutes, status.MinutesPerHour());
        Assert.AreEqual(seconds, status.SecondsReminderPerHour(), 0.001);
    }

    [TestMethod]
    public void QrCodeIsShownOnlyBeforeTheClockStarts()
    {
        Assert.IsTrue(new ClockStatus { IsRunning = false, IsElapsed = false }.ShowClockQrCode());
        Assert.IsFalse(new ClockStatus { IsRunning = true, IsElapsed = true }.ShowClockQrCode());
        Assert.IsFalse(new ClockStatus { IsRunning = false, IsElapsed = true }.ShowClockQrCode());
    }

    [TestMethod]
    [DataRow(false, false, false, "stopped")]
    [DataRow(true, false, false, "fastclock")]
    [DataRow(true, true, false, "realtime")]
    [DataRow(false, false, true, "unavailable")]
    public void StatusClassFollowsTheState(bool isRunning, bool isRealtime, bool isUnavailable, string expected)
    {
        var status = new ClockStatus { IsRunning = isRunning, IsRealtime = isRealtime, IsUnavailable = isUnavailable };

        Assert.AreEqual(expected, status.StatusClass());
    }
}

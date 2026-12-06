using Tellurian.Trains.MeetingApp.Client.Tests.Helpers;

namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public sealed class DayTextTests
{
    private static readonly EnglishLocalizer Localizer = new();

    [TestMethod]
    [DataRow("Monday", 0, false, "Monday")]
    [DataRow("", 3, false, "Session 3")]
    [DataRow("", 0, false, "")]
    [DataRow("Friday", 0, true, "Friday")]
    [DataRow("", 3, true, "")]
    public void ClockShowsEitherWeekdayOrSessionNumber(string weekday, int session, bool isRealtime, string expected)
    {
        var status = new ClockStatus { Weekday = weekday, Session = session, IsRealtime = isRealtime };

        Assert.AreEqual(expected, status.DayText(Localizer));
        Assert.AreEqual(expected.Length > 0, status.HasDayText());
    }

    [TestMethod]
    public void UnknownStatusShowsNoDay()
    {
        ClockStatus? status = null;

        Assert.AreEqual(string.Empty, status.DayText(Localizer));
        Assert.IsFalse(status.HasDayText());
    }

    [TestMethod]
    [DataRow("0", false)]
    [DataRow("1", true)]
    [DataRow("", false)]
    public void SettingsTellWhetherSessionNumbersAreUsed(string dayMode, bool expected)
    {
        Assert.AreEqual(expected, new ClockSettings { DayMode = dayMode }.HasSessionNumbers());
    }
}

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class SecondHandTests
{
    [TestMethod]
    [DataRow(1.0, 60.0)]
    [DataRow(6.0, 10.0)]
    [DataRow(5.5, 10.909)]
    public void MinuteDurationIsSixtySecondsDividedBySpeed(double speed, double expectedSeconds)
    {
        Assert.AreEqual(expectedSeconds, SecondHand.MinuteDuration(speed).TotalSeconds, 0.001);
    }

    [TestMethod]
    [DataRow(0.0)]
    [DataRow(-2.0)]
    public void SpeedNotAboveZeroCountsAsRealTime(double speed)
    {
        Assert.AreEqual(TimeSpan.FromSeconds(60), SecondHand.MinuteDuration(speed));
    }

    [TestMethod]
    [DataRow(1.0, 59.5)]
    [DataRow(6.0, 9.5)]
    public void SweepEndsHalfASecondBeforeTheMinute(double speed, double expectedSeconds)
    {
        Assert.AreEqual(expectedSeconds, SecondHand.SweepDuration(speed).TotalSeconds, 0.001);
    }

    [TestMethod]
    public void PauseIsAtMostATenthOfAShortMinute()
    {
        // Speed 30: a minute is 2 seconds, so the pause is 0.2 seconds instead of 0.5.
        Assert.AreEqual(1.8, SecondHand.SweepDuration(30).TotalSeconds, 0.001);
    }

    [TestMethod]
    public void TimeOfSecondsSpreadsTheSweepEvenly()
    {
        Assert.AreEqual(TimeSpan.Zero, SecondHand.TimeOf(0, 6));
        Assert.AreEqual(4.75, SecondHand.TimeOf(30, 6).TotalSeconds, 0.001);
        Assert.AreEqual(9.5, SecondHand.TimeOf(60, 6).TotalSeconds, 0.001);
        Assert.AreEqual(9.5, SecondHand.TimeOf(75, 6).TotalSeconds, 0.001);
    }

    [TestMethod]
    [DataRow(-1.0, 0)]
    [DataRow(0.0, 0)]
    [DataRow(4.75, 30)]
    [DataRow(9.4, 59)]
    [DataRow(9.5, 60)]
    [DataRow(9.9, 60)]
    public void PositionFollowsTheSweepAndWaitsAtTwelve(double secondsSincePulse, int expected)
    {
        Assert.AreEqual(expected, SecondHand.Position(TimeSpan.FromSeconds(secondsSincePulse), 6));
    }
}

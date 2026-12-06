namespace Tellurian.Trains.MeetingApp.Client.Tests;

[TestClass]
public class ReconnectDelayTests
{
    private static readonly int[] ExpectedSeconds = [5, 10, 20, 40, 80, 120, 120];

    [TestMethod]
    public void DelayDoublesUpToTwoMinutes()
    {
        var delays = new List<TimeSpan> { ReconnectDelay.First };
        for (var i = 0; i < 6; i++) delays.Add(ReconnectDelay.After(delays[^1]));

        Assert.AreSequenceEqual(ExpectedSeconds, delays.Select(d => (int)d.TotalSeconds).ToArray());
    }
}

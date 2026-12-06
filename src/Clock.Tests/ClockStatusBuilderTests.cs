namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

/// <summary>
/// The status built from events must match the status of the polling API for the same clock state, so clients can
/// present the clock as before.
/// </summary>
[TestClass]
public sealed class ClockStatusBuilderTests
{
    private const string Password = "password";
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2022-12-01T12:00:00Z", CultureInfo.InvariantCulture);

    private static ClockServer CreateClock(Action<Settings>? configure = null)
    {
        var target = new ClockServer(ClockServerOptions.Default, new TestTimeProvider { TestTime = Now }, new NullLogger<ClockServer>());
        var settings = new Settings
        {
            StartTime = TimeSpan.FromHours(6),
            StartWeekday = Weekday.Monday,
            Speed = 60,
            Duration = TimeSpan.FromHours(12),
        };
        configure?.Invoke(settings);
        target.UpdateSettings(IPAddress.Loopback, "Admin", Password, settings);
        return target;
    }

    private static ClockStatus BuildFromEvents(ClockServer clock)
    {
        var builder = new ClockStatusBuilder();
        builder.Apply(new ClockConnectedEvent(clock.Name, "3.10.0", "192.168.1.10", 20));
        foreach (var clockEvent in clock.EventSnapshot.Events) builder.Apply(clockEvent);
        return builder.Build()!;
    }

    private static void AssertSameAsPolling(ClockServer clock, bool compareStoppingReason = false, bool compareIsElapsed = true, bool compareIsRunning = true)
    {
        var expected = clock.Status.AsApiContract();
        var actual = BuildFromEvents(clock);

        Assert.AreEqual(expected.Name, actual.Name, nameof(ClockStatus.Name));
        Assert.AreEqual(expected.Weekday, actual.Weekday, nameof(ClockStatus.Weekday));
        Assert.AreEqual(expected.Session, actual.Session, nameof(ClockStatus.Session));
        Assert.AreEqual(expected.Time, actual.Time, nameof(ClockStatus.Time));
        Assert.AreEqual(expected.IsRealtime, actual.IsRealtime, nameof(ClockStatus.IsRealtime));
        Assert.AreEqual(expected.Duration, actual.Duration, 0.001, nameof(ClockStatus.Duration));
        Assert.AreEqual(expected.Speed, actual.Speed, nameof(ClockStatus.Speed));
        Assert.AreEqual(expected.FastEndTime, actual.FastEndTime, nameof(ClockStatus.FastEndTime));
        if (compareIsRunning) Assert.AreEqual(expected.IsRunning, actual.IsRunning, nameof(ClockStatus.IsRunning));
        if (compareIsElapsed) Assert.AreEqual(expected.IsElapsed, actual.IsElapsed, nameof(ClockStatus.IsElapsed));
        Assert.AreEqual(expected.IsCompleted, actual.IsCompleted, nameof(ClockStatus.IsCompleted));
        Assert.AreEqual(expected.IsBreak, actual.IsBreak, nameof(ClockStatus.IsBreak));
        Assert.AreEqual(expected.IsPaused, actual.IsPaused, nameof(ClockStatus.IsPaused));
        Assert.AreEqual(expected.PauseReason, actual.PauseReason, nameof(ClockStatus.PauseReason));
        Assert.AreEqual(expected.PauseTime, actual.PauseTime, nameof(ClockStatus.PauseTime));
        Assert.AreEqual(expected.ExpectedResumeTimeAfterPause, actual.ExpectedResumeTimeAfterPause, nameof(ClockStatus.ExpectedResumeTimeAfterPause));
        Assert.AreEqual(expected.StoppedByUser, actual.StoppedByUser, nameof(ClockStatus.StoppedByUser));
        if (compareStoppingReason) Assert.AreEqual(expected.StoppingReason, actual.StoppingReason, nameof(ClockStatus.StoppingReason));
        Assert.AreEqual(expected.Message, actual.Message, nameof(ClockStatus.Message));
        if (!expected.IsRealtime) Assert.AreEqual(expected.RealEndTime, actual.RealEndTime, nameof(ClockStatus.RealEndTime));
    }

    [TestMethod]
    public void NotStartedClock()
    {
        using var clock = CreateClock();
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void ClockWithoutWeekdays()
    {
        using var clock = CreateClock(s => s.StartWeekday = null);
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void ClockOverMidnightWithoutWeekdays()
    {
        using var clock = CreateClock(s => { s.StartWeekday = null; s.StartTime = TimeSpan.FromHours(20); });
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    [DataRow(20, 12)]
    [DataRow(20, 30)]
    [DataRow(6, 168)]
    public void ClockWithWeekdaysOverMidnight(int startHour, int durationHours)
    {
        using var clock = CreateClock(s => { s.StartTime = TimeSpan.FromHours(startHour); s.Duration = TimeSpan.FromHours(durationHours); });
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    [DataRow(6, 12)]
    [DataRow(20, 12)]
    [DataRow(20, 60)]
    public void ClockWithSessionNumbers(int startHour, int durationHours)
    {
        using var clock = CreateClock(s => { s.DayMode = DayMode.Sessions; s.StartSession = 14; s.StartTime = TimeSpan.FromHours(startHour); s.Duration = TimeSpan.FromHours(durationHours); });
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void RunningClock()
    {
        using var clock = CreateClock();
        clock.TryStartTick("Admin", Password);
        clock.Tick();
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void ClockStoppedByUser()
    {
        using var clock = CreateClock();
        clock.TryStartTick("Admin", Password);
        clock.Tick();
        clock.TryStopTick("Station Munkeröd", Password, StopReason.Derailment);
        AssertSameAsPolling(clock, compareStoppingReason: true);
    }

    [TestMethod]
    public void ClockAtBreak()
    {
        using var clock = CreateClock(s => s.BreakTime = new TimeSpan(6, 30, 0));
        for (var i = 0; i < 30; i++) clock.Tick();
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void CompletedClock()
    {
        using var clock = CreateClock(s => s.Duration = TimeSpan.FromHours(1));
        for (var i = 0; i < 60; i++) clock.Tick();
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void ClockWithScheduledPause()
    {
        using var clock = CreateClock(s =>
        {
            s.PauseTime = new TimeSpan(13, 30, 0);
            s.PauseReason = PauseReason.Lunch;
            s.ExpectedResumeTime = new TimeSpan(14, 15, 0);
        });
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void PausedClockShowingRealTime()
    {
        using var clock = CreateClock(s =>
        {
            s.PauseTime = new TimeSpan(13, 0, 0);
            s.PauseReason = PauseReason.CoffeBreak;
            s.ExpectedResumeTime = new TimeSpan(13, 30, 0);
            s.ShowRealTimeWhenPaused = true;
        });
        clock.Tick();
        // The polling API reports a clock that shows real time as running, also while paused.
        AssertSameAsPolling(clock, compareIsRunning: false);
        Assert.IsFalse(BuildFromEvents(clock).IsRunning);
    }

    [TestMethod]
    public void RealtimeClock()
    {
        using var clock = CreateClock(s => s.IsRealtime = true);
        AssertSameAsPolling(clock, compareIsElapsed: false);
    }

    [TestMethod]
    public void ClockWithMessage()
    {
        using var clock = CreateClock(s => s.Message = new Message { DefaultText = "Fika at 15:00" });
        AssertSameAsPolling(clock);
    }

    [TestMethod]
    public void ConnectedEventGivesServerData()
    {
        using var clock = CreateClock();

        var actual = BuildFromEvents(clock);

        Assert.AreEqual("3.10.0", actual.ServerVersionNumber);
        Assert.AreEqual("192.168.1.10", actual.HostAddress);
        Assert.IsFalse(actual.IsUnavailable);
    }

    [TestMethod]
    public void NoStatusBeforeSnapshotIsComplete()
    {
        var target = new ClockStatusBuilder();
        target.Apply(new ClockConnectedEvent("Demo", "3.10.0", "192.168.1.10", 20));

        Assert.IsFalse(target.HasSnapshot);
        Assert.IsNull(target.Build());
    }

    [TestMethod]
    public void HeartbeatDoesNotChangeStatus()
    {
        Assert.IsFalse(new ClockStatusBuilder().Apply(new ClockHeartbeatEvent(Now)));
    }
}

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class TimekeepingTests
{
    private const string Password = "password";
    private static readonly DateTimeOffset Now = new(2022, 12, 1, 12, 0, 0, TimeSpan.Zero);
    private static readonly TimeSpan TickInterval = TimeSpan.FromMilliseconds(100);

    private static (ClockServer Clock, TestTimeProvider Time) CreateRunningClock(double speed, TimeSpan? duration = null)
    {
        var time = new TestTimeProvider { TestTime = Now };
        var clock = new ClockServer(ClockServerOptions.Default, time, new NullLogger<ClockServer>());
        clock.UpdateSettings(IPAddress.Loopback, "Admin", Password, new Settings
        {
            StartTime = TimeSpan.FromHours(6),
            Speed = speed,
            Duration = duration ?? TimeSpan.FromHours(12),
        });
        clock.TryStartTick("Admin", Password);
        return (clock, time);
    }

    private static void RunFor(ClockServer clock, TestTimeProvider time, TimeSpan realTime, TimeSpan tickInterval)
    {
        for (var passed = TimeSpan.Zero; passed < realTime; passed += tickInterval)
        {
            time.TestTime += tickInterval;
            clock.OnTimer();
        }
    }

    [TestMethod]
    public void FastTimeFollowsMeasuredRealTime()
    {
        var (clock, time) = CreateRunningClock(speed: 6);
        using var _ = clock;

        time.TestTime += TimeSpan.FromSeconds(10);
        clock.OnTimer();

        Assert.AreEqual(TimeSpan.FromMinutes(1), clock.Elapsed);
    }

    [TestMethod]
    public void ShortTicksDoNotDrift()
    {
        var (clock, time) = CreateRunningClock(speed: 5.5);
        using var _ = clock;

        RunFor(clock, time, TimeSpan.FromMinutes(10), TickInterval);

        Assert.AreEqual(TimeSpan.FromMinutes(55).TotalSeconds, clock.Elapsed.TotalSeconds, 0.001);
    }

    [TestMethod]
    public void MinutePulseComesWithinOneTickOfTheExactFastMinute()
    {
        // At speed 5.5 a fast minute is 10.909 real seconds; the old one second ticks gave 10 or 11 seconds.
        var (clock, time) = CreateRunningClock(speed: 5.5);
        using var _ = clock;
        var pulses = new List<TimeSpan>();
        clock.OnUpdate += (sender, e) => pulses.Add(time.TestTime - Now);

        RunFor(clock, time, TimeSpan.FromSeconds(60), TickInterval);

        Assert.HasCount(5, pulses);
        for (var minute = 1; minute <= pulses.Count; minute++)
        {
            var exact = TimeSpan.FromSeconds(60 * minute / 5.5);
            Assert.IsLessThan(TickInterval, (pulses[minute - 1] - exact).Duration(), $"Minute {minute} at {pulses[minute - 1]}, exact {exact}.");
        }
    }

    [TestMethod]
    public void SessionEndsExactlyAtTheEndTime()
    {
        var (clock, time) = CreateRunningClock(speed: 60, duration: TimeSpan.FromHours(1));
        using var _ = clock;

        time.TestTime += TimeSpan.FromSeconds(61);
        clock.OnTimer();

        Assert.AreEqual(TimeSpan.FromHours(1), clock.Elapsed);
        Assert.AreEqual(new ClockStateEvent(ClockState.Completed), clock.EventSnapshot.State);
        Assert.AreEqual("07:00", clock.EventSnapshot.Time.Time.Time);
    }

    [TestMethod]
    public void StoppedClockDoesNotCountTheTimeStopped()
    {
        var (clock, time) = CreateRunningClock(speed: 6);
        using var _ = clock;
        RunFor(clock, time, TimeSpan.FromSeconds(10), TickInterval);
        clock.TryStopTick("Station", Password, StopReason.Derailment);

        time.TestTime += TimeSpan.FromMinutes(5);
        clock.TryStartTick("Station", Password);
        RunFor(clock, time, TimeSpan.FromSeconds(10), TickInterval);

        Assert.AreEqual(TimeSpan.FromMinutes(2).TotalSeconds, clock.Elapsed.TotalSeconds, 0.001);
    }

    [TestMethod]
    public async Task TicksAndReadsInParallelSeeConsistentState()
    {
        var (clock, time) = CreateRunningClock(speed: 60);
        using var _ = clock;
        var minutes = new List<int>();

        var ticking = Task.Run(() => RunFor(clock, time, TimeSpan.FromSeconds(600), TickInterval), TestContext.CancellationToken);
        var reading = Task.Run(() =>
        {
            while (!ticking.IsCompleted)
            {
                var snapshot = clock.EventSnapshot;
                var parts = snapshot.Time.Time.Time.Split(':');
                minutes.Add(int.Parse(parts[0], CultureInfo.InvariantCulture) * 60 + int.Parse(parts[1], CultureInfo.InvariantCulture));
            }
        }, TestContext.CancellationToken);
        await Task.WhenAll(ticking, reading);

        Assert.AreEqual(TimeSpan.FromHours(10).TotalSeconds, clock.Elapsed.TotalSeconds, 0.001);
        Assert.IsTrue(minutes.Zip(minutes.Skip(1)).All(pair => pair.Second >= pair.First), "The time read never goes backwards.");
    }

    public TestContext TestContext { get; set; } = null!;
}

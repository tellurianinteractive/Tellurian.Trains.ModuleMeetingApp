namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockEventSnapshotTests
{
    private const string Password = "password";
    // Thursday 13:00 in the clock's time zone, Central Europe (UTC+1 in December).
    private static readonly DateTimeOffset Now = DateTimeOffset.Parse("2022-12-01T12:00:00Z", CultureInfo.InvariantCulture);
    private static readonly TimeSpan ClockOffset = TimeSpan.FromHours(1);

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

    private static void TickMinutes(ClockServer target, int minutes)
    {
        for (var i = 0; i < minutes; i++) target.Tick();
    }

    [TestMethod]
    public void NewClockIsNotStartedAtStartTime()
    {
        using var target = CreateClock();

        var snapshot = target.EventSnapshot;

        Assert.AreEqual(new ClockStateEvent(ClockState.NotStarted), snapshot.State);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.Monday, "06:00")), snapshot.Time);
        Assert.AreEqual(new ClockMessageEvent(string.Empty), snapshot.Message);
    }

    [TestMethod]
    public void ConfigurationDescribesSession()
    {
        using var target = CreateClock();

        var configuration = target.EventSnapshot.Configuration;

        Assert.IsFalse(configuration.IsRealtime);
        Assert.AreEqual(60, configuration.Speed);
        Assert.AreEqual(new GameTime(0, Weekday.Monday, "06:00"), configuration.Start);
        Assert.AreEqual(new GameTime(0, Weekday.Monday, "18:00"), configuration.End);
        Assert.IsNull(configuration.BreakAt);
        Assert.IsNull(configuration.ScheduledPause);
        // 12 game hours at speed 60 take 12 real minutes.
        Assert.AreEqual(new DateTimeOffset(2022, 12, 1, 13, 12, 0, ClockOffset), configuration.RealEndTime);
    }

    [TestMethod]
    public void SessionOverMidnightEndsOnNextWeekday()
    {
        using var target = CreateClock(s => s.StartTime = TimeSpan.FromHours(20));

        Assert.AreEqual(new GameTime(0, Weekday.Tuesday, "08:00"), target.EventSnapshot.Configuration.End);
    }

    [TestMethod]
    public void SessionNumbersHaveNoWeekday()
    {
        using var target = CreateClock(s => { s.DayMode = DayMode.Sessions; s.StartSession = 3; s.StartTime = TimeSpan.FromHours(20); });

        var configuration = target.EventSnapshot.Configuration;

        Assert.AreEqual(new GameTime(3, Weekday.NoDay, "20:00"), configuration.Start);
        Assert.AreEqual(new GameTime(4, Weekday.NoDay, "08:00"), configuration.End);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(3, Weekday.NoDay, "20:00")), target.EventSnapshot.Time);
    }

    [TestMethod]
    public void ClockWithoutWeekdaysHasSessionZero()
    {
        using var target = CreateClock(s => s.StartWeekday = null);

        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.NoDay, "06:00")), target.EventSnapshot.Time);
    }

    [TestMethod]
    public void TicksAdvanceGameTime()
    {
        using var target = CreateClock();

        TickMinutes(target, 41);

        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.Monday, "06:41")), target.EventSnapshot.Time);
    }

    [TestMethod]
    public void StartedClockIsRunning()
    {
        using var target = CreateClock();

        target.TryStartTick("Admin", Password);

        Assert.AreEqual(new ClockStateEvent(ClockState.Running), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ClockStoppedByUserTellsWhoAndWhy()
    {
        using var target = CreateClock();
        target.TryStartTick("Admin", Password);
        target.Tick();

        target.TryStopTick("Station Munkeröd", Password, StopReason.Derailment);

        Assert.AreEqual(new ClockStateEvent(ClockState.Stopped, "Station Munkeröd", StopReason.Derailment), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ClockStoppedThroughSettingsHasNoStoppingUser()
    {
        using var target = CreateClock();
        target.TryStartTick("Admin", Password);
        target.Tick();

        var settings = target.Settings;
        settings.IsRunning = false;
        target.UpdateSettings(IPAddress.Loopback, "Admin", Password, settings);

        Assert.AreEqual(new ClockStateEvent(ClockState.Stopped, null, StopReason.SelectStopReason), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ClockAtBreakTellsBreakTime()
    {
        using var target = CreateClock(s => s.BreakTime = new TimeSpan(6, 30, 0));
        Assert.AreEqual(new GameTime(0, Weekday.Monday, "06:30"), target.EventSnapshot.Configuration.BreakAt);

        TickMinutes(target, 30);

        Assert.AreEqual(new ClockStateEvent(ClockState.Break, BreakAt: new GameTime(0, Weekday.Monday, "06:30")), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ClockStartedAfterBreakIsRunning()
    {
        using var target = CreateClock(s => s.BreakTime = new TimeSpan(6, 30, 0));
        TickMinutes(target, 30);

        target.TryStartTick("Admin", Password);

        Assert.AreEqual(new ClockStateEvent(ClockState.Running), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ClockAtEndIsCompleted()
    {
        using var target = CreateClock(s => s.Duration = TimeSpan.FromHours(1));

        TickMinutes(target, 60);

        Assert.AreEqual(new ClockStateEvent(ClockState.Completed), target.EventSnapshot.State);
    }

    [TestMethod]
    public void ScheduledPauseIsInConfiguration()
    {
        using var target = CreateClock(s =>
        {
            s.PauseTime = new TimeSpan(13, 30, 0);
            s.PauseReason = PauseReason.Lunch;
            s.ExpectedResumeTime = new TimeSpan(14, 15, 0);
        });

        var expected = new ScheduledPause(new DateTimeOffset(2022, 12, 1, 13, 30, 0, ClockOffset), PauseReason.Lunch, new DateTimeOffset(2022, 12, 1, 14, 15, 0, ClockOffset));
        Assert.AreEqual(expected, target.EventSnapshot.Configuration.ScheduledPause);
    }

    [TestMethod]
    public void PausedClockShowsRealTimeWhenSetTo()
    {
        using var target = CreateClock(s =>
        {
            s.PauseTime = new TimeSpan(13, 0, 0);
            s.PauseReason = PauseReason.CoffeBreak;
            s.ExpectedResumeTime = new TimeSpan(13, 30, 0);
            s.ShowRealTimeWhenPaused = true;
        });

        target.Tick();

        var snapshot = target.EventSnapshot;
        Assert.AreEqual(new ClockStateEvent(ClockState.Paused, PauseReason: PauseReason.CoffeBreak, ExpectedResume: new DateTimeOffset(2022, 12, 1, 13, 30, 0, ClockOffset)), snapshot.State);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Real, new GameTime(0, Weekday.Thursday, "13:00")), snapshot.Time);
        Assert.IsFalse(snapshot.Configuration.IsRealtime);
    }

    [TestMethod]
    public void RealtimeClockIsRunningInRealTime()
    {
        using var target = CreateClock(s => s.IsRealtime = true);

        var snapshot = target.EventSnapshot;

        Assert.IsTrue(snapshot.Configuration.IsRealtime);
        Assert.IsNull(snapshot.Configuration.RealEndTime);
        Assert.AreEqual(new ClockStateEvent(ClockState.Running), snapshot.State);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Real, new GameTime(0, Weekday.Thursday, "13:00")), snapshot.Time);
    }

    [TestMethod]
    public void MessageIsInSnapshot()
    {
        using var target = CreateClock(s => s.Message = new Message { DefaultText = "Fika at 15:00" });

        Assert.AreEqual(new ClockMessageEvent("Fika at 15:00"), target.EventSnapshot.Message);
    }

    [TestMethod]
    public void CompareGivesOnlyChangedEventsInSendOrder()
    {
        using var target = CreateClock();
        var sent = target.EventSnapshot;
        target.TryStartTick("Admin", Password);
        target.Tick();

        var (_, changes) = sent.Compare(target.EventSnapshot);

        Assert.HasCount(2, changes);
        Assert.AreEqual(new ClockStateEvent(ClockState.Running), changes[0]);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.Monday, "06:01")), changes[1]);
    }

    [TestMethod]
    public void CompareWithoutChangesGivesNoEvents()
    {
        using var target = CreateClock();

        var (_, changes) = target.EventSnapshot.Compare(target.EventSnapshot);

        Assert.IsEmpty(changes);
    }

    [TestMethod]
    [DataRow(1, 0)]
    [DataRow(2, 1)]
    public void SmallRealEndTimeChangeIsNotSent(int minutes, int expectedChanges)
    {
        using var target = CreateClock();
        var sent = target.EventSnapshot;
        var moved = sent with { Configuration = sent.Configuration with { RealEndTime = sent.Configuration.RealEndTime!.Value.AddMinutes(minutes) } };

        var (next, changes) = sent.Compare(moved);

        Assert.HasCount(expectedChanges, changes);
        Assert.AreEqual(expectedChanges == 0 ? sent.Configuration : moved.Configuration, next.Configuration);
    }
}

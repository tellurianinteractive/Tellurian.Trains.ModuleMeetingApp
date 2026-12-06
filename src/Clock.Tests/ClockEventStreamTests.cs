using System.Net.ServerSentEvents;
using System.Reflection;

namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockEventStreamTests
{
    private const string Password = "password";
    private static readonly TimeSpan WaitLimit = TimeSpan.FromSeconds(5);
    private static readonly ClockConnectedEvent Connected = new("Demo", "3.10.0", "192.168.1.10", 20);
    // A long check interval, so events that arrive in the tests come from the clock's notifications.
    private static readonly ClockEventStreamTimings NotifiedOnly = new() { Check = TimeSpan.FromMinutes(1), Heartbeat = TimeSpan.FromMinutes(1) };

    public TestContext TestContext { get; set; } = null!;

    private static ClockServer CreateClock() =>
        new(ClockServerOptions.Default, new TestTimeProvider { TestTime = DateTimeOffset.Parse("2022-12-01T12:00:00Z", CultureInfo.InvariantCulture) }, new NullLogger<ClockServer>());

    [TestMethod]
    public async Task StartsWithConnectedAndSnapshot()
    {
        using var clock = CreateClock();
        await using var events = new ClockEventStream(clock, Connected, timings: NotifiedOnly).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);

        var items = new List<SseItem<ClockEvent>>();
        for (var i = 0; i < 5; i++) items.Add(await NextAsync(events));

        Assert.AreEqual(Connected, items[0].Data);
        Assert.AreEqual(TimeSpan.FromSeconds(5), items[0].ReconnectionInterval);
        Assert.AreSequenceEqual(
            new[] { ClockEventNames.Connected, ClockEventNames.Configuration, ClockEventNames.State, ClockEventNames.Message, ClockEventNames.Time }, items.Select(i => i.EventType).ToArray());
        Assert.AreSequenceEqual(clock.EventSnapshot.Events.ToArray(), items.Skip(1).Select(i => i.Data).ToArray());
    }

    [TestMethod]
    public async Task StartingClockSendsStateAtOnce()
    {
        using var clock = CreateClock();
        await using var events = new ClockEventStream(clock, Connected, timings: NotifiedOnly).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        await SkipSnapshotAsync(events);

        clock.TryStartTick("Admin", Password);
        var item = await NextAsync(events);

        Assert.AreEqual(ClockEventNames.State, item.EventType);
        Assert.AreEqual(new ClockStateEvent(ClockState.Running), item.Data);
    }

    [TestMethod]
    public async Task FastMinuteSendsTimeAtOnce()
    {
        using var clock = CreateClock();
        await using var events = new ClockEventStream(clock, Connected, timings: NotifiedOnly).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        await SkipSnapshotAsync(events);

        for (var i = 0; i < 10; i++) clock.Tick(); // Speed 6: ten one second ticks is one fast minute.
        // Ticks without start also change the state from not started, which is sent before the time.
        var item = await NextAsync(events);
        if (item.Data is ClockStateEvent) item = await NextAsync(events);

        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.NoDay, "06:01")), item.Data);
    }

    [TestMethod]
    public async Task ChangesFoundByCheckAreSent()
    {
        using var clock = CreateClock();
        var timings = new ClockEventStreamTimings { Check = TimeSpan.FromMilliseconds(50), Heartbeat = TimeSpan.FromMinutes(1) };
        await using var events = new ClockEventStream(clock, Connected, timings: timings).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        await SkipSnapshotAsync(events);

        // A tick within a fast minute does not notify; the next ones are only found by the check.
        var settings = clock.Settings;
        settings.Message = new Message { DefaultText = "Fika at 15:00" };
        clock.Settings = settings;
        var item = await NextAsync(events);

        Assert.AreEqual(new ClockMessageEvent("Fika at 15:00"), item.Data);
    }

    [TestMethod]
    public async Task HeartbeatIsSentWhenIdle()
    {
        using var clock = CreateClock();
        var timings = new ClockEventStreamTimings { Check = TimeSpan.FromMilliseconds(50), Heartbeat = TimeSpan.FromMilliseconds(200) };
        await using var events = new ClockEventStream(clock, Connected, timings: timings).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        await SkipSnapshotAsync(events);

        var item = await NextAsync(events);

        Assert.AreEqual(ClockEventNames.Heartbeat, item.EventType);
        Assert.IsInstanceOfType<ClockHeartbeatEvent>(item.Data);
    }

    [TestMethod]
    public async Task ConnectedUserIsClockUser()
    {
        using var clock = CreateClock();
        var user = new ClockStreamUser(IPAddress.Parse("192.168.1.20"), "Station Munkeröd", "3.10.0");
        await using var events = new ClockEventStream(clock, Connected, user, NotifiedOnly).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);

        await NextAsync(events);

        var clockUser = clock.ClockUsers.Single();
        Assert.AreEqual("Station Munkeröd", clockUser.UserName);
        Assert.AreEqual("3.10.0", clockUser.ClientVersion);
    }

    [TestMethod]
    public async Task EndingStreamStopsListeningToClock()
    {
        using var clock = CreateClock();
        var events = new ClockEventStream(clock, Connected, timings: NotifiedOnly).ReadAsync(TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        await SkipSnapshotAsync(events);
        Assert.IsNotNull(OnUpdateHandlers(clock));

        await events.DisposeAsync();

        Assert.IsNull(OnUpdateHandlers(clock));
    }

    [TestMethod]
    public async Task CancellationEndsStream()
    {
        using var clock = CreateClock();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken);
        await using var events = new ClockEventStream(clock, Connected, timings: NotifiedOnly).ReadAsync(cancellation.Token).GetAsyncEnumerator(cancellation.Token);
        await SkipSnapshotAsync(events);

        var next = events.MoveNextAsync().AsTask();
        await cancellation.CancelAsync();

        Assert.IsFalse(await next.WaitAsync(WaitLimit, TestContext.CancellationToken));
    }

    private async Task<SseItem<ClockEvent>> NextAsync(IAsyncEnumerator<SseItem<ClockEvent>> events)
    {
        Assert.IsTrue(await events.MoveNextAsync().AsTask().WaitAsync(WaitLimit, TestContext.CancellationToken), "The stream ended.");
        return events.Current;
    }

    private async Task SkipSnapshotAsync(IAsyncEnumerator<SseItem<ClockEvent>> events)
    {
        for (var i = 0; i < 5; i++) await NextAsync(events);
    }

    private static Delegate? OnUpdateHandlers(ClockServer clock) =>
        (Delegate?)typeof(ClockServer).GetField(nameof(ClockServer.OnUpdate), BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(clock);
}

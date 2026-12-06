namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockEventsFollowerTests
{
    private static readonly ClockConnectedEvent Connected = new("Demo", "4.1.0", "192.168.1.10", 20);
    private static readonly ClockHeartbeatEvent Heartbeat = new(DateTimeOffset.Parse("2026-12-06T10:00:00+01:00", CultureInfo.InvariantCulture));

    public TestContext TestContext { get; set; } = null!;

    private static Func<CancellationToken, IAsyncEnumerable<ClockEvent>> Fails(params ClockEvent[] before) =>
        token => ScriptedClockEventsClient.Events(before, new HttpRequestException("No server"), cancellationToken: token);

    private static Func<CancellationToken, IAsyncEnumerable<ClockEvent>> Stays(params ClockEvent[] events) =>
        token => ScriptedClockEventsClient.Events(events, thenWait: true, cancellationToken: token);

    // Reads what the follower gives until count items are read, then stops following.
    private async Task<List<ClockFollowing>> FollowAsync(ClockEventsFollower target, int count, Action<ClockEventsFollower, ClockFollowing>? onEach = null)
    {
        using var following = CancellationTokenSource.CreateLinkedTokenSource(TestContext.CancellationToken);
        following.CancelAfter(TimeSpan.FromSeconds(10));
        var result = new List<ClockFollowing>();
        await foreach (var item in target.FollowAsync("Demo", "Station", "4.1.0", following.Token))
        {
            result.Add(item);
            onEach?.Invoke(target, item);
            if (result.Count == count) break;
        }
        return result;
    }

    private static ClockUnavailable Unavailable(ClockFollowing item) =>
        item.Value as ClockUnavailable ?? throw new AssertFailedException($"Expected {nameof(ClockUnavailable)}.");

    [TestMethod]
    public async Task GivesEventsAndReportsALostConnection()
    {
        var client = new ScriptedClockEventsClient(Fails(Connected, Heartbeat));
        var target = new ClockEventsFollower(client, new ImmediateTimeProvider());

        var items = await FollowAsync(target, 3);

        Assert.IsTrue(items[0] is ClockConnectedEvent);
        Assert.IsTrue(items[1] is ClockHeartbeatEvent);
        var unavailable = Unavailable(items[2]);
        Assert.IsInstanceOfType<HttpRequestException>(unavailable.Reason);
        Assert.AreEqual(ReconnectDelay.First, unavailable.RetryIn);
    }

    [TestMethod]
    public async Task WaitsLongerAfterEachFailure()
    {
        var time = new ImmediateTimeProvider();
        var client = new ScriptedClockEventsClient(Fails(), Fails(), Fails(), Stays(Connected));
        var target = new ClockEventsFollower(client, time);

        var items = await FollowAsync(target, 4);

        TimeSpan[] expected = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(20)];
        Assert.AreSequenceEqual(expected, items.Take(3).Select(item => Unavailable(item).RetryIn).ToArray());
        Assert.AreSequenceEqual(expected, time.Waits.ToArray());
        Assert.IsTrue(items[3] is ClockConnectedEvent);
    }

    [TestMethod]
    public async Task ConnectionThatWorkedStartsTheWaitsOver()
    {
        var client = new ScriptedClockEventsClient(Fails(), Fails(), Fails(Connected), Fails());
        var target = new ClockEventsFollower(client, new ImmediateTimeProvider());

        var items = await FollowAsync(target, 5);

        TimeSpan[] expected = [TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(10)];
        Assert.AreSequenceEqual(expected, items.Where(item => item is ClockUnavailable).Select(item => Unavailable(item).RetryIn).ToArray());
    }

    [TestMethod]
    public async Task ReconnectNowConnectsAgainWithoutReportingTheClockUnavailable()
    {
        var client = new ScriptedClockEventsClient(Stays(Connected), Stays(Connected));
        var target = new ClockEventsFollower(client, new ImmediateTimeProvider());

        var items = await FollowAsync(target, 2, (follower, item) => { if (item is ClockConnectedEvent) follower.ReconnectNow(); });

        Assert.IsTrue(items.All(item => item is ClockConnectedEvent));
        Assert.AreEqual(2, client.Connections);
    }

    [TestMethod]
    public async Task ReconnectNowEndsTheWaitBeforeTheNextConnection()
    {
        // Timers of the test time provider never fire, so only ReconnectNow can end the wait.
        var client = new ScriptedClockEventsClient(Fails(), Stays(Connected));
        var target = new ClockEventsFollower(client, new TestTimeProvider());

        var items = await FollowAsync(target, 2, (follower, item) => { if (item is ClockUnavailable) follower.ReconnectNow(); });

        Assert.IsTrue(items[1] is ClockConnectedEvent);
    }

    [TestMethod]
    public async Task CancellingEndsFollowing()
    {
        var client = new ScriptedClockEventsClient(Stays(Connected));
        var target = new ClockEventsFollower(client, new ImmediateTimeProvider());
        using var following = new CancellationTokenSource();

        await Assert.ThrowsAsync<OperationCanceledException>(async () =>
        {
            await foreach (var item in target.FollowAsync("Demo", null, null, following.Token)) await following.CancelAsync();
        });
    }
}

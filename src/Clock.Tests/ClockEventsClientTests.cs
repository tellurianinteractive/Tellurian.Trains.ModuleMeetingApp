namespace Tellurian.Trains.MeetingApp.Clocks.Tests;

[TestClass]
public sealed class ClockEventsClientTests
{
    private const string Connected = "event: connected\ndata: {\"clockName\":\"Demo\",\"serverVersion\":\"3.10.0\",\"hostAddress\":\"192.168.1.10\",\"heartbeatSeconds\":1}\n\n";
    private const string Heartbeat = "event: heartbeat\ndata: {\"serverTime\":\"2026-12-05T10:12:20+01:00\"}\n\n";
    private static readonly TimeSpan ShortConnectTimeout = TimeSpan.FromMilliseconds(100);

    public TestContext TestContext { get; set; } = null!;

    [TestMethod]
    public async Task ReadsEventsInOrderAndSkipsUnknownEventsAndComments()
    {
        using var handler = new EventStreamHandler();
        handler.Stream.Write("retry: 5000\n\nevent: conn");
        handler.Stream.Write("ected\ndata: {\"clockName\":\"Demo\",\"serverVersion\":\"3.10.0\",\"hostAddress\":\"192.168.1.10\",\"heartbeatSeconds\":20}\n\n");
        handler.Stream.Write(": keep-alive\n\n");
        handler.Stream.Write("event: future\ndata: {\"value\":1}\n\n");
        handler.Stream.Write("event: state\ndata: {\"state\":\"Stopped\",\"stoppedBy\":\"Station Munkeröd\",\"stopReason\":\"Derailment\"}\n\n");
        handler.Stream.Write("event: time\ndata: {\"kind\":\"Game\",\"time\":{\"session\":0,\"weekday\":\"Monday\",\"time\":\"09:41\"}}\n\n");
        handler.Stream.Complete();

        var events = await ReadAllAsync(new ClockEventsClient(handler.Client), cancellationToken: TestContext.CancellationToken);

        Assert.HasCount(3, events);
        Assert.AreEqual(new ClockConnectedEvent("Demo", "3.10.0", "192.168.1.10", 20), events[0]);
        Assert.AreEqual(new ClockStateEvent(ClockState.Stopped, "Station Munkeröd", StopReason.Derailment), events[1]);
        Assert.AreEqual(new ClockTimeEvent(TimeKind.Game, new GameTime(0, Weekday.Monday, "09:41")), events[2]);
    }

    [TestMethod]
    public async Task RequestsEventStreamWithEscapedQuery()
    {
        using var handler = new EventStreamHandler();
        handler.Stream.Complete();

        await ReadAllAsync(new ClockEventsClient(handler.Client), "Demo Clock", "Station Munkeröd", "3.10.0", TestContext.CancellationToken);

        Assert.IsNotNull(handler.LastRequest?.RequestUri);
        Assert.AreEqual("/api/clocks/Demo%20Clock/events?user=Station%20Munker%C3%B6d&clientVersion=3.10.0", handler.LastRequest.RequestUri.PathAndQuery);
        Assert.AreEqual("text/event-stream", handler.LastRequest.Headers.Accept.Single().MediaType);
    }

    [TestMethod]
    public async Task UnknownClockThrowsHttpRequestExceptionWithNotFound()
    {
        using var handler = new EventStreamHandler { StatusCode = HttpStatusCode.NotFound };

        var exception = await Assert.ThrowsExactlyAsync<HttpRequestException>(() => ReadAllAsync(new ClockEventsClient(handler.Client), cancellationToken: TestContext.CancellationToken));

        Assert.AreEqual(HttpStatusCode.NotFound, exception.StatusCode);
    }

    [TestMethod]
    public async Task NoEventWithinConnectTimeoutThrowsTimeoutException()
    {
        using var handler = new EventStreamHandler();

        await Assert.ThrowsExactlyAsync<TimeoutException>(() => ReadAllAsync(new ClockEventsClient(handler.Client, ShortConnectTimeout), cancellationToken: TestContext.CancellationToken));
    }

    [TestMethod]
    public async Task ConnectedEventExtendsTimeoutToTwoHeartbeats()
    {
        using var handler = new EventStreamHandler();
        handler.Stream.Write(Connected);
        var target = new ClockEventsClient(handler.Client, ShortConnectTimeout);

        var reading = ReadAllAsync(target, cancellationToken: TestContext.CancellationToken);
        await Task.Delay(ShortConnectTimeout * 4, TestContext.CancellationToken);
        handler.Stream.Write(Heartbeat);
        handler.Stream.Complete();
        var events = await reading;

        Assert.HasCount(2, events);
        Assert.IsInstanceOfType<ClockHeartbeatEvent>(events[1]);
    }

    [TestMethod]
    public async Task MissedHeartbeatsThrowTimeoutException()
    {
        using var handler = new EventStreamHandler();
        handler.Stream.Write(Connected);

        await Assert.ThrowsExactlyAsync<TimeoutException>(() => ReadAllAsync(new ClockEventsClient(handler.Client, ShortConnectTimeout), cancellationToken: TestContext.CancellationToken));
    }

    [TestMethod]
    public async Task CallerCancellationIsNotReportedAsTimeout()
    {
        using var handler = new EventStreamHandler();
        handler.Stream.Write(Connected);
        using var cancellation = new CancellationTokenSource(ShortConnectTimeout);

        await Assert.ThrowsAsync<OperationCanceledException>(() => ReadAllAsync(new ClockEventsClient(handler.Client), cancellationToken: cancellation.Token));
    }

    private static async Task<List<ClockEvent>> ReadAllAsync(
        ClockEventsClient target,
        string clockName = "Demo",
        string? userName = "Stefan",
        string? clientVersion = "3.10.0",
        CancellationToken cancellationToken = default)
    {
        var events = new List<ClockEvent>();
        await foreach (var clockEvent in target.ReadAsync(clockName, userName, clientVersion, cancellationToken))
        {
            events.Add(clockEvent);
        }
        return events;
    }
}

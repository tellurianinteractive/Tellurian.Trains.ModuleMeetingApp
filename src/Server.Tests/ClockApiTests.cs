namespace Tellurian.Trains.MeetingApp.Server.Tests;

/// <summary>
/// The HTTP API of the running server, end to end. Each test creates its own clock, so tests can run in parallel.
/// </summary>
[TestClass]
public sealed class ClockApiTests
{
    private const string AdministratorPassword = "secret";
    private const string UserPassword = "user";
    private static FastclockFactory Factory = null!;

    public TestContext TestContext { get; set; } = null!;

    // The factory creates its server on first use, which is not thread-safe: start it before tests run in parallel,
    // or two tests may each get their own server.
    [ClassInitialize]
    public static void Initialize(TestContext context)
    {
        Factory = new FastclockFactory();
        _ = Factory.Server;
    }

    [ClassCleanup]
    public static void Cleanup() => Factory.Dispose();

    private static string NewClockName() => $"Test{Guid.NewGuid():N}"[..12];

    private static ClockSettings NewSettings(string clock) =>
        new() { Name = clock, AdministratorPassword = AdministratorPassword, UserPassword = UserPassword, StartTime = "06:00", Speed = 6, DurationHours = 12 };

    private async Task<(HttpClient Http, string Clock)> CreateClockAsync()
    {
        var http = Factory.CreateClient();
        var clock = NewClockName();
        var response = await http.PostAsJsonAsync("api/clocks/create?user=Tester", NewSettings(clock), TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.Created, response.StatusCode, await response.Content.ReadAsStringAsync(TestContext.CancellationToken));
        return (http, clock);
    }

    [TestMethod]
    public async Task AvailableClocksIncludeTheDemoClock()
    {
        using var http = Factory.CreateClient();

        var clocks = await http.GetFromJsonAsync<string[]>("api/clocks/available", TestContext.CancellationToken);

        Assert.IsNotNull(clocks);
        Assert.Contains(ClockSettings.DemoClockName, clocks);
    }

    [TestMethod]
    public async Task CreatedClockIsAvailableWithItsSettings()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;

        var clocks = await http.GetFromJsonAsync<string[]>("api/clocks/available", TestContext.CancellationToken);
        var settings = await http.GetFromJsonAsync<ClockSettings>($"api/clocks/{clock}/settings?password={AdministratorPassword}", TestContext.CancellationToken);

        Assert.Contains(clock, clocks!);
        Assert.AreEqual(clock, settings!.Name);
        Assert.AreEqual(6, settings.Speed);
    }

    [TestMethod]
    public async Task CreatingAnExistingClockIsAConflict()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;

        var response = await http.PostAsJsonAsync("api/clocks/create?user=Tester", NewSettings(clock), TestContext.CancellationToken);

        Assert.AreEqual(HttpStatusCode.Conflict, response.StatusCode);
    }

    [TestMethod]
    [DataRow("clientVersion")]
    [DataRow("client")]
    public async Task PollingRecordsTheClientVersion(string parameter)
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;

        await http.GetFromJsonAsync<ClockStatus>($"api/clocks/{clock}/Time?user=Station&{parameter}=3.9.0", TestContext.CancellationToken);
        var users = await http.GetFromJsonAsync<ClockUser[]>($"api/clocks/{clock}/users?password={UserPassword}", TestContext.CancellationToken);

        Assert.AreEqual("3.9.0", users!.Single(u => u.UserName == "Station").ClientVersion);
    }

    [TestMethod]
    public async Task StartingAndStoppingRequireAUserAndPassword()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;

        Assert.AreEqual(HttpStatusCode.BadRequest, (await http.PutAsync($"api/clocks/{clock}/start?password={UserPassword}", null, TestContext.CancellationToken)).StatusCode);
        Assert.AreEqual(HttpStatusCode.Unauthorized, (await http.PutAsync($"api/clocks/{clock}/start?user=Station&password=wrong", null, TestContext.CancellationToken)).StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, (await http.PutAsync($"api/clocks/{clock}/start?user=Station&password={AdministratorPassword}", null, TestContext.CancellationToken)).StatusCode);
        Assert.AreEqual(HttpStatusCode.BadRequest, (await http.PutAsync($"api/clocks/{clock}/stop?user=Station&password={UserPassword}&reason=NoSuchReason", null, TestContext.CancellationToken)).StatusCode);
        Assert.AreEqual(HttpStatusCode.OK, (await http.PutAsync($"api/clocks/{clock}/stop?user=Station&password={UserPassword}&reason=Derailment", null, TestContext.CancellationToken)).StatusCode);

        var status = await http.GetFromJsonAsync<ClockStatus>($"api/clocks/{clock}/Time", TestContext.CancellationToken);
        Assert.IsFalse(status!.IsRunning);
        Assert.AreEqual("Station", status.StoppedByUser);
        Assert.AreEqual("Derailment", status.StoppingReason);
    }

    [TestMethod]
    public async Task UnknownClockIsNotFound()
    {
        using var http = Factory.CreateClient();

        Assert.AreEqual(HttpStatusCode.NotFound, (await http.GetAsync("api/clocks/NoSuchClock/Time", TestContext.CancellationToken)).StatusCode);
        Assert.AreEqual(HttpStatusCode.NotFound, (await http.PutAsync("api/clocks/NoSuchClock/start?user=Station", null, TestContext.CancellationToken)).StatusCode);
    }

    [TestMethod]
    public async Task EventStreamStartsWithSnapshotAndPushesChanges()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;
        using var stream = new HttpClient(Factory.Server.CreateHandler()) { BaseAddress = Factory.Server.BaseAddress };
        await using var events = stream.CreateClockEventsClient().ReadAsync(clock, "Station", "4.0.0", TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);

        var snapshot = new List<ClockEvent>();
        for (var i = 0; i < 5; i++) snapshot.Add(await NextAsync(events));
        await http.PutAsync($"api/clocks/{clock}/start?user=Station&password={AdministratorPassword}", null, TestContext.CancellationToken);
        var change = await NextAsync(events);

        Assert.IsInstanceOfType<ClockConnectedEvent>(snapshot[0]);
        Assert.AreEqual(clock, ((ClockConnectedEvent)snapshot[0]).ClockName);
        Assert.AreEqual(new ClockStateEvent(ClockState.NotStarted), snapshot[2]);
        Assert.AreEqual(new ClockStateEvent(ClockState.Running), change);
    }

    [TestMethod]
    public async Task SavedSettingsArePushedToTheEventStream()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;
        using var stream = new HttpClient(Factory.Server.CreateHandler()) { BaseAddress = Factory.Server.BaseAddress };
        await using var events = stream.CreateClockEventsClient().ReadAsync(clock, null, null, TestContext.CancellationToken).GetAsyncEnumerator(TestContext.CancellationToken);
        for (var i = 0; i < 5; i++) await NextAsync(events);

        var settings = await http.GetFromJsonAsync<ClockSettings>($"api/clocks/{clock}/settings?password={AdministratorPassword}", TestContext.CancellationToken);
        settings!.Message = "Fika at 15:00";
        var saved = await http.PutAsJsonAsync($"api/clocks/{clock}/settings?user=Tester&password={AdministratorPassword}", settings, TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.OK, saved.StatusCode);

        Assert.AreEqual(new ClockMessageEvent("Fika at 15:00"), await NextAsync(events));
    }

    [TestMethod]
    public async Task ClockWithSessionNumbersShowsTheSessionAndNoWeekday()
    {
        using var http = Factory.CreateClient();
        var clock = NewClockName();
        var settings = NewSettings(clock);
        settings.DayMode = "1";
        settings.StartSession = "3";
        settings.StartWeekday = "5";
        var created = await http.PostAsJsonAsync("api/clocks/create?user=Tester", settings, TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);

        var saved = await http.GetFromJsonAsync<ClockSettings>($"api/clocks/{clock}/settings?password={AdministratorPassword}", TestContext.CancellationToken);
        var status = await http.GetFromJsonAsync<ClockStatus>($"api/clocks/{clock}/Time", TestContext.CancellationToken);

        Assert.AreEqual("1", saved!.DayMode);
        Assert.AreEqual("3", saved.StartSession);
        Assert.AreEqual(3, status!.Session);
        Assert.AreEqual(string.Empty, status.Weekday);
    }

    [TestMethod]
    public async Task ClockWithWeekdaysShowsTheWeekdayAndNoSession()
    {
        using var http = Factory.CreateClient();
        var clock = NewClockName();
        var settings = NewSettings(clock);
        settings.StartWeekday = "5";
        var created = await http.PostAsJsonAsync("api/clocks/create?user=Tester", settings, TestContext.CancellationToken);
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);

        var status = await http.GetFromJsonAsync<ClockStatus>($"api/clocks/{clock}/Time", TestContext.CancellationToken);

        Assert.AreEqual("Friday", status!.Weekday);
        Assert.AreEqual(0, status.Session);
    }

    [TestMethod]
    public async Task FollowerGivesTheClocksEventsFromTheServer()
    {
        var (http, clock) = await CreateClockAsync();
        using var _ = http;
        using var stream = new HttpClient(Factory.Server.CreateHandler()) { BaseAddress = Factory.Server.BaseAddress };
        var follower = new ClockEventsFollower(stream.CreateClockEventsClient());
        var builder = new ClockStatusBuilder();

        await foreach (var following in follower.FollowAsync(clock, "Station", "4.1.0", TestContext.CancellationToken))
        {
            var clockEvent = following.Value as ClockEvent ?? throw new AssertFailedException($"The clock was unavailable: {following.Value}");
            builder.Apply(clockEvent);
            if (builder.HasSnapshot) break;
        }

        Assert.AreEqual(clock, builder.Build()!.Name);
    }

    [TestMethod]
    public async Task EventStreamOfUnknownClockIsNotFound()
    {
        using var http = Factory.CreateClient();
        var events = http.CreateClockEventsClient().ReadAsync("NoSuchClock", null, null, TestContext.CancellationToken);

        var exception = await Assert.ThrowsExactlyAsync<HttpRequestException>(async () => { await foreach (var _ in events) { } });

        Assert.AreEqual(HttpStatusCode.NotFound, exception.StatusCode);
    }

    [TestMethod]
    public async Task OpenApiDocumentDescribesTheEventStream()
    {
        using var http = Factory.CreateClient();

        var document = await http.GetStringAsync("openapi/v3/openapi.json", TestContext.CancellationToken);

        Assert.Contains("/api/clocks/{clock}/events", document);
        Assert.Contains("ClockTimeEvent", document);
        Assert.DoesNotContain("$type", document);
    }

    private async Task<ClockEvent> NextAsync(IAsyncEnumerator<ClockEvent> events)
    {
        Assert.IsTrue(await events.MoveNextAsync().AsTask().WaitAsync(TimeSpan.FromSeconds(10), TestContext.CancellationToken), "The event stream ended.");
        return events.Current;
    }
}

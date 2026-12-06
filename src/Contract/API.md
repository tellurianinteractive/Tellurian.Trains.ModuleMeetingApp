# Fastclock Web API Contract
This NuGet package is intended for client applications to the Fastclock Server App.
It targets .NET 11, and its JSON serialization is source generated, so it works with trimming and native AOT.

The OpenAPI document `fastclock-openapi.json`, attached to each GitHub release, describes the same API,
including JSON schemas for all data and events, for clients in other languages.

## Server Sent Events
`GET /api/clocks/{clock}/events?user={user}&clientVersion={version}` streams the clock's time and status.
The stream starts with a full snapshot (events `connected`, `configuration`, `state`, `message` and `time`),
then sends only events that change, and a `heartbeat` when nothing else was sent for the interval given in `connected`.

Read the events with `IClockEventsClient`. Register it with `services.AddClockEventsClient()`, which uses the
registered `HttpClient`, or create one with `httpClient.CreateClockEventsClient()`:

```csharp
var client = httpClient.CreateClockEventsClient(); // HttpClient.BaseAddress is the server.
await foreach (var clockEvent in client.ReadAsync("Demo", "Station A", "1.0.0", cancellationToken))
{
    switch (clockEvent)
    {
        case ClockTimeEvent time: Show(time.Time); break;
        case ClockStateEvent state: Show(state.State); break;
        // ...
    }
}
```

One call is one connection. When the stream ends or throws (`HttpRequestException`, or `TimeoutException`
when heartbeats are missing), wait a few seconds and read again: every connection starts with a full snapshot.

`ClockEventsFollower` does that for you. It connects again whenever the connection is lost, waiting 5 seconds
after the first failure and longer after each one, up to 2 minutes, and gives `ClockUnavailable` each time:

```csharp
var follower = new ClockEventsFollower(httpClient.CreateClockEventsClient());
await foreach (var following in follower.FollowAsync("Demo", "Station A", "1.0.0", cancellationToken))
{
    switch (following)
    {
        case ClockUnavailable unavailable: ShowUnavailable(unavailable.RetryIn); break;
        case ClockEvent clockEvent: Apply(clockEvent); break;
    }
}
```

Call `follower.ReconnectNow()` to connect again at once, for example when an app comes back from the background.

To present the clock with the data of the polling API, apply each event to a `ClockStatusBuilder`
and call `Build()` to get a `ClockStatus`. Use a new builder for each connection, that is, at each `ClockConnectedEvent`.

Reasons and weekdays are sent as the names of `PauseReason`, `StopReason` and `Weekday`.

A game time has either a session number or a weekday, never both. A clock counts days as weekdays, or as session
numbers when its setting `dayMode` is `"1"`, starting at `startSession` (1 to 14). With session numbers, `session` is
set and `weekday` is `NoDay`; with weekdays, `session` is 0. Without days, both are empty.

## Polling
`GET /api/clocks/{clock}/Time` and `ClockStatus` still work for existing clients. New clients should use the events.

## Finding a local server
A clock server on a local network advertises itself with mDNS (DNS-SD) as service type `_fastclock._tcp`.
The TXT record has `path` (the API base path, `/api/clocks`), `scheme` (`http` or `https`) and `version`.
Connect to `{scheme}://{address}:{port}{path}`. Look again after every network change.

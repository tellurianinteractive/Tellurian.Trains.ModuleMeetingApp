using System.Net.Http.Headers;
using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

internal sealed class ClockEventsClient(HttpClient http, TimeSpan? connectTimeout = null) : IClockEventsClient
{
    private const string EventStreamMediaType = "text/event-stream";
    private const int MissedHeartbeatsBeforeTimeout = 2;
    private static readonly TimeSpan DefaultConnectTimeout = TimeSpan.FromSeconds(30);

    private readonly HttpClient _http = http;
    private readonly TimeSpan _connectTimeout = connectTimeout ?? DefaultConnectTimeout;

    public async IAsyncEnumerable<ClockEvent> ReadAsync(
        string clockName,
        string? userName,
        string? clientVersion,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        using var watchdog = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        watchdog.CancelAfter(_connectTimeout);

        using var request = new HttpRequestMessage(HttpMethod.Get, EventsUri(clockName, userName, clientVersion));
        request.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(EventStreamMediaType));

        HttpResponseMessage response;
        Stream stream;
        try
        {
            (response, stream) = await ConnectAsync(request, watchdog.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw ConnectionLost(_connectTimeout);
        }

        using (response)
        await using (stream.ConfigureAwait(false))
        {
            var timeout = _connectTimeout;
            var parser = SseParser.Create(stream, static (eventName, data) => ClockEventJson.Deserialize(eventName, data));
            var events = parser.EnumerateAsync(watchdog.Token).GetAsyncEnumerator(watchdog.Token);
            await using (events.ConfigureAwait(false))
            {
                while (true)
                {
                    bool hasEvent;
                    try
                    {
                        hasEvent = await events.MoveNextAsync().ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                    {
                        throw ConnectionLost(timeout);
                    }
                    if (!hasEvent) break;

                    var clockEvent = events.Current.Data;
                    if (clockEvent is ClockConnectedEvent connected)
                    {
                        timeout = TimeSpan.FromSeconds(connected.HeartbeatSeconds * MissedHeartbeatsBeforeTimeout);
                    }
                    watchdog.CancelAfter(timeout);
                    if (clockEvent is not null) yield return clockEvent;
                }
            }
        }
    }

    private async Task<(HttpResponseMessage Response, Stream Stream)> ConnectAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var response = await _http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        try
        {
            response.EnsureSuccessStatusCode();
            return (response, await response.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false));
        }
        catch
        {
            response.Dispose();
            throw;
        }
    }

    private static string EventsUri(string clockName, string? userName, string? clientVersion) =>
        $"api/clocks/{Uri.EscapeDataString(clockName)}/events?user={Uri.EscapeDataString(userName ?? string.Empty)}&clientVersion={Uri.EscapeDataString(clientVersion ?? string.Empty)}";

    private static TimeoutException ConnectionLost(TimeSpan timeout) =>
        new($"No event from the clock server within {timeout.TotalSeconds:0} seconds, the connection is considered lost.");
}

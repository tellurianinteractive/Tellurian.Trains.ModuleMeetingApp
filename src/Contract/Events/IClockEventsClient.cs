namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Reads the Server Sent Events of a clock, GET /api/clocks/{clock}/events.
/// </summary>
/// <remarks>
/// <para>
/// One call to <see cref="ReadAsync"/> is one connection. Reconnecting is left to the caller, because when to
/// reconnect depends on the app, for example when a phone app becomes visible again. A typical caller loops:
/// read events until the stream ends or throws, show the clock as unavailable, wait a few seconds and read again.
/// Every new connection starts with a full snapshot, so no state needs to be kept between connections.
/// </para>
/// <para>
/// Register it with <c>services.AddClockEventsClient()</c>, which uses the registered <see cref="HttpClient"/>, or
/// create one with <c>httpClient.CreateClockEventsClient()</c>. The <see cref="HttpClient.BaseAddress"/> must be the
/// server. <see cref="HttpClient.Timeout"/> only applies until the response headers are received, so it does not end
/// the long lived connection; lost connections are detected by the missing heartbeats.
/// </para>
/// </remarks>
public interface IClockEventsClient
{
    /// <summary>
    /// Connects to a clock's event stream and reads its events until the server ends the stream.
    /// </summary>
    /// <param name="clockName">Name of the clock.</param>
    /// <param name="userName">Name of the user or station, shown in the clock's list of users, or null.</param>
    /// <param name="clientVersion">Version of the client app, or null.</param>
    /// <param name="cancellationToken">Cancels reading, for example when the page is closed.</param>
    /// <returns>
    /// The events in the order the server sent them. Events this version does not know are skipped.
    /// </returns>
    /// <exception cref="HttpRequestException">
    /// The server could not be reached, or did not accept the request. <see cref="HttpRequestException.StatusCode"/>
    /// is <see cref="HttpStatusCode.NotFound"/> when the clock does not exist.
    /// </exception>
    /// <exception cref="TimeoutException">
    /// No event arrived in time: within 30 seconds of connecting, or two heartbeat intervals after that.
    /// The connection is considered lost.
    /// </exception>
    /// <exception cref="JsonException">The server sent invalid data for an event.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    IAsyncEnumerable<ClockEvent> ReadAsync(string clockName, string? userName, string? clientVersion, CancellationToken cancellationToken = default);
}

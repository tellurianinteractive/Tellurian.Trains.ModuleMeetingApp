using System.Runtime.CompilerServices;

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Follows a clock's event stream and connects again whenever the connection is lost, for clients that want to show
/// the clock as long as they run. Built on <see cref="IClockEventsClient"/>, which reads one connection.
/// </summary>
/// <remarks>
/// <para>
/// Every new connection starts with a full snapshot, so a client that rebuilds its state from a
/// <see cref="ClockConnectedEvent"/> needs nothing more. When a connection fails, <see cref="ClockUnavailable"/> is
/// given and the follower waits before connecting again: <see cref="ReconnectDelay.First"/>, then longer after each
/// failure, up to <see cref="ReconnectDelay.Maximum"/>. A connection that worked starts the waits over.
/// </para>
/// <para>
/// Use one follower for one clock at a time. <see cref="ReconnectNow"/> connects again at once, for example when a
/// page becomes visible again and the browser may have closed the connection meanwhile.
/// </para>
/// </remarks>
/// <param name="client">Reads each connection.</param>
/// <param name="timeProvider">The time the waits are measured in; <see cref="TimeProvider.System"/> when null.</param>
public sealed class ClockEventsFollower(IClockEventsClient client, TimeProvider? timeProvider = null)
{
    private readonly IClockEventsClient _client = client;
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;
    private readonly Lock _lock = new();
    private CancellationTokenSource? _connection;

    /// <summary>
    /// Follows a clock until <paramref name="cancellationToken"/> is cancelled.
    /// </summary>
    /// <param name="clockName">Name of the clock.</param>
    /// <param name="userName">Name of the user or station, shown in the clock's list of users, or null.</param>
    /// <param name="clientVersion">Version of the client app, or null.</param>
    /// <param name="cancellationToken">Ends following.</param>
    /// <returns>The clock's events, and <see cref="ClockUnavailable"/> each time a connection fails.</returns>
    /// <exception cref="OperationCanceledException"><paramref name="cancellationToken"/> was cancelled.</exception>
    public async IAsyncEnumerable<ClockFollowing> FollowAsync(
        string clockName,
        string? userName,
        string? clientVersion,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var retryDelay = ReconnectDelay.First;
        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();
            using var connection = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            lock (_lock) _connection = connection;
            try
            {
                Exception? reason = null;
                var reconnectNow = false;
                var events = _client.ReadAsync(clockName, userName, clientVersion, connection.Token).GetAsyncEnumerator(connection.Token);
                await using (events.ConfigureAwait(false))
                {
                    while (true)
                    {
                        try
                        {
                            if (!await events.MoveNextAsync().ConfigureAwait(false)) break;
                        }
                        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                        {
                            reconnectNow = true;
                            break;
                        }
                        catch (Exception ex) when (ex is HttpRequestException or TimeoutException or JsonException or IOException)
                        {
                            reason = ex;
                            break;
                        }
                        if (events.Current is ClockConnectedEvent) retryDelay = ReconnectDelay.First;
                        yield return events.Current;
                    }
                }
                if (reconnectNow) continue;

                yield return new ClockUnavailable(reason, retryDelay);
                try
                {
                    await Task.Delay(retryDelay, _timeProvider, connection.Token).ConfigureAwait(false);
                    retryDelay = ReconnectDelay.After(retryDelay);
                }
                catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
                {
                    retryDelay = ReconnectDelay.First;
                }
            }
            finally
            {
                lock (_lock)
                {
                    if (_connection == connection) _connection = null;
                }
            }
        }
    }

    /// <summary>
    /// Ends the current connection, or the wait before the next, and connects again at once.
    /// </summary>
    public void ReconnectNow()
    {
        lock (_lock) _connection?.Cancel();
    }
}

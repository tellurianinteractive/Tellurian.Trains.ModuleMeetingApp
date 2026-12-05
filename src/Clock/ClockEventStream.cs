using System.Net.ServerSentEvents;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Tellurian.Trains.MeetingApp.Clocks;

/// <remarks>
/// Changes are sent as soon as the clock notifies them through <see cref="IClock.OnUpdate"/>. The clock is also
/// checked every <see cref="ClockEventStreamTimings.Check"/>, for changes it does not notify, such as the minutes of
/// real time. Only events that differ from the last sent are sent, so notifications can be frequent.
/// </remarks>
internal sealed class ClockEventStream(
    IClock clock,
    ClockConnectedEvent connected,
    ClockStreamUser? user = null,
    ClockEventStreamTimings? timings = null,
    TimeProvider? timeProvider = null)
{
    private readonly IClock _clock = clock;
    private readonly ClockConnectedEvent _connected = connected;
    private readonly ClockStreamUser? _user = user;
    private readonly ClockEventStreamTimings _timings = timings ?? new();
    private readonly TimeProvider _timeProvider = timeProvider ?? TimeProvider.System;

    public async IAsyncEnumerable<SseItem<ClockEvent>> ReadAsync([EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var changed = Channel.CreateBounded<bool>(new BoundedChannelOptions(1) { FullMode = BoundedChannelFullMode.DropWrite, SingleReader = true });
        void OnUpdate(object? sender, string clockName) => changed.Writer.TryWrite(true);

        _clock.OnUpdate += OnUpdate;
        try
        {
            RefreshUser();
            var userRefreshedAt = _timeProvider.GetTimestamp();
            var sent = _clock.EventSnapshot;
            yield return Item(_connected) with { ReconnectionInterval = _timings.Reconnection };
            foreach (var clockEvent in sent.Events) yield return Item(clockEvent);
            var sentAt = _timeProvider.GetTimestamp();

            using var timer = new PeriodicTimer(_timings.Check, _timeProvider);
            Task<bool>? tick = null;
            Task<bool>? notified = null;
            while (true)
            {
                tick ??= timer.WaitForNextTickAsync(cancellationToken).AsTask();
                notified ??= changed.Reader.WaitToReadAsync(cancellationToken).AsTask();
                var completed = await Task.WhenAny(tick, notified).ConfigureAwait(false);
                if (completed.IsCanceled || cancellationToken.IsCancellationRequested) yield break;
                if (completed == tick) tick = null;
                else
                {
                    changed.Reader.TryRead(out _);
                    notified = null;
                }

                (sent, var changes) = sent.Compare(_clock.EventSnapshot);
                foreach (var clockEvent in changes) yield return Item(clockEvent);
                if (changes.Count > 0) sentAt = _timeProvider.GetTimestamp();

                if (_timeProvider.GetElapsedTime(sentAt) >= _timings.Heartbeat)
                {
                    yield return Item(new ClockHeartbeatEvent(_timeProvider.GetUtcNow().ToOffset(_clock.UtcOffset)));
                    sentAt = _timeProvider.GetTimestamp();
                }
                if (_timeProvider.GetElapsedTime(userRefreshedAt) >= _timings.UserRefresh)
                {
                    RefreshUser();
                    userRefreshedAt = _timeProvider.GetTimestamp();
                }
            }
        }
        finally
        {
            _clock.OnUpdate -= OnUpdate;
        }
    }

    private void RefreshUser()
    {
        if (_user is not null) _clock.UpdateUser(_user.IPAddress, _user.UserName, _user.ClientVersion);
    }

    private static SseItem<ClockEvent> Item(ClockEvent clockEvent) => new(clockEvent, ClockEventNames.Of(clockEvent));
}

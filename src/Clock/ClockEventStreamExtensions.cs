using System.Net.ServerSentEvents;

namespace Tellurian.Trains.MeetingApp.Clocks;

public static class ClockEventStreamExtensions
{
    extension(IClock clock)
    {
        /// <summary>
        /// The Server Sent Events of one connection to the clock: first a full snapshot, then the events that change,
        /// until <paramref name="cancellationToken"/> is cancelled, normally when the client disconnects.
        /// </summary>
        /// <param name="connected">The first event, describing the server.</param>
        /// <param name="user">The connected user, registered as a clock user while connected, or null.</param>
        /// <param name="timings">Timings, or null for the defaults.</param>
        /// <param name="timeProvider">Time source, or null for the system time.</param>
        /// <param name="cancellationToken">Ends the stream.</param>
        public IAsyncEnumerable<SseItem<ClockEvent>> ReadEventsAsync(
            ClockConnectedEvent connected,
            ClockStreamUser? user = null,
            ClockEventStreamTimings? timings = null,
            TimeProvider? timeProvider = null,
            CancellationToken cancellationToken = default) =>
            new ClockEventStream(clock, connected, user, timings, timeProvider).ReadAsync(cancellationToken);
    }
}

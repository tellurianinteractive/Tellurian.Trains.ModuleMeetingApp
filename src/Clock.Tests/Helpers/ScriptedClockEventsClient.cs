namespace Tellurian.Trains.MeetingApp.Clocks.Tests.Helpers;

// Each connection plays the next script; after the last script, a connection waits until it is cancelled.
internal sealed class ScriptedClockEventsClient(params Func<CancellationToken, IAsyncEnumerable<ClockEvent>>[] scripts) : IClockEventsClient
{
    private readonly Func<CancellationToken, IAsyncEnumerable<ClockEvent>>[] _scripts = scripts;
    private int _connections;

    public int Connections => Volatile.Read(ref _connections);

    public IAsyncEnumerable<ClockEvent> ReadAsync(string clockName, string? userName, string? clientVersion, CancellationToken cancellationToken = default)
    {
        var index = Interlocked.Increment(ref _connections) - 1;
        return index < _scripts.Length ? _scripts[index](cancellationToken) : WaitUntilCancelled(cancellationToken);
    }

    public static async IAsyncEnumerable<ClockEvent> Events(IEnumerable<ClockEvent> events, Exception? failure = null, bool thenWait = false, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        foreach (var clockEvent in events)
        {
            await Task.Yield();
            yield return clockEvent;
        }
        if (failure is not null) throw failure;
        if (thenWait) await Task.Delay(Timeout.Infinite, cancellationToken);
    }

    private static async IAsyncEnumerable<ClockEvent> WaitUntilCancelled([System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Delay(Timeout.Infinite, cancellationToken);
        yield break;
    }
}

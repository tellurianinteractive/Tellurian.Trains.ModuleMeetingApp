namespace Tellurian.Trains.MeetingApp.Clocks.Tests.Helpers;

// Both the wall clock and the monotonic timestamps follow TestTime, so tests control the passing of real time.
// Its timers never fire by themselves; a test calls the timer callback after moving TestTime.
// TestTime starts at a recent date: time zone offsets for year 1 differ between Windows and Linux (local mean time).
internal sealed class TestTimeProvider : TimeProvider
{
    private readonly Lock _lock = new();
    private DateTimeOffset _testTime = new(2022, 12, 1, 12, 0, 0, TimeSpan.Zero);

    // Locked, as tests may move the time on one thread while the clock reads it on another.
    public DateTimeOffset TestTime
    {
        get { lock (_lock) return _testTime; }
        set { lock (_lock) _testTime = value; }
    }

    public override DateTimeOffset GetUtcNow() => TestTime;
    public override long GetTimestamp() => TestTime.UtcTicks;
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period) => new ManualTimer();

    private sealed class ManualTimer : ITimer
    {
        public bool Change(TimeSpan dueTime, TimeSpan period) => true;
        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}

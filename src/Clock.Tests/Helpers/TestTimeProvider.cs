namespace Tellurian.Trains.MeetingApp.Clocks.Tests.Helpers;

// Both the wall clock and the monotonic timestamps follow TestTime, so tests control the passing of real time.
// Its timers never fire by themselves; a test calls the timer callback after moving TestTime.
internal sealed class TestTimeProvider : TimeProvider
{
    public DateTimeOffset TestTime { get; set; }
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

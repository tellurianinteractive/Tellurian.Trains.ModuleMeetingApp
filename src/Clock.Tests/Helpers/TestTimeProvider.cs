namespace Tellurian.Trains.MeetingApp.Clocks.Tests.Helpers;

internal sealed class TestTimeProvider : ITimeProvider
{
    public DateTimeOffset TestTime { get; set; }
    public DateTimeOffset UtcNow => TestTime;
}

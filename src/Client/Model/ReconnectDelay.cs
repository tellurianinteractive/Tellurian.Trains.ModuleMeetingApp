namespace Tellurian.Trains.MeetingApp.Client.Model;

// How long the clock page waits before reconnecting to a clock that is unavailable: longer after each failure.
public static class ReconnectDelay
{
    public static readonly TimeSpan First = TimeSpan.FromSeconds(5);
    public static readonly TimeSpan Maximum = TimeSpan.FromMinutes(2);

    public static TimeSpan After(TimeSpan previous) => previous * 2 > Maximum ? Maximum : previous * 2;
}

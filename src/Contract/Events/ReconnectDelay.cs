namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// How long to wait before connecting again to a clock that is unavailable: longer after each failure.
/// </summary>
public static class ReconnectDelay
{
    /// <summary>The wait after the first failure, and after a connection that worked.</summary>
    public static readonly TimeSpan First = TimeSpan.FromSeconds(5);

    /// <summary>The longest wait.</summary>
    public static readonly TimeSpan Maximum = TimeSpan.FromMinutes(2);

    /// <summary>The wait after the one given: twice as long, but at most <see cref="Maximum"/>.</summary>
    public static TimeSpan After(TimeSpan previous) => previous * 2 > Maximum ? Maximum : previous * 2;
}

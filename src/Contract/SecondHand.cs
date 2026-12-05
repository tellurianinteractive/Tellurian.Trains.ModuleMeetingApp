namespace Tellurian.Trains.MeetingApp.Contracts;

/// <summary>
/// Timing of a station clock's second hand. The server sends whole minutes only; like a real station clock, the
/// second hand starts at each minute pulse (a time event), sweeps the 60 seconds slightly faster than a minute, and
/// waits at 12 for the next pulse.
/// </summary>
public static class SecondHand
{
    /// <summary>
    /// The time the second hand waits at 12 before the next minute pulse, at normal clock speeds.
    /// </summary>
    public static readonly TimeSpan PauseAtTwelve = TimeSpan.FromSeconds(0.5);

    private const int SecondsPerMinute = 60;
    private const double MaximumPauseShare = 0.1;

    /// <summary>
    /// Real duration of one clock minute.
    /// </summary>
    /// <param name="speed">Clock speed; 1 for real time. Values not above 0 count as 1.</param>
    public static TimeSpan MinuteDuration(double speed) => TimeSpan.FromSeconds(SecondsPerMinute / (speed > 0 ? speed : 1));

    /// <summary>
    /// Real duration of the sweep from 0 to 60 seconds: a minute minus <see cref="PauseAtTwelve"/>, or minus at most
    /// a tenth of the minute at high speeds, so the hand still moves.
    /// </summary>
    /// <param name="speed">Clock speed; 1 for real time.</param>
    public static TimeSpan SweepDuration(double speed)
    {
        var minute = MinuteDuration(speed);
        var pause = minute * MaximumPauseShare < PauseAtTwelve ? minute * MaximumPauseShare : PauseAtTwelve;
        return minute - pause;
    }

    /// <summary>
    /// Real time after the minute pulse when the second hand reaches a second.
    /// </summary>
    /// <param name="second">0 to 60, where 60 is back at 12.</param>
    /// <param name="speed">Clock speed; 1 for real time.</param>
    public static TimeSpan TimeOf(int second, double speed) => SweepDuration(speed) * Math.Clamp(second, 0, SecondsPerMinute) / SecondsPerMinute;

    /// <summary>
    /// The second the hand points at, a given real time after the minute pulse: 0 to 60, where 60 is back at 12,
    /// waiting for the next pulse.
    /// </summary>
    /// <param name="sinceMinutePulse">Real time since the minute pulse.</param>
    /// <param name="speed">Clock speed; 1 for real time.</param>
    public static int Position(TimeSpan sinceMinutePulse, double speed)
    {
        if (sinceMinutePulse <= TimeSpan.Zero) return 0;
        var second = (int)Math.Floor(SecondsPerMinute * (sinceMinutePulse / SweepDuration(speed)));
        return Math.Min(second, SecondsPerMinute);
    }
}

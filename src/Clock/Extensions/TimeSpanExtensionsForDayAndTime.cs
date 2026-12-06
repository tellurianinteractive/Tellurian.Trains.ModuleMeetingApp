namespace Tellurian.Trains.MeetingApp.Clocks;

public static class TimeSpanExtensionsForDayAndTime
{
    extension(TimeSpan time)
    {
        public TimeSpan AsTimeOnly() => new (time.Hours, time.Minutes, time.Seconds);

        /// <summary>
        /// The time of day part of a day-and-time value, including fractions of seconds.
        /// </summary>
        public TimeSpan TimeOfDay() => TimeSpan.FromTicks(((time.Ticks % TimeSpan.TicksPerDay) + TimeSpan.TicksPerDay) % TimeSpan.TicksPerDay);
    }

    extension(TimeSpan timeOfDay)
    {
        /// <summary>
        /// True if a time of day occurs in the interval after <paramref name="from"/> up to and including <paramref name="to"/>,
        /// also when the interval passes midnight.
        /// </summary>
        public bool IsPassedBetween(TimeSpan from, TimeSpan to)
        {
            var interval = to - from;
            if (interval <= TimeSpan.Zero) return false;
            if (interval >= TimeSpan.FromDays(1)) return true;
            var untilNext = timeOfDay.TimeOfDay() - from.TimeOfDay();
            if (untilNext <= TimeSpan.Zero) untilNext += TimeSpan.FromDays(1);
            return untilNext <= interval;
        }
    }
}

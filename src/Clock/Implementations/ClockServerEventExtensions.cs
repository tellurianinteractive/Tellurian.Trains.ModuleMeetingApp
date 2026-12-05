namespace Tellurian.Trains.MeetingApp.Clocks.Implementations;

/// <summary>
/// Maps a <see cref="ClockServer"/>'s state to Server Sent Events data.
/// </summary>
internal static class ClockServerEventExtensions
{
    private static readonly TimeSpan OneDay = TimeSpan.FromDays(1);

    extension(ClockServer me)
    {
        public ClockEventSnapshot AsEventSnapshot()
        {
            var now = me.TimeProvider.UtcNow.ToOffset(me.UtcOffset);
            return new(
                me.AsConfigurationEvent(now),
                me.AsStateEvent(),
                new ClockMessageEvent(me.Message.DefaultText ?? string.Empty),
                me.AsTimeEvent());
        }

        /// <summary>
        /// True when the clock is set to show real time. When paused, the clock may also show real time, but it is
        /// still a game time clock.
        /// </summary>
        private bool IsRealtimeMode => me.IsRealtime && !(me.IsPaused && me.ShowRealTimeWhenPaused);

        private ClockConfigurationEvent AsConfigurationEvent(DateTimeOffset now) => new(
            me.IsRealtimeMode,
            me.Speed,
            me.GameTimeOf(me.StartDayAndTime),
            me.GameTimeOf(me.FastEndAndDayTime),
            me.BreakAt,
            me.PauseAt is { } pauseAt ? new ScheduledPause(pauseAt.ToOffset(me.UtcOffset), me.PauseReason, me.ExpectedResumeAt) : null,
            me.RealEndTime(now),
            me.ShowRealTimeWhenPaused);

        private ClockStateEvent AsStateEvent() =>
            me.IsRealtimeMode ? new(ClockState.Running) :
            me.IsCompleted ? new(ClockState.Completed) :
            me.IsRunning ? new(ClockState.Running) :
            me.IsPaused ? new(ClockState.Paused, PauseReason: me.PauseReason, ExpectedResume: me.ExpectedResumeAt) :
            me.IsBreak ? new(ClockState.Break, BreakAt: me.BreakAt) :
            me.Elapsed == TimeSpan.Zero ? new(ClockState.NotStarted) :
            new(ClockState.Stopped, string.IsNullOrWhiteSpace(me.StoppingUser) ? null : me.StoppingUser, me.StopReason);

        private ClockTimeEvent AsTimeEvent() =>
            me.IsRealtime ?
            new(TimeKind.Real, new GameTime(0, (Weekday)me.RealDayAndTime.WeekdayNumber(), me.RealDayAndTime.TimeOfDay().AsTime())) :
            new(TimeKind.Game, me.GameTimeOf(me.FastTime));

        /// <summary>
        /// A game day and time as <see cref="GameTime"/>: the session counts days from the start weekday, and is 0
        /// when the clock has no weekdays.
        /// </summary>
        private GameTime GameTimeOf(TimeSpan dayAndTime) =>
            me.StartWeekday == Weekday.NoDay ?
            new(0, Weekday.NoDay, dayAndTime.TimeOfDay().AsTime()) :
            new(dayAndTime.Days - (int)me.StartWeekday + 1, (Weekday)dayAndTime.WeekdayNumber(), dayAndTime.TimeOfDay().AsTime());

        /// <summary>
        /// The game time of the break: the coming one, or the one the clock has stopped at.
        /// </summary>
        private GameTime? BreakAt
        {
            get
            {
                if (!me.BreakTime.HasValue) return null;
                var fastTime = me.FastTime;
                var sameDay = TimeSpan.FromDays(fastTime.Days) + me.BreakTime.Value.TimeOfDay();
                var breakAt =
                    me.IsBreak ? (sameDay <= fastTime ? sameDay : sameDay - OneDay) :
                    sameDay > fastTime ? sameDay : sameDay + OneDay;
                return me.GameTimeOf(breakAt);
            }
        }

        private DateTimeOffset? ExpectedResumeAt =>
            me.PauseAt is { } pauseAt && me.ExpectedResumeTime.HasValue ? (pauseAt + me.PauseDuration).ToOffset(me.UtcOffset) : null;

        /// <summary>
        /// Forecasted real end time in whole minutes, truncated like the polling API. Null in realtime mode, where
        /// there is no game end.
        /// </summary>
        private DateTimeOffset? RealEndTime(DateTimeOffset now)
        {
            if (me.IsRealtimeMode || me.Speed <= 0) return null;
            var end = now + (me.RealEndAndDayTimeWithPause - me.RealDayAndTime);
            return new DateTimeOffset(end.Year, end.Month, end.Day, end.Hour, end.Minute, 0, end.Offset);
        }
    }
}

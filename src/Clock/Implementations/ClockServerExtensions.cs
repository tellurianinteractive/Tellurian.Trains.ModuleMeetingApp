namespace Tellurian.Trains.MeetingApp.Clocks.Implementations;

internal static class ClockServerExtensions
{
    extension(TimeSpan me)
    {
        public int WeekdayNumber() =>
            me.Days == 0 ? 0 :
            (me.Days - 1) % 7 + 1;
    }

    extension(ClockServerOptions me)
    {
        public Settings AsSettings() =>
            me == null ? throw new ArgumentNullException(nameof(me)) :
            new()
            {
                Name = me.Name,
                AdministratorPassword = me.Password,
                Duration = me.Duration,
                StartTime = me.StartTime,
                Speed = me.Speed
            };
    }

    extension(ClockServer me)
    {
        public Settings AsSettings() =>
            new()
            {
                AdministratorPassword = me.AdministratorPassword,
                BreakTime = me.BreakTime,
                Duration = me.Duration,
                ExpectedResumeTime = me.ExpectedResumeTime,
                IsRealtime = me.IsRealtime,
                IsRunning = me.IsRunning,
                FastTime = me.FastTime,
                Message = me.Message,
                Name = me.Name,
                PauseReason = me.PauseReason,
                PauseTime = me.PauseTime,
                ShowRealTimeWhenPaused = me.ShowRealTimeWhenPaused,
                Speed = me.Speed,
                StartTime = me.StartTime,
                StartWeekday = me.StartWeekday,
                DayMode = me.DayMode,
                StartSession = me.StartSession,
                UserPassword = me.UserPassword
            };

        public Status AsStatus() =>
            new()
            {
                Duration = me.Duration,
                ExpectedResumeTimeAfterPause = me.ExpectedResumeTime,
                FastEndTime = me.FastEndAndDayTime,
                HostAddress = DnsExtensions.GetLocalIPAddress(),
                IsBreak = me.IsBreak,
                IsCompleted = me.IsCompleted,
                IsElapsed = me.Elapsed > TimeSpan.Zero,
                IsPaused = me.IsPaused,
                IsRealtime = me.IsRealtime,
                IsRunning = me.IsRunning || me.IsRealtime,
                Message = me.Message.DefaultText ?? "",
                Name = me.Name,
                PauseReason = me.PauseReason,
                PauseTime = me.PauseTime,
                RealEndTime = me.RealEndAndDayTimeWithPause,
                Speed = me.Speed,
                StoppedByUser = me.StoppingUser ?? "",
                StoppingReason = me.StopReason,
                Time = me.Time,
                Weekday = me.Weekday,
                Session = me.Session
            };
    }
}

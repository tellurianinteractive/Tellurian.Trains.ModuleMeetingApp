namespace Tellurian.Trains.MeetingApp.Clocks;

public static class SettingsExtensions
{
    extension(Settings me)
    {
        public ClockSettings AsApiContract() =>
           me == null ? throw new ArgumentNullException(nameof(me)) :
           new ()
           {
               AdministratorPassword = me.AdministratorPassword ?? ClockSettings.DemoClockPassword,
               BreakTime = me.BreakTime.AsTimeOrEmpty(),
               DurationHours = me.Duration?.TotalHours,
               ExpectedResumeTime = me.ExpectedResumeTime.AsTimeOrEmpty(),
               IsElapsed = me.FastTime > TimeSpan.FromDays((int)(me.StartWeekday ?? Weekday.NoDay)) + (me.StartTime ?? TimeSpan.Zero),
               IsRunning = me.IsRunning,
               Message = me.Message?.DefaultText ?? string.Empty,
               Mode = me.IsRealtime ? "1" : "0",
               Name = me.Name,
               OverriddenElapsedTime = string.Empty,
               PauseReason = ((int)me.PauseReason).ToString(CultureInfo.CurrentCulture),
               PauseTime = me.PauseTime.AsTimeOrEmpty(),
               ShowRealTimeWhenPaused = me.ShowRealTimeWhenPaused,
               Speed = me.Speed,
               StartTime = me.StartTime.AsTimeOrEmpty(),
               StartWeekday = me.StartWeekday is null ? string.Empty : ((int)me.StartWeekday).ToString(CultureInfo.CurrentCulture),
               UserPassword = me.UserPassword ?? string.Empty
           };
    }

    extension(ClockSettings me)
    {
        public Settings AsSettings() =>
            me == null ? throw new ArgumentNullException(nameof(me)) :
            new ()
            {
                AdministratorPassword = me.AdministratorPassword,
                BreakTime = me.BreakTime.AsTimeSpanOrNull(),
                Duration = me.DurationHours.AsTotalHours(),
                ExpectedResumeTime = me.ExpectedResumeTime.AsTimeSpanOrNull(),
                IsRealtime = me.Mode == "1",
                IsRunning = me.IsRunning,
                Message = new Message { DefaultText = me.Message ?? string.Empty },
                Name = me.Name,
                OverriddenElapsedTime = me.OverriddenElapsedTime.AsTimeSpanOrNull(),
                PauseReason = (PauseReason)int.Parse(me.PauseReason, CultureInfo.CurrentCulture),
                PauseTime = me.PauseTime.AsTimeSpanOrNull(),
                ShouldRestart = me.ShouldRestart,
                ShowRealTimeWhenPaused = me.ShowRealTimeWhenPaused,
                Speed = me.Speed,
                StartTime = me.StartTime.AsTimeSpanOrNull(),
                StartWeekday = (Weekday)int.Parse(me.StartWeekday, CultureInfo.CurrentCulture),
                UserPassword = me.UserPassword,
            };
    }
}

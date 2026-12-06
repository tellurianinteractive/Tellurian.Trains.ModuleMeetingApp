namespace Tellurian.Trains.MeetingApp.Clocks;

public static class SettingsExtensions
{
    extension(Settings me)
    {
        /// <summary>
        /// The day number the game starts at: the start session with session numbers, otherwise the start weekday.
        /// </summary>
        public int StartDay =>
            me.DayMode == DayMode.Sessions ? Math.Clamp(me.StartSession ?? 1, 1, ClockSettings.MaxStartSession) :
            (int)(me.StartWeekday ?? Weekday.NoDay);

        public ClockSettings AsApiContract() =>
           me == null ? throw new ArgumentNullException(nameof(me)) :
           new ()
           {
               AdministratorPassword = me.AdministratorPassword ?? ClockSettings.DemoClockPassword,
               BreakTime = me.BreakTime.AsTimeOrEmpty(),
               DurationHours = me.Duration?.TotalHours,
               ExpectedResumeTime = me.ExpectedResumeTime.AsTimeOrEmpty(),
               DayMode = ((int)me.DayMode).ToString(CultureInfo.InvariantCulture),
               IsElapsed = me.FastTime > TimeSpan.FromDays(me.StartDay) + (me.StartTime ?? TimeSpan.Zero),
               IsRunning = me.IsRunning,
               Message = me.Message?.DefaultText ?? string.Empty,
               Mode = me.IsRealtime ? "1" : "0",
               Name = me.Name,
               OverriddenElapsedTime = string.Empty,
               PauseReason = ((int)me.PauseReason).ToString(CultureInfo.CurrentCulture),
               PauseTime = me.PauseTime.AsTimeOrEmpty(),
               ShowRealTimeWhenPaused = me.ShowRealTimeWhenPaused,
               Speed = me.Speed,
               StartSession = (me.StartSession ?? 1).ToString(CultureInfo.InvariantCulture),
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
                DayMode = int.TryParse(me.DayMode, CultureInfo.InvariantCulture, out var dayMode) && Enum.IsDefined((DayMode)dayMode) ? (DayMode)dayMode : DayMode.Weekdays,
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
                StartSession = int.TryParse(me.StartSession, CultureInfo.InvariantCulture, out var startSession) ? startSession : null,
                StartTime = me.StartTime.AsTimeSpanOrNull(),
                StartWeekday = (Weekday)int.Parse(me.StartWeekday, CultureInfo.CurrentCulture),
                UserPassword = me.UserPassword,
            };
    }
}

using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using System.Diagnostics.CodeAnalysis;

namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class ClockStatusExtensions
{
    extension(ClockStatus me)
    {
        public string StatusClass()
        {
            if (me?.IsUnavailable != false) return "unavailable";
            if (me.IsRealtime) return "realtime";
            if (me.IsRunning) return "fastclock";
            return "stopped";
        }

        private double MinutesPerGameHour() => 60 / (me.Speed < 0 ? 1 : me.Speed);

        public double MinutesPerHour() => me.IsRealtime ? 60 : Math.Floor(me.MinutesPerGameHour());

        public double SecondsReminderPerHour()
        {
            var gameHour = me.MinutesPerGameHour();
            return (gameHour - Math.Floor(gameHour)) * 60;
        }

        public string PauseMessage(IStringLocalizer<App> localizer) =>
            me.PauseReason.EqualsCaseInsensitive(PauseReason.NoReason.ToString()) ? string.Empty :
            me.PauseReason.EqualsCaseInsensitive(PauseReason.DoneForToday.ToString()) ? $"{localizer[me.PauseReason]}." :
            $"{localizer["GameIsPausedFor"]} {localizer[me.PauseReason]}.";

        public string PauseStatus(IStringLocalizer<App> localizer) =>
            me.PauseTime.HasValue() ?
                me.ExpectedResumeTimeAfterPause.HasValue() ? string.Format(CultureInfo.CurrentCulture, localizer["PauseBetweenTimeForReason"].Value, me.PauseTime, me.ExpectedResumeTimeAfterPause, localizer[me.PauseReason]) :
                me.PauseReason.Is(PauseReason.DoneForToday) ? string.Format(CultureInfo.CurrentCulture, localizer["StopsAtTimeForReason"].Value, me.PauseTime, localizer[me.PauseReason]) :
                me.PauseReason.Is(PauseReason.HallIsClosing) ? string.Format(CultureInfo.CurrentCulture, localizer["StopsAtTimeForReason"].Value, me.PauseTime, localizer[me.PauseReason]) :
                string.Format(CultureInfo.CurrentCulture, localizer["PauseAtTimeForReason"].Value, me.PauseTime, localizer[me.PauseReason]) :
            string.Empty;
    }

    extension(ClockStatus? me)
    {
        public double SecondsPerGameMinute() => 60 / (me is null || me.Speed < 0 || me.IsRealtime ? 1 : me.Speed);

        public double Hours() => me.HasTime() ? double.Parse(me.Time[..2], CultureInfo.InvariantCulture) + me.Minutes() / 60.0 : 0;

        public int Minutes() => me.HasTime() ? int.Parse(me.Time[3..], CultureInfo.InvariantCulture) : 0;

        public bool IsClientVersionCompatibleWithServerVersion() =>
            me is null || string.IsNullOrWhiteSpace(me.ServerVersionNumber) || me.ServerVersionNumber.StartsWith(ClientVersion.Value.ComparableVersionNumber(), StringComparison.Ordinal);

        public string TimeFontSize(Registration? registration) =>
            me.HasMessageText(40) ? "24vw" :
            me.HasMessageText(20) ? "28vw" :
            me.ShowClockQrCode() ? "24vw":
            registration?.DisplayTimeMaximized == false ? "32vw" :
            "35vw";

        /// <summary>
        /// True when the clock shows a day: a weekday, or a session number when the clock counts sessions.
        /// </summary>
        public bool HasDayText() => me is not null && (me.Weekday.HasValue() || !me.IsRealtime && me.Session > 0);

        /// <summary>
        /// The day to show: the weekday, or the session number when the clock counts sessions instead of weekdays.
        /// </summary>
        public string DayText(IStringLocalizer<App> localizer) =>
            me is null ? string.Empty :
            me.Weekday.HasValue() ? localizer[me.Weekday] :
            !me.IsRealtime && me.Session > 0 ? string.Format(CultureInfo.CurrentCulture, localizer["SessionNumber"].Value, me.Session) :
            string.Empty;

        public bool ShowClockQrCode() => me?.IsRunning == false && me?.IsElapsed == false;

        [SuppressMessage("Design", "CA1055:URI-like return values should not be strings", Justification = "The URL is used as text, encoded in a QR code.")]
        public string ClockUrl(NavigationManager navigator) =>
            me is null ? string.Empty :
                $"{navigator.BaseUri.Replace("localhost", me.HostAddress, StringComparison.OrdinalIgnoreCase)}clock/{me.Name}";

        public string StoppingMessage(IStringLocalizer<App> localizer) =>
            me is null ? string.Empty :
            me.StoppingReason == nameof(StopReason.Other) ? string.Format(CultureInfo.CurrentCulture, localizer["StoppedByUser"].Value, me.StoppedByUser) :
            string.Format(CultureInfo.CurrentCulture, localizer["UserHasStoppedOfReason"].Value, me.StoppedByUser, localizer[me.StoppingReason]);

        public bool ShowStoppingMessage() =>
            me is not null && !me.IsRealtime && me.StoppedByUser.HasValue() && me.StoppingReason.HasValue();

        public string GameEndTimeStatus(IStringLocalizer<App> localizer) =>
            me is null ? string.Empty :
            me.PauseTime.HasValue() && me.PauseReason.Is(PauseReason.DoneForToday) || me.PauseReason.Is(PauseReason.HallIsClosing) ? string.Empty :
            string.Format(CultureInfo.CurrentCulture, localizer["GameEndsAtTime"].Value, me.FastEndTime, me.RealEndTime);
    }

    extension(double minutesPerHour)
    {
        public string MinutesPerHour() =>
            minutesPerHour > 10 ? "" :
            minutesPerHour > 9.75 ? "10" :
            minutesPerHour > 9.25 ? "9½" :
            minutesPerHour > 8.75 ? "9" :
            minutesPerHour > 8.25 ? "9½" :
            minutesPerHour > 7.75 ? "8" :
            minutesPerHour > 7.25 ? "7½" :
            minutesPerHour > 6.75 ? "7" :
            minutesPerHour > 6.25 ? "6½" :
            minutesPerHour > 5.75 ? "6" :
            minutesPerHour > 5.25 ? "5½" :
            minutesPerHour > 4.75 ? "5" :
            minutesPerHour > 4.25 ? "4½" :
            minutesPerHour > 3.75 ? "4" :
            minutesPerHour > 3.25 ? "3½" :
            minutesPerHour > 2.75 ? "3" :
            minutesPerHour > 2.25 ? "2½" :
            minutesPerHour > 1.75 ? "2" :
            minutesPerHour > 1.25 ? "1½" :
            minutesPerHour > 0.75 ? "1" :
            "";
    }

    extension([NotNullWhen(true)] ClockStatus? me)
    {
        private bool HasTime() => me is not null && me.Time.Length == 5;

        public bool HasMessageText(int minLength = 1)
            => me is not null && (me.Message.Length >= minLength || me.IsPaused || me.IsUnavailable || (me.StoppedByUser.HasValue() && me.StoppingReason != nameof(Contracts.Models.StopReason.Other)));
    }
}


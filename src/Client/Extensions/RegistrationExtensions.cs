using System.Diagnostics.CodeAnalysis;

namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class RegistrationExtensions
{
    extension([NotNullWhen(true)] Registration? me)
    {
        public bool IsWithUserNameAndPassword() =>
            me.IsWithUserName() && !string.IsNullOrEmpty(me?.ClockPassword);

        public bool IsWithUserNameAndClockName() =>
            me.IsWithUserName() && !string.IsNullOrWhiteSpace(me?.ClockName);

        public bool IsWithUserName() =>
            me is not null && me.UserName != ClockSettings.UnknownUserName && !string.IsNullOrWhiteSpace(me.UserName);

        public bool IsAnalogue() =>
            me is not null && me.Display.Equals(nameof(DisplayMode.Analogue), StringComparison.OrdinalIgnoreCase);
    }

    extension(Registration me)
    {
        /// <summary>
        /// The user may administer a clock that is being created, or a clock whose administrator password the user has
        /// registered, together with a user name.
        /// </summary>
        public bool IsAdministratorOf(string? administratorPassword, bool isNewClock) =>
            isNewClock || (me.IsWithUserNameAndPassword() && me.ClockPassword == administratorPassword);
    }
}

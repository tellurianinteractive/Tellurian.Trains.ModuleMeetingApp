namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class ClockSettingsExtensions
{
    extension(ClockSettings me)
    {
        public bool HasSessionNumbers() => me.DayMode == ((int)DayMode.Sessions).ToString(CultureInfo.InvariantCulture);
    }
}

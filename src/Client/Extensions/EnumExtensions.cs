namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class EnumExtensions
{
    public static IEnumerable<(int value, string display)> Displays => 
        Enum.GetValues<DisplayMode>().Select(v => ((int)v, v.ToString()));

    public static IEnumerable<(int value, string display)> Weekdays => 
        Enum.GetValues<Weekday>().Select(v => ((int)v, v.ToString()));

    public static IEnumerable<int> Sessions =>
        Enumerable.Range(1, ClockSettings.MaxStartSession);

    public static IEnumerable<(int value, string display)> PauseReasons => 
        Enum.GetValues<PauseReason>().Select(v => ((int)v, v.ToString()));

    public static IEnumerable<(int value, string display)> StopReasons => 
        Enum.GetValues<StopReason>().Select(v => ((int)v, v.ToString()));

    public static IEnumerable<(int value, string display)> Themes => 
        Enum.GetValues<Theme>().Select(v => ((int)v, v.ToString()));
}

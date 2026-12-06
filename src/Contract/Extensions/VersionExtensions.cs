namespace Tellurian.Trains.MeetingApp.Client;

public static class VersionExtensions
{
    extension(Version me)
    {
        public string VersionNumber() => me.ToString();

        public string ComparableVersionNumber() => $"{me.Major}.{me.Minor}";

        public string ThreeDigitsVersionNumber() => $"{me.Major}.{me.Minor}.{me.Build}";
    }
}

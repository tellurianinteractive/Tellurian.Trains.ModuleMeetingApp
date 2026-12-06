using System.Reflection;

namespace Tellurian.Trains.MeetingApp.Client;

public static class ClientVersion
{
    extension(string serverVersion)
    {
        public bool IsCompatibleWithServerVersion() => 
            VersionNumber.StartsWith(serverVersion, StringComparison.Ordinal);
    }

    public static Version Value =>
        Assembly.GetExecutingAssembly()?.GetName().Version ?? new Version("0.0.0.0");

    public static string VersionNumber => Value.ThreeDigitsVersionNumber();
}

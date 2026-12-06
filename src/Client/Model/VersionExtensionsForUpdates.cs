namespace Tellurian.Trains.MeetingApp.Client.Model;

public static class VersionExtensionsForUpdates
{
    extension(Version clientVersion)
    {
        public bool IsOlderThan(string? serverVersion) =>
            Version.TryParse(serverVersion, out var server) && Release(clientVersion) < Release(server);
    }

    private static Version Release(Version version) => new(version.Major, version.Minor, Math.Max(version.Build, 0));
}

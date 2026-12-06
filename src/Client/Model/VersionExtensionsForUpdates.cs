namespace Tellurian.Trains.MeetingApp.Client.Model;

public static class VersionExtensionsForUpdates
{
    extension(Version clientVersion)
    {
        /// <summary>
        /// True when the server runs a newer release than this client: compared by major, minor and patch.
        /// A server version with only major and minor counts as patch 0.
        /// </summary>
        public bool IsOlderThan(string? serverVersion) =>
            Version.TryParse(serverVersion, out var server) && Release(clientVersion) < Release(server);
    }

    private static Version Release(Version version) => new(version.Major, version.Minor, Math.Max(version.Build, 0));
}

namespace Tellurian.Trains.MeetingApp.Client.Model;

// Decides when to look for a new version of the app: when the server runs a newer release, and only once per server
// version, so a release that cannot be loaded does not cause repeated attempts.
public sealed class NewVersionCheck(Version clientVersion)
{
    private readonly Version _clientVersion = clientVersion;
    private string? _lookedFor;

    public bool ShouldLookFor(string? serverVersion)
    {
        if (!_clientVersion.IsOlderThan(serverVersion) || serverVersion == _lookedFor) return false;
        _lookedFor = serverVersion;
        return true;
    }
}

namespace Tellurian.Trains.MeetingApp.Client.Services;

public interface IAppUpdateService
{
    /// <summary>
    /// Reloads the page when a new version of the app takes over. Call once, when the app starts.
    /// </summary>
    Task ReloadOnNewVersionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Looks for a new version of the app when the server runs a newer release than this client.
    /// </summary>
    Task UpdateIfOlderThanAsync(string? serverVersion, CancellationToken cancellationToken = default);
}

namespace Tellurian.Trains.MeetingApp.Client.Services;

public interface IAppUpdateService
{
    Task ReloadOnNewVersionAsync(CancellationToken cancellationToken = default);

    Task UpdateIfOlderThanAsync(string? serverVersion, CancellationToken cancellationToken = default);
}

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

/// <summary>
/// Client of the clock API. Register it with <c>services.AddClocksService()</c>, which uses the registered
/// <see cref="HttpClient"/>; <see cref="IClockService"/> and <see cref="IClockAdministratorService"/> resolve to the
/// same instance.
/// </summary>
public interface IClocksService : IClockAdministratorService
{
    /// <returns>The server version, or empty when the server cannot be reached.</returns>
    Task<string> GetServerVersionAsync(CancellationToken cancellationToken = default);
}

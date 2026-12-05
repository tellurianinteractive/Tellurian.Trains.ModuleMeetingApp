namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public interface IClockAdministratorService : IClockService
{
    Task<HttpResponseMessage> CreateAsync(string? userName, ClockSettings settings, CancellationToken cancellationToken = default);
    Task<IEnumerable<ClockUser>?> GetCurrentUsersAsync(string? clockName, string? administratorPassword, CancellationToken cancellationToken = default);
    Task<ClockSettings?> GetSettingsAsync(string? clockName, string? administratorPassword, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> StartAsync(string clockName, string? clockPassword, string? userName, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> StopAsync(string clockName, string? clockPassword, string? userName, string stopReason, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> UpdateAsync(string clockName, string? userName, string? administratorPassword, ClockSettings settings, CancellationToken cancellationToken = default);
    Task<HttpResponseMessage> UpdateUserAsync(string clockName, string? clockPassword, string? userName, string? clientVersionNumber, CancellationToken cancellationToken = default);
}

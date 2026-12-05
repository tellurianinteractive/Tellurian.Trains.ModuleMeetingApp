namespace Tellurian.Trains.MeetingApp.Client.Services;

public interface IRegistrationsService
{
    Task<bool> SetAsync(Registration registration, CancellationToken cancellationToken = default);
    Task<Registration> GetAsync(CancellationToken cancellationToken = default);
    Task<Registration> UseAvailableClockOnlyAsync(IEnumerable<string>? availableClocks, CancellationToken cancellationToken = default);
}

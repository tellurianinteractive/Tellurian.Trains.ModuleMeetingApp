namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public interface IClockService
{
    Task<IEnumerable<string>> AvailableClocksAsync(CancellationToken cancellationToken = default);
    Task<ClockStatus?> GetStatusAsync(string clockName, string? userName, string? clientVersion, CancellationToken cancellationToken = default);
}

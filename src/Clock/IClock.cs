namespace Tellurian.Trains.MeetingApp.Clocks;

public interface IClock
{
    string Name { get; }
    TimeSpan UtcOffset { get; }
    DateTimeOffset LastAccessedTime { get; }
    Settings Settings { get; }
    Status Status { get; }
    /// <summary>
    /// The current configuration, state, message and time as Server Sent Events data.
    /// </summary>
    ClockEventSnapshot EventSnapshot { get; }
    IEnumerable<User> ClockUsers { get; }

    event EventHandler? OnUpdate;

    bool UpdateSettings(IPAddress? ipAddress, string? userName, string? password, Settings settings);
    bool UpdateUser(IPAddress? ipAddress, string? userName, string? clientVersion = "");
    bool IsUser(string? password);
    bool IsAdministrator(string? password);
    bool TryStartTick(string? userName, string? password);
    bool TryStopTick(string? userName, string? password, StopReason reason);
}

namespace Tellurian.Trains.MeetingApp.Clocks;

public sealed class User(IPAddress ipAddress, string? userName, string? clientVersion, DateTimeOffset lastUsedTime) : IEquatable<User>
{
    public IPAddress IPAddress { get; } = ipAddress;
    public string? UserName { get; private set; } = userName;
    public string? ClientVersion { get; private set; } = clientVersion;
    public DateTimeOffset LastUsedTime { get; private set; } = lastUsedTime;
    /// <summary>
    /// Records a new request from the user. A request without client version keeps the known client version.
    /// </summary>
    public void Update(string? userName, string? clientVersion, DateTimeOffset lastUsedTime)
    {
        LastUsedTime = lastUsedTime;
        UserName = userName;
        if (!string.IsNullOrWhiteSpace(clientVersion)) ClientVersion = clientVersion;
    }
    public override string ToString() => $"{UserName ?? "Unknown"}@{IPAddress} {LastUsedTime}";
    public override bool Equals(object? obj) => obj is User other && Equals(other);
    public bool Equals(User? other) => other is not null && other.IPAddress == IPAddress;
    public override int GetHashCode() => UserName is null ? IPAddress.GetHashCode() : HashCode.Combine(UserName, IPAddress);
}

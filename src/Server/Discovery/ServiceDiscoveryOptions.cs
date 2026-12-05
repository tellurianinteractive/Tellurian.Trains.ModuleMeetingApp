namespace Tellurian.Trains.MeetingApp.Server.Discovery;

public sealed record ServiceDiscoveryOptions
{
    public const string SectionName = "ServiceDiscovery";

    public bool Enabled { get; init; } = true;
    public string InstanceName { get; init; } = string.Empty;
}

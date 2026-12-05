namespace Tellurian.Trains.MeetingApp.Clocks.Implementations;

public sealed partial class ClockServers
{
    public ClockServers(IOptions<ClockServerOptions> options, TimeProvider timeProvider, ILogger<ClockServer> logger)
    {
        Options = options;
        _timeProvider = timeProvider;
        Logger = logger;
        Servers = new Dictionary<string, IClock>
        {
            { Settings.Name.ToUpperInvariant(), new ClockServer(Options, _timeProvider, Logger)
                {
                    Name = Settings.Name, 
                    AdministratorPassword = Settings.Password, 
                    UserPassword = Settings.Password,
                    Duration = Settings.Duration,
                    Speed = Settings.Speed,
                    StartDayAndTime = Settings.StartTime,                        
                }
            }
        };
    }
    private ClockServerOptions Settings => Options.Value;
    private readonly IOptions<ClockServerOptions> Options;
    private readonly TimeProvider _timeProvider;
    private readonly ILogger<ClockServer> Logger;
    private readonly Dictionary<string, IClock> Servers;
    private DateTimeOffset LastRemovedInactiveClockServers { get; set; }

    public IClock? Instance(string? name)
    {
        lock (Servers)
        {
            RemoveInactiveClocks(TimeSpan.FromDays(2));
            if (string.IsNullOrWhiteSpace(name)) return Servers.Values.First();
            var key = name.ToUpperInvariant();
            return Servers.TryGetValue(key, out IClock? value) ? value : null;
        }
    }

    public bool Create(string userName, Settings settings, IPAddress? remoteIpAddress)
    {
        if (string.IsNullOrWhiteSpace(settings.Name) || string.IsNullOrWhiteSpace(settings.AdministratorPassword)) return false;
        var key = settings.Name.ToUpperInvariant();
        lock (Servers)
        {
            if (Servers.ContainsKey(key)) return false;
            var clockServer = new ClockServer(Options, _timeProvider, Logger) { Name = settings.Name, AdministratorPassword = settings.AdministratorPassword };
            if (!clockServer.UpdateSettings(remoteIpAddress, userName, settings.AdministratorPassword, settings))
            {
                clockServer.Dispose();
                return false;
            }
            Servers.Add(key, clockServer);
            LogCreated(clockServer.Name);
            return true;
        }
    }

    private void RemoveInactiveClocks(TimeSpan age)
    {
        var now = _timeProvider.GetUtcNow();
        if (LastRemovedInactiveClockServers + TimeSpan.FromHours(1) < now)
        {
            foreach (var inactive in Servers.Where(s => s.Value.LastAccessedTime + age < now).ToList())
            {
                Servers.Remove(inactive.Key);
                (inactive.Value as IDisposable)?.Dispose();
            }
            LastRemovedInactiveClockServers = now;
        }
    }

    public IEnumerable<string> Names
    {
        get
        {
            lock (Servers) return [.. Servers.Values.Select(s => s.Name)];
        }
    }
    public bool Exists(string? name)
    {
        if (string.IsNullOrWhiteSpace(name)) return false;
        lock (Servers) return Servers.ContainsKey(name.ToUpperInvariant());
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Clock '{ClockName}' created.")]
    private partial void LogCreated(string clockName);
}

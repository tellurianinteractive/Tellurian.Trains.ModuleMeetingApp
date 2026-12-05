using Makaretu.Dns;
using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.Options;

namespace Tellurian.Trains.MeetingApp.Server.Discovery;

[SuppressMessage("Performance", "CA1812:Avoid uninstantiated internal classes", Justification = "Created by dependency injection.")]
internal sealed partial class MdnsAdvertiser(
    IOptions<ServiceDiscoveryOptions> options,
    IServer server,
    IHostApplicationLifetime lifetime,
    ILogger<MdnsAdvertiser> logger) : IHostedService, IDisposable
{
    public const string ServiceType = "_fastclock._tcp";
    public const string ApiPath = "/api/clocks";
    private const string AzureSiteNameVariable = "WEBSITE_SITE_NAME";
    private const string PathProperty = "path";
    private const string SchemeProperty = "scheme";
    private const string VersionProperty = "version";

    private readonly ServiceDiscoveryOptions _options = options.Value;
    private readonly IFeatureCollection _serverFeatures = server.Features;
    private readonly IHostApplicationLifetime _lifetime = lifetime;
    private readonly ILogger<MdnsAdvertiser> _logger = logger;
    private readonly Lock _lock = new();
    private CancellationTokenRegistration _started;
    private ServiceDiscovery? _discovery;
    private ServiceProfile? _profile;

    private static bool IsAzureAppService => !string.IsNullOrEmpty(Environment.GetEnvironmentVariable(AzureSiteNameVariable));

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (IsAzureAppService) LogDisabledOnAzure(ServiceType);
        else if (!_options.Enabled) LogDisabled(ServiceType);
        else _started = _lifetime.ApplicationStarted.Register(() => _ = Task.Run(Advertise, CancellationToken.None));
        return Task.CompletedTask;
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Advertising is optional; a failure is logged and must not stop the server.")]
    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _started.DisposeAsync();
        lock (_lock)
        {
            if (_discovery is not null && _profile is not null)
            {
                try
                {
                    _discovery.Unadvertise(_profile);
                }
                catch (Exception ex)
                {
                    LogUnadvertiseFailed(ex, ServiceType);
                }
            }
        }
    }

    public void Dispose()
    {
        _started.Dispose();
        lock (_lock)
        {
            _discovery?.Dispose();
            _discovery = null;
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "Advertising is optional; a failure is logged and must not stop the server.")]
    private void Advertise()
    {
        try
        {
            var addresses = _serverFeatures.Get<IServerAddressesFeature>()?.Addresses ?? [];
            // No addresses when the app runs without a server, such as when the OpenAPI document is generated at build.
            if (addresses.Count == 0) return;
            if (SelectEndpoint(addresses) is not { } endpoint)
            {
                LogNoAddress(ServiceType, string.Join(", ", addresses));
                return;
            }
            var instanceName = string.IsNullOrWhiteSpace(_options.InstanceName) ? $"Fastclock on {Environment.MachineName}" : _options.InstanceName;
            var profile = new ServiceProfile(instanceName, ServiceType, (ushort)endpoint.Port);
            profile.AddProperty(PathProperty, ApiPath);
            profile.AddProperty(SchemeProperty, endpoint.Scheme);
            profile.AddProperty(VersionProperty, AppVersion.ServerVersion?.ToString(3) ?? string.Empty);

            var discovery = new ServiceDiscovery();
            if (discovery.Probe(profile))
            {
                LogNameConflict(instanceName);
                discovery.Dispose();
                return;
            }
            discovery.Advertise(profile);
            discovery.Announce(profile);
            lock (_lock)
            {
                _discovery = discovery;
                _profile = profile;
            }
            LogAdvertising(instanceName, ServiceType, endpoint.Scheme, endpoint.Port);
        }
        catch (Exception ex)
        {
            LogAdvertiseFailed(ex, ServiceType);
        }
    }

    // Http first: devices on a local network rarely trust a local server's certificate.
    internal static (string Scheme, int Port)? SelectEndpoint(IEnumerable<string> addresses)
    {
        (string Scheme, int Port)? first = null;
        foreach (var address in addresses)
        {
            if (ParseEndpoint(address) is not { } endpoint) continue;
            if (endpoint.Scheme == Uri.UriSchemeHttp) return endpoint;
            first ??= endpoint;
        }
        return first;
    }

    private static (string Scheme, int Port)? ParseEndpoint(string address)
    {
        var normalized = address.Replace("://*", "://localhost", StringComparison.Ordinal).Replace("://+", "://localhost", StringComparison.Ordinal);
        return Uri.TryCreate(normalized, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? (uri.Scheme, uri.Port)
            : null;
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "mDNS: {ServiceType} is not advertised on Azure App Service.")]
    private partial void LogDisabledOnAzure(string serviceType);

    [LoggerMessage(Level = LogLevel.Information, Message = "mDNS: {ServiceType} is not advertised, ServiceDiscovery:Enabled is false.")]
    private partial void LogDisabled(string serviceType);

    [LoggerMessage(Level = LogLevel.Information, Message = "mDNS: Advertising '{InstanceName}' as {ServiceType} on {Scheme} port {Port}.")]
    private partial void LogAdvertising(string instanceName, string serviceType, string scheme, int port);

    [LoggerMessage(Level = LogLevel.Warning, Message = "mDNS: {ServiceType} is not advertised, no http or https address among '{Addresses}'.")]
    private partial void LogNoAddress(string serviceType, string addresses);

    [LoggerMessage(Level = LogLevel.Warning, Message = "mDNS: Not advertised, the name '{InstanceName}' is already used on the network. Set ServiceDiscovery:InstanceName to a unique name.")]
    private partial void LogNameConflict(string instanceName);

    [LoggerMessage(Level = LogLevel.Error, Message = "mDNS: Advertising {ServiceType} failed. Devices must enter the server address manually.")]
    private partial void LogAdvertiseFailed(Exception exception, string serviceType);

    [LoggerMessage(Level = LogLevel.Warning, Message = "mDNS: Ending the advertisement of {ServiceType} failed.")]
    private partial void LogUnadvertiseFailed(Exception exception, string serviceType);
}

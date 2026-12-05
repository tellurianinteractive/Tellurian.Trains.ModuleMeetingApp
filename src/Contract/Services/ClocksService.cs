using System.Net.Http.Json;
using Microsoft.Extensions.Logging;

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

internal sealed partial class ClocksService(HttpClient http, ILogger<ClocksService> logger) : IClocksService
{
    private readonly HttpClient _http = http;
    private readonly ILogger<ClocksService> _logger = logger;

    public async Task<string> GetServerVersionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _http.GetStringAsync("api/clocks/version", cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            LogServerVersionFailed(ex, _http.BaseAddress);
            return string.Empty;
        }
        catch (TaskCanceledException ex) when (!cancellationToken.IsCancellationRequested)
        {
            LogServerVersionFailed(ex, _http.BaseAddress);
            return string.Empty;
        }
    }

    public async Task<IEnumerable<string>> AvailableClocksAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var clockNames = await _http.GetFromJsonAsync("api/clocks/available", ClocksApiJsonContext.Default.IEnumerableString, cancellationToken).ConfigureAwait(false);
            if (clockNames is null || !clockNames.Any()) return [ClockSettings.DemoClockName];
            return clockNames;
        }
        catch (HttpRequestException)
        {
            return [ClockSettings.DemoClockName];
        }
        catch (JsonException)
        {
            return [ClockSettings.DemoClockName];
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return [ClockSettings.DemoClockName];
        }
    }

    public async Task<IEnumerable<ClockUser>?> GetCurrentUsersAsync(string? clockName, string? administratorPassword, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrEmpty(clockName)) return [];
        try
        {
            return await _http.GetFromJsonAsync($"api/clocks/{clockName}/users?password={administratorPassword}", ClocksApiJsonContext.Default.IEnumerableClockUser, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<ClockStatus?> GetStatusAsync(string clockName, string? userName, string? clientVersion, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _http.GetFromJsonAsync($"api/clocks/{clockName}/Time?user={userName}&clientVersion={clientVersion}", ClocksApiJsonContext.Default.ClockStatus, cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new ClockStatus { Name = clockName, IsUnavailable = true };
        }
    }

    public Task<HttpResponseMessage> StartAsync(string clockName, string? clockPassword, string? userName, CancellationToken cancellationToken = default) =>
        SendAsync(() => _http.PutAsync($"api/clocks/{clockName}/start?user={userName}&password={clockPassword}", null, cancellationToken));

    public Task<HttpResponseMessage> StopAsync(string clockName, string? clockPassword, string? userName, string stopReason, CancellationToken cancellationToken = default) =>
        SendAsync(() => _http.PutAsync($"api/clocks/{clockName}/stop?user={userName}&password={clockPassword}&reason={stopReason}", null, cancellationToken));

    public Task<HttpResponseMessage> UpdateUserAsync(string clockName, string? clockPassword, string? userName, string? clientVersionNumber, CancellationToken cancellationToken = default) =>
        SendAsync(() => _http.PutAsync($"api/clocks/{clockName}/user?user={userName}&password={clockPassword}&client={clientVersionNumber}", null, cancellationToken));

    public Task<HttpResponseMessage> UpdateAsync(string clockName, string? userName, string? administratorPassword, ClockSettings settings, CancellationToken cancellationToken = default) =>
        SendAsync(() => _http.PutAsJsonAsync($"api/clocks/{clockName}/settings?user={userName}&password={administratorPassword}", settings, ClocksApiJsonContext.Default.ClockSettings, cancellationToken));

    public Task<HttpResponseMessage> CreateAsync(string? userName, ClockSettings settings, CancellationToken cancellationToken = default) =>
        SendAsync(() => _http.PostAsJsonAsync($"api/clocks/create?user={userName}", settings, ClocksApiJsonContext.Default.ClockSettings, cancellationToken));

    public async Task<ClockSettings?> GetSettingsAsync(string? clockName, string? administratorPassword, CancellationToken cancellationToken = default)
    {
        try
        {
            using var response = await _http.GetAsync($"api/clocks/{clockName}/settings?password={administratorPassword}", cancellationToken).ConfigureAwait(false);
            return await response.GetSettingsAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }

    private static async Task<HttpResponseMessage> SendAsync(Func<Task<HttpResponseMessage>> send)
    {
        try
        {
            return await send().ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Getting the server version from {ServerAddress} failed.")]
    private partial void LogServerVersionFailed(Exception exception, Uri? serverAddress);
}

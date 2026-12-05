using Microsoft.Extensions.Logging;
using System.Net.Http.Json;

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public class ClocksService(HttpClient http, ILogger<ClocksService> logger) : IClockAdministratorService
{
    private readonly HttpClient Http = http;
    private readonly ILogger<ClocksService> Logger = logger;

    public async Task<string?> GetServerVersionAsync()
    {
        try
        {
            var serverVersion = await Http.GetStringAsync("api/clocks/version").ConfigureAwait(false);
            return serverVersion;
        }
        catch (Exception ex)
        {
            Logger.LogError("Get version failed: {Error}", ex.Message);
            return string.Empty;
        }
    }

    public async Task<IEnumerable<string>> AvailableClocksAsync()
    {
        try
        {
            var clockNames = await Http.GetFromJsonAsync("api/clocks/available", ClocksApiJsonContext.Default.IEnumerableString).ConfigureAwait(false);
            if (clockNames == null || !clockNames.Any()) return [ClockSettings.DemoClockName];
            return clockNames;
        }
        catch (Exception)
        {
            return [ClockSettings.DemoClockName];
        }
    }

    public async Task<IEnumerable<ClockUser>?> GetCurrentUsersAsync(string? clockName, string? administratorPassword)
    {
        if (string.IsNullOrEmpty(clockName)) return [];
        try
        {
            return await Http.GetFromJsonAsync($"api/clocks/{clockName}/users?password={administratorPassword}", ClocksApiJsonContext.Default.IEnumerableClockUser).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return [];
        }
    }

    public async Task<ClockStatus?> GetStatusAsync(string clockName, string? userName, string? clientVersion)
    {
        try
        {
            return await Http.GetFromJsonAsync($"api/clocks/{clockName}/Time?user={userName}&clientVersion={clientVersion}", ClocksApiJsonContext.Default.ClockStatus).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new ClockStatus { Name = clockName, IsUnavailable = true };
        }
    }

    public async Task<HttpResponseMessage> StartAsync(string clockName, string? clockPassword, string? userName)
    {
        try
        {
            return await Http.PutAsync($"api/clocks/{clockName}/start?user={userName}&password={clockPassword}", null).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    public async Task<HttpResponseMessage> StopAsync(string clockName, string? clockPassword, string? userName, string stopReason)
    {
        try
        {
            return await Http.PutAsync($"api/clocks/{clockName}/stop?user={userName}&password={clockPassword}&reason={stopReason}", null).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    public async Task<HttpResponseMessage> UpdateUserAsync(string clockName, string? clockPassword, string? userName, string? clientVersionNumber)
    {
        try
        {
            return await Http.PutAsync($"api/clocks/{clockName}/user?user={userName}&password={clockPassword}&client={clientVersionNumber}", null).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    public async Task<HttpResponseMessage> UpdateAsync(string clockName, string? userName, string? administratorPassword, ClockSettings settings)
    {
        try
        {
            return await Http.PutAsJsonAsync($"api/clocks/{clockName}/settings?user={userName}&password={administratorPassword}", settings, ClocksApiJsonContext.Default.ClockSettings).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    public async Task<HttpResponseMessage> CreateAsync(string? userName, ClockSettings settings)
    {
        try
        {
            return await Http.PostAsJsonAsync($"api/clocks/create?user={userName}", settings, ClocksApiJsonContext.Default.ClockSettings).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable);
        }
    }

    public async Task<ClockSettings?> GetSettingsAsync(string? clockName, string? administratorPassword)
    {
        try
        {
            var response = await Http.GetAsync($"api/clocks/{clockName}/settings?password={administratorPassword}").ConfigureAwait(false);
            return await response.GetSettingsAsync();
        }
        catch (HttpRequestException)
        {
            return null;
        }
    }
}
public static class ClockServiceExtensions
{
    public static async Task<ClockSettings?> GetSettingsAsync(this HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadFromJsonAsync(ClocksApiJsonContext.Default.ClockSettings).ConfigureAwait(false);
        }
        return null;
    }

    public static async Task<string> GetErrorMessagesAsync(this HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadFromJsonAsync(ClocksApiJsonContext.Default.ErrorMessage).ConfigureAwait(false);
            if (error is not null)
            {
                return string.Join(", ", error.Messages);
            }
        }
        return string.Empty;
    }
}

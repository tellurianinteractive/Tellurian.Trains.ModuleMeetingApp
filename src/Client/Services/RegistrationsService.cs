using System.Text.Json;

namespace Tellurian.Trains.MeetingApp.Client.Services;

internal sealed class RegistrationsService(IJSRuntime js) : IRegistrationsService
{
    private readonly IJSRuntime _js = js;

    public async Task<bool> SetAsync(Registration registration, CancellationToken cancellationToken = default)
    {
        registration.IsInstructionVisible = false;
        try
        {
            await _js.InvokeVoidAsync(BrowserStorage.SetItem, cancellationToken, Registration.Key, JsonSerializer.Serialize(registration, ClientJsonContext.Default.Registration));
            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }

    public async Task<Registration> GetAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var json = await _js.InvokeAsync<string?>(BrowserStorage.GetItem, cancellationToken, Registration.Key);
            return string.IsNullOrEmpty(json) ? Registration.Default : JsonSerializer.Deserialize(json, ClientJsonContext.Default.Registration) ?? Registration.Default;
        }
        catch (JSException)
        {
            return Registration.Default;
        }
        catch (JsonException)
        {
            return Registration.Default;
        }
    }

    public async Task<Registration> UseAvailableClockOnlyAsync(IEnumerable<string>? availableClocks, CancellationToken cancellationToken = default)
    {
        var registration = await GetAsync(cancellationToken);
        if (availableClocks is null || !availableClocks.Contains(registration.ClockName, StringComparer.OrdinalIgnoreCase))
        {
            registration.ClockName = ClockSettings.DemoClockName;
            registration.ClockPassword = ClockSettings.DemoClockPassword;
            await SetAsync(registration, cancellationToken);
        }
        return registration;
    }
}

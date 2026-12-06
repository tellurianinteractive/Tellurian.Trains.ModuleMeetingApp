using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class WebAssemblyHostExtensions
{
    extension(WebAssemblyHost host)
    {
        public async Task SetDefaultLanguageAsync()
        {
            var jsInterop = host.Services.GetRequiredService<IJSRuntime>();
            string? result;
            try
            {
                result = await jsInterop.InvokeAsync<string?>(Services.BrowserStorage.GetItem, Services.BrowserStorage.LanguageKey);
            }
            catch (JSException)
            {
                return; // Use browser default language when the stored preference cannot be read.
            }
            if (string.IsNullOrWhiteSpace(result)) return;
            CultureInfo culture;
            try
            {
                culture = new CultureInfo(result);
            }
            catch (CultureNotFoundException)
            {
                return;
            }
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;
        }
    }
}

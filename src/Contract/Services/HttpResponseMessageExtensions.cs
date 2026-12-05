using System.Net.Http.Json;

namespace Tellurian.Trains.MeetingApp.Contracts.Services;

public static class HttpResponseMessageExtensions
{
    extension(HttpResponseMessage response)
    {
        /// <returns>The clock settings in a successful response, otherwise null.</returns>
        public async Task<ClockSettings?> GetSettingsAsync(CancellationToken cancellationToken = default) =>
            response.IsSuccessStatusCode ?
            await response.Content.ReadFromJsonAsync(ClocksApiJsonContext.Default.ClockSettings, cancellationToken).ConfigureAwait(false) :
            null;

        /// <returns>The error messages of an unsuccessful response, otherwise empty.</returns>
        public async Task<string> GetErrorMessagesAsync(CancellationToken cancellationToken = default)
        {
            if (response.IsSuccessStatusCode) return string.Empty;
            var error = await response.Content.ReadFromJsonAsync(ClocksApiJsonContext.Default.ErrorMessage, cancellationToken).ConfigureAwait(false);
            return error is null ? string.Empty : string.Join(", ", error.Messages);
        }
    }
}

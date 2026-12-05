namespace Tellurian.Trains.MeetingApp.Contracts.Services;

internal sealed class ContentService(HttpClient http) : IContentService
{
    private readonly HttpClient _http = http;

    public async Task<string> GetHtmlContentAsync(CultureInfo culture, string id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _http.GetStringAsync($"api/content/{culture.TwoLetterISOLanguageName}/{id}", cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException)
        {
            return string.Empty;
        }
    }
}

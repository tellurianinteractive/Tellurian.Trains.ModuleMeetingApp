namespace Tellurian.Trains.MeetingApp.Contracts.Services;

/// <summary>
/// Gets the app's documentation pages. Register it with <c>services.AddContentService()</c>.
/// </summary>
public interface IContentService
{
    /// <returns>The page as HTML, or empty when it cannot be read.</returns>
    Task<string> GetHtmlContentAsync(CultureInfo culture, string id, CancellationToken cancellationToken = default);
}

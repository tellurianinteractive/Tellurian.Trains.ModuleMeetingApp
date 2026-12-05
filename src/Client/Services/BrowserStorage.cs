namespace Tellurian.Trains.MeetingApp.Client.Services;

// The browser's localStorage, called directly through JS interop.
internal static class BrowserStorage
{
    public const string GetItem = "localStorage.getItem";
    public const string SetItem = "localStorage.setItem";
    public const string LanguageKey = "Language";
}

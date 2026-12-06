using System.Globalization;
using Microsoft.Extensions.Localization;
using Texts = Tellurian.Trains.MeetingApp.Client.Resources.App;

namespace Tellurian.Trains.MeetingApp.Client.Tests.Helpers;

// Gives the English texts from the resources, so tests see what an English user sees.
internal sealed class EnglishLocalizer : IStringLocalizer<App>
{
    public LocalizedString this[string name] => new(name, Texts.ResourceManager.GetString(name, CultureInfo.InvariantCulture) ?? name);

    public LocalizedString this[string name, params object[] arguments] => new(name, string.Format(CultureInfo.InvariantCulture, this[name].Value, arguments));

    public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => [];
}

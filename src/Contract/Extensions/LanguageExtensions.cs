namespace Tellurian.Trains.MeetingApp.Contracts.Extensions;

public static class LanguageExtensions
{
    extension(string languague)
    {
        public bool IsLanguage() => CultureInfo.CurrentCulture.TwoLetterISOLanguageName.Equals(languague, StringComparison.OrdinalIgnoreCase);
    }

    extension(Language language)
    {
        public bool IsLanguage() => LanguageToTwoLetterISOLanguageNameMap[language].IsLanguage();
    }

    extension(LocalizedString me)
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Globalization", "CA1308:Normalize strings to uppercase", Justification = "Lower case is wanted for display, not for comparison.")]
        public string ToLower() => me?.Value?.ToLowerInvariant() ?? string.Empty;
    }

    extension(CultureInfo culture)
    {
        public async Task<string> GetMarkdownAsync(string path, string pageName)
        {
            var specificCutureFileName = $"{path}/{pageName}.{culture.TwoLetterISOLanguageName}.md";
            if (File.Exists(specificCutureFileName)) return await File.ReadAllTextAsync(specificCutureFileName).ConfigureAwait(false);
            var defaultCultureFileName = $"{path}/{pageName}.md";
            if (File.Exists(defaultCultureFileName)) return await File.ReadAllTextAsync(defaultCultureFileName).ConfigureAwait(false);
            return string.Empty;
        }
    }

    public static bool IsDefaultLanguage => DefaultLanguage.IsLanguage();
    public static string DefaultLanguage => "en";

    private static Dictionary<Language, string> LanguageToTwoLetterISOLanguageNameMap =>
         new Dictionary<Language, string>() {
                 { Language.Default, DefaultLanguage},
                 { Language.English, "en" },
                 { Language.Swedish, "sv" },
                 { Language.Danish, "da" },
                 { Language.Norwegian, "no" },
                 { Language.German, "de" },
                 { Language.Polish, "pl" },
                 { Language.Dutch, "nl" },
                 { Language.Czech, "cs" },
                 { Language.Slovenian, "sl" }
         };

}

using Microsoft.AspNetCore.Components;

namespace Tellurian.Trains.MeetingApp.Client.Extensions;

public static class StringExtensions
{
    extension(string? me)
    {
        public MarkupString ToMarkup() =>
           me is null ? new MarkupString(string.Empty) : new MarkupString(me);
    }

    extension(string? value)
    {
        public bool HasText(int minLenght = 1) =>
            ! string.IsNullOrWhiteSpace(value) && value.Length >= minLenght;

        public string UncapitalizeFirstLetter()
        {
            if (value is null || value.Length == 0) return string.Empty;
                var v = value.AsSpan();
            return string.Concat( char.ToLowerInvariant(v[0]).ToString(), v[1..^0]);
        }

        public bool EqualsCaseInsensitive(string? other) =>
            value is not null && other is not null && value.Equals(other, StringComparison.OrdinalIgnoreCase);
    }
}

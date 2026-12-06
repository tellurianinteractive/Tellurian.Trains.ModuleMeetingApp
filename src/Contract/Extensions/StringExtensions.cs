using System.Diagnostics.CodeAnalysis;

namespace Tellurian.Trains.MeetingApp.Contracts.Extensions;

public static class StringExtensions
{
    extension([NotNullWhen(true)] string? me)
    {
        public bool HasValue() =>
            !string.IsNullOrWhiteSpace(me);
    }

    extension(string time)
    {
        public TimeSpan? AsTimeSpanOrNull() =>
            TimeSpan.TryParse(time, out var value) ? value : (TimeSpan?)null;
    }

    extension(string? me)
    {
        public bool IsSameAs(string? other) =>
            me is not null && me.Equals(other, StringComparison.OrdinalIgnoreCase);
    }

    extension(string characters)
    {
        /// <summary>
        /// A random text of the given characters, from a cryptographically secure source because it is used for passwords.
        /// </summary>
        public string Random(int length) =>
            characters.Length == 0 ? string.Empty : System.Security.Cryptography.RandomNumberGenerator.GetString(characters, length);
    }
}

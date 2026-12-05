using System.Diagnostics.CodeAnalysis;

namespace Tellurian.Trains.MeetingApp.Contracts.Extensions;

public static class StringExtensions
{
    public static bool HasValue([NotNullWhen(true)]this string? me) =>
        !string.IsNullOrWhiteSpace(me);

    public static TimeSpan? AsTimeSpanOrNull(this string time) =>
        TimeSpan.TryParse(time, out var value) ? value : (TimeSpan?)null;
    public static bool IsSameAs(this string? me, string? other) =>
        me is not null && me.Equals(other, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// A random text of the given characters, from a cryptographically secure source because it is used for passwords.
    /// </summary>
    public static string Random(this string characters, int length) =>
        characters.Length == 0 ? string.Empty : System.Security.Cryptography.RandomNumberGenerator.GetString(characters, length);
}

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// A point in game time.
/// </summary>
/// <param name="Session">
/// Number of the game's session or day, counted from the clock's start weekday: 1 on the start weekday and one more
/// after each midnight, with no upper limit. 0 when the clock has no weekdays, and for real time.
/// </param>
/// <param name="Weekday">The weekday, or <see cref="Weekday.NoDay"/> when the clock has no weekdays.</param>
/// <param name="Time">Time of day as "HH:mm".</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record GameTime(int Session, [property: JsonConverter(typeof(JsonStringEnumConverter<Weekday>))] Weekday Weekday, string Time);

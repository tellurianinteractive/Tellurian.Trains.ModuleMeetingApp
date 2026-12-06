namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// A point in game time.
/// </summary>
/// <param name="Session">
/// Session number when the clock counts sessions instead of weekdays: the clock's start session, one more after each
/// midnight, with no upper limit. 0 when the clock uses weekdays or no days, and for real time.
/// </param>
/// <param name="Weekday">
/// The weekday, or <see cref="Weekday.NoDay"/> when the clock counts sessions or uses no days. A game time has either
/// a session number or a weekday, never both.
/// </param>
/// <param name="Time">Time of day as "HH:mm".</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record GameTime(int Session, [property: JsonConverter(typeof(JsonStringEnumConverter<Weekday>))] Weekday Weekday, string Time);

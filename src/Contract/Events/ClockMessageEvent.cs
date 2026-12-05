namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// Message entered by the administrator. Sent in the snapshot and whenever it changes.
/// </summary>
/// <param name="Text">The message. An empty text clears the message.</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockMessageEvent(string Text) : ClockEvent;

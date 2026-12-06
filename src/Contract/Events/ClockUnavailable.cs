namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// The clock could not be reached, or the connection to it was lost. Given by <see cref="ClockEventsFollower"/>,
/// never sent by the server.
/// </summary>
/// <param name="Reason">
/// What went wrong: an <see cref="HttpRequestException"/>, <see cref="TimeoutException"/>, <see cref="JsonException"/>
/// or <see cref="IOException"/>; null when the server ended the stream.
/// </param>
/// <param name="RetryIn">How long until the next attempt to connect.</param>
public sealed record ClockUnavailable(Exception? Reason, TimeSpan RetryIn);

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// A pause set to start at a real time.
/// </summary>
/// <param name="At">Real time when the pause starts.</param>
/// <param name="Reason">Reason for the pause. Translate it with the enum name as resource key.</param>
/// <param name="ExpectedResume">Expected real time when the game resumes, or null if not set.</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ScheduledPause(DateTimeOffset At, [property: JsonConverter(typeof(JsonStringEnumConverter<PauseReason>))] PauseReason Reason, DateTimeOffset? ExpectedResume);

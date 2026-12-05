namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// What the clock is doing now. Sent in the snapshot and whenever the state changes.
/// </summary>
/// <remarks>
/// Reasons use the existing enum names, which are also the resource keys for their translations.
/// </remarks>
/// <param name="State">The current state.</param>
/// <param name="StoppedBy">
/// Name of the user or station that stopped the clock, when <paramref name="State"/> is
/// <see cref="ClockState.Stopped"/>. Null when an administrator stopped it through settings.
/// </param>
/// <param name="StopReason">
/// Reason for stopping, when <paramref name="State"/> is <see cref="ClockState.Stopped"/>.
/// <see cref="StopReason.SelectStopReason"/> when an administrator stopped it through settings.
/// </param>
/// <param name="PauseReason">Reason for the pause, when <paramref name="State"/> is <see cref="ClockState.Paused"/>.</param>
/// <param name="ExpectedResume">
/// Expected real time when the game resumes, when <paramref name="State"/> is <see cref="ClockState.Paused"/> and it
/// is set.
/// </param>
/// <param name="BreakAt">Game time of the break, when <paramref name="State"/> is <see cref="ClockState.Break"/>.</param>
[JsonNumberHandling(JsonNumberHandling.Strict)]
public sealed record ClockStateEvent(
    ClockState State,
    string? StoppedBy = null,
    [property: JsonConverter(typeof(JsonStringEnumConverter<StopReason>))] StopReason? StopReason = null,
    [property: JsonConverter(typeof(JsonStringEnumConverter<PauseReason>))] PauseReason? PauseReason = null,
    DateTimeOffset? ExpectedResume = null,
    GameTime? BreakAt = null) : ClockEvent;

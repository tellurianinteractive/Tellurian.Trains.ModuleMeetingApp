namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// What the clock is doing.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ClockState>))]
public enum ClockState
{
    /// <summary>Configured but never started.</summary>
    NotStarted,
    /// <summary>Game time is running. A realtime clock is always running.</summary>
    Running,
    /// <summary>Stopped by a user, or by an administrator through settings.</summary>
    Stopped,
    /// <summary>The scheduled real time pause has been reached.</summary>
    Paused,
    /// <summary>The preset game break time has been reached.</summary>
    Break,
    /// <summary>Game time has reached the session end.</summary>
    Completed,
}

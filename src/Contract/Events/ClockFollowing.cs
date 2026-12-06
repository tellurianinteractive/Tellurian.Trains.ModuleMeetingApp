using System.Diagnostics.CodeAnalysis;

namespace Tellurian.Trains.MeetingApp.Contracts.Events;

/// <summary>
/// What <see cref="ClockEventsFollower"/> gives: an event from the clock, or that the clock is unavailable.
/// </summary>
[SuppressMessage("Performance", "CA1815:Override equals and operator equals on value types", Justification = "A union is matched by its case, which is a record with value equality; it is never compared itself.")]
public union ClockFollowing(ClockEvent, ClockUnavailable);

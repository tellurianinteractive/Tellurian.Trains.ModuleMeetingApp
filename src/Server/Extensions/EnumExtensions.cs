using Tellurian.Trains.MeetingApp.Contracts.Models;

namespace Tellurian.Trains.MeetingApp.Server.Extensions;
internal static class EnumExtensions
{
    extension(string? value)
    {
        public StopReason AsStopReason() =>
            Enum.TryParse<StopReason>(value, out var stopReason) ? stopReason : StopReason.SelectStopReason;
    }

    extension(StopReason reason)
    {
        public bool IsInvalid() => reason == StopReason.SelectStopReason;
    }
}

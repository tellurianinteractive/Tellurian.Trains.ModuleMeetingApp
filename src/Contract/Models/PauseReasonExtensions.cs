namespace Tellurian.Trains.MeetingApp.Contracts.Models;

public static class PauseReasonExtensions
{
    extension(string value)
    {
        public bool Is(PauseReason reason) =>
            reason.ToString().Equals(value, StringComparison.OrdinalIgnoreCase);
    }
}

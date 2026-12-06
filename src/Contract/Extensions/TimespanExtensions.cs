namespace Tellurian.Trains.MeetingApp.Contracts.Extensions;

public static class TimespanExtensions
{
    extension(TimeSpan me)
    {
        public string AsTime()
        {
            return me.ToString(@"hh\:mm", CultureInfo.InvariantCulture);
        }
    }

    extension(TimeSpan? me)
    {
        public string AsTimeOrEmpty()
        {
            if (me.HasValue && me.Value > TimeSpan.Zero) return me.Value.AsTime();
            return string.Empty;
        }
    }

    extension(double? hours)
    {
        public TimeSpan? AsTotalHours() =>
            hours.HasValue ? TimeSpan.FromHours(hours.Value) : null;
    }
}

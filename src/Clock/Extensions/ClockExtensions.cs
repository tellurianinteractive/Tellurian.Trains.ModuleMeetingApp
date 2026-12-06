namespace Tellurian.Trains.MeetingApp.Clocks;

public static class ClockExtensions
{
    extension(IClock me)
    {
        public ClockStatus AsApiContract(IPAddress? remoteIpAddress, string? userName, string? clientVersion)
        {
            ArgumentNullException.ThrowIfNull(me);
            if (remoteIpAddress is not null && userName is not null) me.UpdateUser(remoteIpAddress, userName, clientVersion);
            return me.Status.AsApiContract();
        }

        public IEnumerable<ClockUser> ClockUsers() => me is null ? [] : me.ClockUsers.OrderByDescending(u => u.LastUsedTime).Select(u => u.AsApiContract(me.UtcOffset));

        public bool IsUser(string? password) =>
            me != null && me.IsUser(password);

        public bool IsAdministrator(string? password) =>
            me != null && me.IsAdministrator(password);
    }

    extension(Status me)
    {
        public ClockStatus AsApiContract() =>
            me == null ? throw new ArgumentNullException(nameof(me)) :
            new ()
            {
                Duration = me.Duration.TotalHours,
                ExpectedResumeTimeAfterPause = me.ExpectedResumeTimeAfterPause.AsTimeOrEmpty(),
                FastEndTime = me.FastEndTime.AsTime(),
                HostAddress = me.HostAddress,
                IsCompleted = me.IsCompleted,
                IsBreak = me.IsBreak,
                IsPaused = me.IsPaused,
                IsRealtime = me.IsRealtime,
                IsRunning = me.IsRunning,
                IsElapsed = me.IsElapsed,
                Message = me.Message,
                Name = me.Name,
                PauseReason = me.PauseReason.ToString(),
                PauseTime = me.PauseTime.AsTimeOrEmpty(),
                RealEndTime = me.RealEndTime.AsTime(),
                Speed = me.Speed,
                StoppedByUser = me.StoppedByUser ?? "",
                StoppingReason = me.IsRunning ? string.Empty : me.StoppingReason.ToString(),
                Time = me.Time.AsTime(),
                Weekday = me.Weekday == Weekday.NoDay ? "" : me.Weekday.ToString(),
                Session = me.Session
            };
    }

    extension(Clocks.User me)
    {
        private ClockUser AsApiContract(TimeSpan timeZoneOffset) =>
            new ()
            {
                IPAddress = me.IPAddress.ToString(),
                UserName = me.UserName,
                ClientVersion = me.ClientVersion,
                LastUsedTime = me.LastUsedTime.ToOffset(timeZoneOffset).ToString("u", CultureInfo.InvariantCulture)
            };
    }
}

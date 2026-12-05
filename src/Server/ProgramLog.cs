namespace Tellurian.Trains.MeetingApp.Server;

internal static partial class ProgramLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Fastclock server version {Version} is starting.")]
    public static partial void LogStarting(ILogger logger, Version? version);
}

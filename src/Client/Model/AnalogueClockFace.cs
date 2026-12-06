namespace Tellurian.Trains.MeetingApp.Client.Model;

// The geometry and size of the analogue clock. The clock is as large as the space allows: the window width, or the
// window height minus the other content. It is scaled down when a message, a weekday or the QR code also needs space.
public static class AnalogueClockFace
{
    private const string NormalSize = "min(100vw, (100vh - 300px) * 0.8)";
    private const string NormalDynamicSize = "min(100vw, (100dvh - 300px) * 0.8)";
    private const string MaximizedSize = "min(100vw, (100vh - 100px) * 0.97)";
    private const string MaximizedDynamicSize = "min(100vw, (100dvh - 100px) * 0.97)";
    private const int LongMessageLength = 50;
    private const double DegreesPerHour = 30;
    private const double DegreesPerMinute = 6;
    private const double DegreesPerSecond = 6;

    /// <summary>
    /// The CSS height of the clock. dvh follows the visible height on phones; vh is the fallback for browsers without dvh.
    /// </summary>
    public static string HeightStyle(ClockStatus? status, bool isMaximized)
    {
        var scaling = Scaling(status, isMaximized);
        return isMaximized ?
            $"height: {Height(scaling, MaximizedSize)}; height: {Height(scaling, MaximizedDynamicSize)}" :
            $"height: {Height(scaling, NormalSize)}; height: {Height(scaling, NormalDynamicSize)}";
    }

    public static double Scaling(ClockStatus? status, bool isMaximized)
    {
        var forContent =
            status is null ? 1.0 :
            status.ShowClockQrCode() ? 0.5 :
            status.Message.Length > LongMessageLength ? (isMaximized ? 0.8 : 0.6) :
            status.Message.Length > 0 ? (isMaximized ? 0.85 : 0.8) :
            1.0;
        var forWeekday = status is not null && status.Weekday.Length > 0 ? (isMaximized ? 0.9 : 0.95) : 1.0;
        return forContent * forWeekday;
    }

    public static string HourRotation(ClockStatus? status) => Degrees(status.Hours() * DegreesPerHour % 360);
    public static string MinuteRotation(ClockStatus? status) => Degrees(status.Minutes() * DegreesPerMinute);
    public static string SecondRotation(int second) => Degrees(second * DegreesPerSecond);

    private static string Height(double scaling, string size) => $"calc({scaling.ToString("0.###", CultureInfo.InvariantCulture)} * {size})";
    private static string Degrees(double degrees) => degrees.ToString("F1", CultureInfo.InvariantCulture);
}

namespace Tellurian.Trains.MeetingApp.Client.Model;

// A class, not a record: two toasts with the same text are still different toasts.
public sealed class Toast(ToastLevel level, string message)
{
    public ToastLevel Level { get; } = level;
    public string Message { get; } = message;
}

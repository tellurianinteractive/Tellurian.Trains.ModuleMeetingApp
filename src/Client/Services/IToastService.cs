namespace Tellurian.Trains.MeetingApp.Client.Services;

public interface IToastService
{
    IReadOnlyList<Toast> Toasts { get; }
    event EventHandler? Changed;
    void ShowInfo(string message);
    void ShowSuccess(string message);
    void ShowWarning(string message);
    void ShowError(string message);
    void Clear();
}

namespace Tellurian.Trains.MeetingApp.Client.Services;

internal sealed class ToastService(TimeProvider timeProvider) : IToastService
{
    private static readonly TimeSpan DisplayTime = TimeSpan.FromSeconds(2);

    private readonly TimeProvider _timeProvider = timeProvider;
    private readonly List<Toast> _toasts = [];

    public IReadOnlyList<Toast> Toasts => [.. _toasts];
    public event EventHandler? Changed;

    public void ShowInfo(string message) => Show(ToastLevel.Info, message);
    public void ShowSuccess(string message) => Show(ToastLevel.Success, message);
    public void ShowWarning(string message) => Show(ToastLevel.Warning, message);
    public void ShowError(string message) => Show(ToastLevel.Error, message);

    public void Clear()
    {
        if (_toasts.Count == 0) return;
        _toasts.Clear();
        Changed?.Invoke(this, EventArgs.Empty);
    }

    private void Show(ToastLevel level, string message)
    {
        var toast = new Toast(level, message);
        _toasts.Add(toast);
        Changed?.Invoke(this, EventArgs.Empty);
        _ = RemoveLaterAsync(toast);
    }

    private async Task RemoveLaterAsync(Toast toast)
    {
        await Task.Delay(DisplayTime, _timeProvider);
        if (_toasts.Remove(toast)) Changed?.Invoke(this, EventArgs.Empty);
    }
}

namespace Tellurian.Trains.MeetingApp.Client.Services;

internal sealed class AppUpdateService(IJSRuntime js) : IAppUpdateService, IAsyncDisposable
{
    private const string ModulePath = "./Shared/MainLayout.razor.js";

    private readonly IJSRuntime _js = js;
    private readonly NewVersionCheck _check = new(ClientVersion.Value);
    private IJSObjectReference? _module;

    public async Task ReloadOnNewVersionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
            await _module.InvokeVoidAsync("reloadOnNewVersion", cancellationToken);
        }
        catch (JSException)
        {
            // Without the listener, a new version is used at the next visit.
        }
    }

    public async Task UpdateIfOlderThanAsync(string? serverVersion, CancellationToken cancellationToken = default)
    {
        if (!_check.ShouldLookFor(serverVersion)) return;
        try
        {
            _module ??= await _js.InvokeAsync<IJSObjectReference>("import", cancellationToken, ModulePath);
            await _module.InvokeAsync<bool>("lookForNewVersion", cancellationToken);
        }
        catch (JSException)
        {
            // The browser looks for a new version again at the next visit.
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_module is null) return;
        try
        {
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // The browser page is already gone.
        }
    }
}

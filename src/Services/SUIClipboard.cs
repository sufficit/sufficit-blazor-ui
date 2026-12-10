using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Services;

/// <summary>Default <see cref="ISUIClipboard"/>: reuses the clipboard module of <c>SUICopyToClipboard</c>.</summary>
public sealed class SUIClipboard : ISUIClipboard, IAsyncDisposable, IDisposable
{
    private readonly IJSRuntime _js;
    private Task<IJSObjectReference>? _module;

    /// <summary>Creates the service over the circuit's (or page's) JS runtime.</summary>
    public SUIClipboard(IJSRuntime js) => _js = js;

    /// <inheritdoc />
    public async Task CopyAsync(string text, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        _module ??= _js.InvokeAsync<IJSObjectReference>(
            "import", SUIInterop.Module("Components/Actions/SUICopyToClipboard.razor.js")).AsTask();
        // The cached import is shared by every later call, so it never takes one
        // caller's token: a cancelled first call would cancel all the next ones.
        var module = await _module.WaitAsync(cancellationToken);
        await module.InvokeVoidAsync("copyText", cancellationToken, text);
    }

    /// <inheritdoc />
    public async Task<bool> TryCopyAsync(string text, CancellationToken cancellationToken = default)
    {
        try
        {
            await CopyAsync(text, cancellationToken);
            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }

    /// <summary>
    /// Synchronous disposal (a container disposed without <c>await</c>, as some test hosts do):
    /// the module reference is left to the circuit, which releases it when it ends.
    /// </summary>
    public void Dispose() => _module = null;

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        var module = _module;
        _module = null;
        if (module is null) return;
        try { await (await module).DisposeAsync(); }
        catch (Exception ex) when (SUIInterop.IsDisposalNoise(ex)) { }
    }
}

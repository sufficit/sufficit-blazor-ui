using System.Text;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Services;

/// <summary>Default <see cref="ISUIFileDownload"/>, backed by <c>sui-download.js</c>.</summary>
public sealed class SUIFileDownload : ISUIFileDownload, IAsyncDisposable, IDisposable
{
    private readonly IJSRuntime _js;
    private Task<IJSObjectReference>? _module;

    /// <summary>Creates the service over the circuit's (or page's) JS runtime.</summary>
    public SUIFileDownload(IJSRuntime js) => _js = js;

    /// <inheritdoc />
    public async Task DownloadAsync(string fileName, Stream content, string contentType = "application/octet-stream", CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fileName);
        ArgumentNullException.ThrowIfNull(content);
        _module ??= _js.InvokeAsync<IJSObjectReference>(
            "import", SUIInterop.Module("sui-download.js")).AsTask();
        // The cached import is shared by every later call, so it never takes one
        // caller's token: a cancelled first call would cancel all the next ones.
        var module = await _module.WaitAsync(cancellationToken);
        using var reference = new DotNetStreamReference(content, leaveOpen: true);
        await module.InvokeVoidAsync("download", cancellationToken, fileName, contentType, reference);
    }

    /// <inheritdoc />
    public Task DownloadAsync(string fileName, byte[] content, string contentType = "application/octet-stream", CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(content);
        return DownloadAsync(fileName, new MemoryStream(content, writable: false), contentType, cancellationToken);
    }

    /// <inheritdoc />
    public Task DownloadTextAsync(string fileName, string text, string contentType = "text/plain;charset=utf-8", CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(text);
        return DownloadAsync(fileName, Encoding.UTF8.GetBytes(text), contentType, cancellationToken);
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

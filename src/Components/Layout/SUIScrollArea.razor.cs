using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// A scrollable region with an optional follow-to-bottom behaviour for chats and live logs:
/// with <see cref="FollowBottom"/> it stays on the newest content as it arrives unless the
/// reader scrolled up to read; then a "new content" button appears and following resumes
/// when they return to the end or press it. Keyboard users reach the region with Tab.
/// </summary>
public partial class SUIScrollArea
{
    private ElementReference _viewport;
    private IJSObjectReference? _module;
    private IJSObjectReference? _interop;
    private DotNetObjectReference<SUIScrollArea>? _reference;
    private bool _unseen;
    private bool _disposed;

    /// <summary>Region content.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }

    /// <summary>Maximum height of the region as a CSS length. Default "60vh"; null or empty leaves it uncapped (e.g. inside a flex column).</summary>
    [Parameter] public string? MaxHeight { get; set; } = "60vh";

    /// <summary>Accessible name of the region (<c>role="region"</c>, or the log name with <see cref="Live"/>).</summary>
    [Parameter] public string? Label { get; set; }

    /// <summary>Keeps the newest content (the bottom) in view as it arrives, unless the reader scrolled up. Off by default.</summary>
    [Parameter] public bool FollowBottom { get; set; }

    /// <summary>Announces new content politely (<c>role="log"</c>, <c>aria-live="polite"</c>), for chats and activity logs. Off by default.</summary>
    [Parameter] public bool Live { get; set; }

    /// <summary>With <see cref="FollowBottom"/>, shows <see cref="JumpText"/> when content arrived while the reader was scrolled up. Default <c>true</c>.</summary>
    [Parameter] public bool ShowJumpButton { get; set; } = true;

    /// <summary>Text of the button that returns to the newest content. Default "Novas mensagens".</summary>
    [Parameter] public string JumpText { get; set; } = "Novas mensagens";

    /// <summary>Scrolls to the bottom and resumes following.</summary>
    public async Task ScrollToBottomAsync()
    {
        _unseen = false;
        if (_interop is null) return;
        try { await _interop.InvokeVoidAsync("latest"); }
        catch (Exception ex) when (SUIInterop.IsBrowserGone(ex)) { }
    }

    /// <summary>Called from JS when content arrived while scrolled up (<c>true</c>) or the reader reached the end again (<c>false</c>).</summary>
    [JSInvokable]
    public Task SetUnseenAsync(bool unseen)
    {
        if (_disposed || _unseen == unseen) return Task.CompletedTask;
        _unseen = unseen;
        return InvokeAsync(StateHasChanged);
    }

    /// <summary>Loads the follow module on first use and keeps the bottom in view after every render; a region removed while the module loads releases it.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!FollowBottom || _disposed) return;
        try
        {
            if (_interop is null)
            {
                _module ??= await JS.InvokeAsync<IJSObjectReference>("import", SUIInterop.Module("Components/Layout/SUIScrollArea.razor.js"));
                if (_disposed) { await ReleaseInteropAsync(); return; }
                _reference ??= DotNetObjectReference.Create(this);
                _interop ??= await _module.InvokeAsync<IJSObjectReference>("follow", _viewport, _reference);
                if (_disposed) { await ReleaseInteropAsync(); return; }
            }
            await _interop.InvokeVoidAsync("update");
        }
        catch (Exception ex) when (SUIInterop.IsTeardown(ex, _disposed)) { }
    }

    /// <summary>Releases the JS module; safe when the circuit is already gone or the module is still loading.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed) return;
        _disposed = true;
        await ReleaseInteropAsync();
    }

    // From DisposeAsync, or from a first render that finished loading after disposal.
    private async Task ReleaseInteropAsync()
    {
        var interop = _interop;
        var module = _module;
        _interop = null;
        _module = null;
        await SUIInterop.ReleaseHandleAsync(interop);
        await SUIInterop.DisposeQuietlyAsync(module);
        _reference?.Dispose();
    }

    private string? ViewportStyle
        => SUIStyleBuilder.Default()
            .Add("--sui-scroll-area-max-height", string.IsNullOrWhiteSpace(MaxHeight) ? "none" : MaxHeight, MaxHeight != "60vh")
            .Build();

    private string Classname
        => SUIClassBuilder.Default("sui-scroll-area")
            .AddClass(Class)
            .Build();
}

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Services;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Renders the dialog requested through <c>ISUIDialogService</c> as a modal
/// (<c>role="dialog"</c>, <c>aria-modal</c>, <c>aria-labelledby</c>) with a backdrop,
/// focus trap, Escape dismissal and focus restore handled by <c>SUIDialogHost.razor.js</c>.
/// Open dialogs form a stack. Disposing the host dismisses its outstanding requests.
/// </summary>
public partial class SUIDialogHost
{
    private readonly List<SUIDialogLayer> _layers = [];
    private IJSObjectReference? _module;
    private DotNetObjectReference<SUIDialogHost>? _dotNetReference;
    private bool _hostInteropConnected;
    private bool _disposed;

    /// <summary>
    /// Accessible name of the header close button. Defaults to Portuguese,
    /// like the rest of the library's built-in copy; hosts rendering another
    /// language pass their own.
    /// </summary>
    [Parameter]
    public string CloseLabel { get; set; } = "Fechar";

    private static string? DialogCssomStyle(SUIDialogLayer layer) => SUIStyleBuilder.Default()
        .Add("--sui-dialog-max-width", $"{Math.Clamp(layer.Request.Options?.MaxWidth ?? 480, 240, 1600)}px", layer.Request.Options?.MaxWidth is not (null or 480))
        .Build();

    private static string TitleId(SUIDialogLayer layer) => $"sui-dialog-{layer.Request.Id:N}-title";

    // A click lands on the backdrop when a press that began inside the dialog
    // (selecting text, dragging a slider) is released outside it. That is not
    // a request to dismiss; a press that started on the backdrop is.
    private Task BackdropClickedAsync(SUIDialogLayer layer)
    {
        var dragged = layer.PressStartedInside;
        layer.PressStartedInside = false;
        return dragged || layer.Request.Options?.CloseOnBackdropClick == false ? Task.CompletedTask : DismissAsync(layer);
    }

    /// <summary>Subscribes to the dialog service.</summary>
    protected override void OnInitialized()
        => DialogService.OnShow += OnShow;

    /// <summary>Loads the browser module once and opens every layer that is not open in the browser yet.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            var module = _module ?? await JS.InvokeAsync<IJSObjectReference>(
                "import",
                SUIInterop.Module("Components/Overlays/SUIDialogHost.razor.js"));
            if (_disposed || (_module is not null && !ReferenceEquals(_module, module)))
            {
                // Disposed while importing (DisposeAsync saw no module), or a
                // concurrent render already holds one: release this copy.
                await SUIInterop.DisposeQuietlyAsync(module);
                return;
            }
            _module = module;
            _dotNetReference ??= DotNetObjectReference.Create(this);
            if (!_hostInteropConnected)
            {
                _hostInteropConnected = true;
                await module.InvokeVoidAsync("connectDialogHost");
            }

            // A copy: a layer can be added or removed while a call is awaited.
            foreach (var layer in _layers.ToArray())
            {
                if (_disposed) return;
                if (layer.Opened || !_layers.Contains(layer)) continue;
                layer.Opened = true;
                await module.InvokeVoidAsync("openDialog", layer.Element, _dotNetReference);
            }
        }
        catch (Exception ex) when (SUIInterop.IsTeardown(ex, _disposed)) { }
    }

    private void OnShow(SUIDialogRequest request)
        => _ = InvokeAsync(() => Show(request));

    private void Show(SUIDialogRequest request)
    {
        if (_disposed)
        {
            request.Reference.Complete(null);
            return;
        }

        _layers.Add(new SUIDialogLayer(request));
        _ = CloseWhenCompletedAsync(request);
        StateHasChanged();
    }

    private async Task CloseWhenCompletedAsync(SUIDialogRequest request)
    {
        await request.Reference.Result;
        await InvokeAsync(() => CloseRequestAsync(request));
    }

    private async Task CloseRequestAsync(SUIDialogRequest request)
    {
        var layer = _layers.Find(candidate => candidate.Request.Reference == request.Reference);
        if (_disposed || layer is null || layer.Closing)
        {
            return;
        }

        // The layer stays on screen while the browser restores focus, and is
        // found by its own request afterwards: dialogs opened or closed in the
        // meantime are other entries of the list and are not touched.
        layer.Closing = true;
        await CloseInteropAsync(layer);
        _layers.Remove(layer);
        StateHasChanged();
    }

    private async Task DismissAsync(SUIDialogLayer layer)
    {
        layer.Request.Reference.Complete(null);
        await CloseRequestAsync(layer.Request);
    }

    /// <summary>Called by the browser module when Escape is pressed: dismisses the dialog on top unless it opted out.</summary>
    [JSInvokable]
    public Task DismissFromKeyboardAsync()
        => _layers.Count == 0 || _layers[^1].Request.Options?.CloseOnEscape == false
            ? Task.CompletedTask
            : DismissAsync(_layers[^1]);

    private async Task CloseInteropAsync(SUIDialogLayer layer)
    {
        if (_module is null || !layer.Opened)
        {
            return;
        }

        try
        {
            await _module.InvokeVoidAsync("closeDialog", layer.Element);
        }
        catch (Exception ex) when (SUIInterop.IsTeardown(ex, _disposed))
        {
            // The browser circuit is already gone; no focus can be restored there.
        }
    }

    /// <summary>Completes every open dialog with no result, releases the browser module and unsubscribes from the service.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DialogService.OnShow -= OnShow;
        var layers = _layers.ToArray();
        _layers.Clear();
        foreach (var layer in layers)
            layer.Request.Reference.Complete(null);
        foreach (var layer in layers)
            await CloseInteropAsync(layer);

        var module = _module;
        _module = null;
        if (module is not null)
        {
            try
            {
                if (_hostInteropConnected)
                {
                    await module.InvokeVoidAsync("disconnectDialogHost");
                }
            }
            catch (Exception ex) when (SUIInterop.IsDisposalNoise(ex))
            {
                // The browser circuit already released the module.
            }
            await SUIInterop.DisposeQuietlyAsync(module);
        }

        _dotNetReference?.Dispose();
    }
}

using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Services;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Renders the dialog requested through <c>ISUIDialogService</c> as a modal
/// (<c>role="dialog"</c>, <c>aria-modal</c>, <c>aria-labelledby</c>) with a backdrop,
/// focus trap, Escape dismissal and focus restore handled by <c>SUIDialogHost.razor.js</c>.
/// Only one dialog is shown at a time; a new request completes the previous one with <c>null</c>.
/// </summary>
public partial class SUIDialogHost
{
    private SUIDialogRequest? _current;
    private IDictionary<string, object?> _dialogParameters = new Dictionary<string, object?>();
    private ElementReference _dialogElement;
    private IJSObjectReference? _module;
    private DotNetObjectReference<SUIDialogHost>? _dotNetReference;
    private Guid? _openedRequestId;
    private bool _hostInteropConnected;
    private bool _disposed;

    /// <summary>
    /// Accessible name of the header close button. Defaults to Portuguese,
    /// like the rest of the library's built-in copy; hosts rendering another
    /// language pass their own.
    /// </summary>
    [Parameter]
    public string CloseLabel { get; set; } = "Fechar";

    private string? DialogCssomStyle => SUIStyleBuilder.Default()
        .Add("--sui-dialog-max-width", $"{Math.Clamp(_current?.Options?.MaxWidth ?? 480, 240, 1600)}px", _current?.Options?.MaxWidth is not (null or 480))
        .Build();

    // A click lands on the backdrop when a press that began inside the dialog
    // (selecting text, dragging a slider) is released outside it. That is not
    // a request to dismiss; a press that started on the backdrop is.
    private bool _pressStartedInsideDialog;

    private void PressedInsideDialog() => _pressStartedInsideDialog = true;

    private void ClickedInsideDialog() => _pressStartedInsideDialog = false;

    private void BackdropPressed() => _pressStartedInsideDialog = false;

    private Task BackdropClickedAsync()
    {
        var dragged = _pressStartedInsideDialog;
        _pressStartedInsideDialog = false;
        return dragged || _current?.Options?.CloseOnBackdropClick == false ? Task.CompletedTask : DismissAsync();
    }

    private string TitleId => $"sui-dialog-{_current?.Id:N}-title";

    /// <summary>Subscribes to <c>ISUIDialogService.OnShow</c>.</summary>
    protected override void OnInitialized()
        => DialogService.OnShow += OnShow;

    /// <summary>Loads the JS module, connects focus tracking once and opens the current request's dialog if it is not open yet.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed)
        {
            return;
        }

        try
        {
            _module ??= await JS.InvokeAsync<IJSObjectReference>(
                "import",
                "./_content/Sufficit.Blazor.UI/Components/Overlays/SUIDialogHost.razor.js");
            _dotNetReference ??= DotNetObjectReference.Create(this);
            if (!_hostInteropConnected)
            {
                await _module.InvokeVoidAsync("connectDialogHost");
                _hostInteropConnected = true;
            }

            if (_current is null || _openedRequestId == _current.Id)
            {
                return;
            }

            await _module.InvokeVoidAsync("openDialog", _dialogElement, _dotNetReference);
            _openedRequestId = _current.Id;
        }
        catch (Exception ex) when (SUIInterop.IsBrowserGone(ex)) { }
    }

    private void OnShow(SUIDialogRequest request)
        => _ = InvokeAsync(() => ShowAsync(request));

    private async Task ShowAsync(SUIDialogRequest request)
    {
        if (_disposed)
        {
            request.Reference.Complete(null);
            return;
        }

        if (_current is { } previous)
        {
            await CloseInteropAsync();
            previous.Reference.Complete(null);
        }

        _current = request;
        _dialogParameters = new Dictionary<string, object?>(request.Parameters);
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
        if (_current?.Reference != request.Reference)
        {
            return;
        }

        await CloseInteropAsync();

        // A dialog requested while the close interop was in flight is the
        // current one now. Clearing it here would erase it from the screen and
        // leave its caller awaiting a Result that never completes.
        if (_current?.Reference != request.Reference)
        {
            return;
        }

        _current = null;
        _dialogParameters = new Dictionary<string, object?>();
        StateHasChanged();
    }

    private async Task DismissAsync()
    {
        if (_current is not { } current)
        {
            return;
        }

        current.Reference.Complete(null);
        await CloseRequestAsync(current);
    }

    /// <summary>Called from JS on Escape; completes the current dialog with a <c>null</c> result.</summary>
    [JSInvokable]
    public Task DismissFromKeyboardAsync() => _current?.Options?.CloseOnEscape == false ? Task.CompletedTask : DismissAsync();

    private async Task CloseInteropAsync()
    {
        var opened = _openedRequestId;
        if (_module is null || opened is null)
        {
            _openedRequestId = null;
            return;
        }

        try
        {
            await _module.InvokeVoidAsync("closeDialog", _dialogElement);
        }
        catch (JSDisconnectedException)
        {
            // The browser circuit is already gone; no focus can be restored there.
        }
        finally
        {
            // Only forget the dialog this call closed; a newer one may have
            // been opened by a render while the interop was awaited.
            if (_openedRequestId == opened)
            {
                _openedRequestId = null;
            }
        }
    }

    /// <summary>Unsubscribes, completes any open dialog with <c>null</c> and releases the JS module.</summary>
    public async ValueTask DisposeAsync()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        DialogService.OnShow -= OnShow;
        _current?.Reference.Complete(null);
        await CloseInteropAsync();

        if (_module is not null)
        {
            try
            {
                if (_hostInteropConnected)
                {
                    await _module.InvokeVoidAsync("disconnectDialogHost");
                }
                await _module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The browser circuit already released the module.
            }
        }

        _dotNetReference?.Dispose();
    }
}

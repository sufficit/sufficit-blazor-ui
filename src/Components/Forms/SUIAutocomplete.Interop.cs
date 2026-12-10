using Sufficit.Blazor.UI.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Sufficit.Blazor.UI.Components;

public partial class SUIAutocomplete<TValue>
{
    [Inject] private IJSRuntime JS { get; set; } = default!;
    private ElementReference _inputElement, _listElement;
    private IJSObjectReference? _module;
    private bool _interopOpen;
    private int _lastRevealedIndex = -1;

    /// <summary>Loads the browser module once, opens or closes the top-layer list only on transitions and scrolls the active option into view; a list removed while a call is pending stops there.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed) return;
        try
        {
            await SyncBrowserAsync();
        }
        catch (Exception ex) when (SUIInterop.IsTeardown(ex, _disposed))
        {
            // Removed (or the circuit dropped) while a browser call was pending.
        }
    }

    private async Task SyncBrowserAsync()
    {
        var module = _module;
        if (module is null)
        {
            module = await JS.InvokeAsync<IJSObjectReference>("import", SUIInterop.Module("Components/Forms/SUIAutocomplete.razor.js"));
            if (_disposed || _module is not null)
            {
                // Removed meanwhile, or a concurrent render already holds a module.
                await SUIInterop.DisposeQuietlyAsync(module);
                return;
            }
            _module = module;
            await module.InvokeVoidAsync("connect", _inputElement);
            if (_disposed) return;
        }
        if (_open && !_interopOpen)
        {
            _interopOpen = true;
            await module.InvokeVoidAsync("openSelectMenu", _inputElement, _listElement);
        }
        else if (!_open && _interopOpen)
        {
            _interopOpen = false;
            await module.InvokeVoidAsync("closeSelectMenu", _listElement);
        }
        if (_disposed) return;
        if (_open && _activeIndex != _lastRevealedIndex)
        {
            // Do not consume a newer selection when an older JS call completes.
            _lastRevealedIndex = _activeIndex;
            await module.InvokeVoidAsync("revealActiveOption", _listElement);
        }
        if (!_open) _lastRevealedIndex = -1;
    }

    private async ValueTask DisconnectAsync()
    {
        var module = _module;
        _module = null;
        if (module is null) return;
        try
        {
            await module.InvokeVoidAsync("disconnect", _inputElement);
            await module.InvokeVoidAsync("closeSelectMenu", _listElement);
        }
        catch (Exception ex) when (SUIInterop.IsDisposalNoise(ex)) { }
        await SUIInterop.DisposeQuietlyAsync(module);
    }
}

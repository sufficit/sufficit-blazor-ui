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

    /// <summary>Loads the browser module once, opens or closes the top-layer list only on transitions and scrolls the active option into view.</summary>
    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (_disposed) return;
        if (_module is null)
        {
            _module = await JS.InvokeAsync<IJSObjectReference>("import", SUIInterop.Module("Components/Forms/SUIAutocomplete.razor.js"));
            if (_disposed) { await _module.DisposeAsync(); _module = null; return; }
            await _module.InvokeVoidAsync("connect", _inputElement);
        }
        if (_open && !_interopOpen)
        {
            _interopOpen = true;
            await _module.InvokeVoidAsync("openSelectMenu", _inputElement, _listElement);
        }
        else if (!_open && _interopOpen)
        {
            _interopOpen = false;
            await _module.InvokeVoidAsync("closeSelectMenu", _listElement);
        }
        if (_open && _activeIndex != _lastRevealedIndex)
        {
            // Do not consume a newer selection when an older JS call completes.
            _lastRevealedIndex = _activeIndex;
            await _module.InvokeVoidAsync("revealActiveOption", _listElement);
        }
        if (!_open) _lastRevealedIndex = -1;
    }

    private async ValueTask DisconnectAsync()
    {
        if (_module is null) return;
        try
        {
            await _module.InvokeVoidAsync("disconnect", _inputElement);
            await _module.InvokeVoidAsync("closeSelectMenu", _listElement);
            await _module.DisposeAsync();
        }
        catch (JSDisconnectedException) { }
    }
}

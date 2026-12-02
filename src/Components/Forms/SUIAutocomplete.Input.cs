using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Autocomplete field; this part handles typing, searching, keyboard movement and focus loss.</summary>
public partial class SUIAutocomplete<TValue>
{
    private async Task OnInputAsync(ChangeEventArgs args)
    {
        if (Disabled || ReadOnly) return;
        _query = args.Value?.ToString() ?? string.Empty;
        CancelPendingSearch();
        _items.Clear();
        _activeIndex = -1;
        _searchError = null;

        if (string.IsNullOrEmpty(_query) && !EqualityComparer<TValue?>.Default.Equals(_observedValue, default))
        {
            _observedValue = default;
            await ValueChanged.InvokeAsync(default);
        _field.Notify();
        }

        if (Disabled || (SearchFunc is null && SearchFuncAsync is null) || _query.Length < Math.Max(0, MinCharacters))
        {
            _loading = false;
            _open = false;
            return;
        }

        var searchCts = new CancellationTokenSource();
        _cts = searchCts;
        var token = searchCts.Token;
        var query = _query;
        _loading = true;
        _open = true;
        StateHasChanged();

        try
        {
            await Task.Delay(Math.Max(0, DebounceInterval), token);
            var results = SearchFuncAsync is not null
                ? await SearchFuncAsync(query, token)
                : await SearchFunc!(query);
            token.ThrowIfCancellationRequested();

            _items.AddRange(results.Take(Math.Max(0, MaxItems)));
            _activeIndex = _items.Count > 0 ? 0 : -1;
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            return;
        }
        catch
        {
            if (!token.IsCancellationRequested)
            {
                _searchError = SearchErrorText;
            }
        }
        finally
        {
            if (ReferenceEquals(_cts, searchCts))
            {
                _loading = false;
                _cts.Dispose();
                _cts = null;
            }
        }
    }

    private void OnFocus()
    {
        _focusVersion++;
        if (!Disabled && !ReadOnly && (_items.Count > 0 || _loading || !string.IsNullOrWhiteSpace(_searchError)))
        {
            _open = true;
        }
    }

    private async Task OnKeyDownAsync(KeyboardEventArgs args)
    {
        if (Disabled || ReadOnly || args.CtrlKey || args.MetaKey || args.AltKey)
        {
            return;
        }

        switch (args.Key)
        {
            case "ArrowDown":
                if (_items.Count > 0)
                {
                    _open = true;
                    _activeIndex = (_activeIndex + 1 + _items.Count) % _items.Count;
                }
                break;
            case "ArrowUp":
                if (_items.Count > 0)
                {
                    _open = true;
                    _activeIndex = (_activeIndex - 1 + _items.Count) % _items.Count;
                }
                break;
            case "Home":
                if (_items.Count > 0)
                {
                    _open = true;
                    _activeIndex = 0;
                }
                break;
            case "End":
                if (_items.Count > 0)
                {
                    _open = true;
                    _activeIndex = _items.Count - 1;
                }
                break;
            case "Enter":
                if (_open && _activeIndex >= 0 && _activeIndex < _items.Count)
                {
                    await SelectAsync(_items[_activeIndex]);
                }
                break;
            case "Escape":
                _open = false;
                _activeIndex = -1;
                break;
        }
    }

    private async Task OnFocusOutAsync(FocusEventArgs _)
    {
        var version = ++_focusVersion;
        await Task.Delay(120);
        if (_disposed || version != _focusVersion)
        {
            return;
        }

        _open = false;
        // Text typed and abandoned is not a value: nothing can read it. Leaving
        // it in the box next to the previous selection shows one thing and
        // submits another, so the box goes back to what is actually bound.
        // The last value this component emitted or received, not the parameter:
        // right after a selection the parent may not have re-rendered yet.
        var bound = _observedValue is null ? string.Empty : ToDisplayString(_observedValue);
        if (!ReadOnly && !string.Equals(_query, bound, StringComparison.Ordinal))
        {
            CancelPendingSearch();
            _query = bound;
            _items.Clear();
            _activeIndex = -1;
            _loading = false;
        }
        await InvokeAsync(StateHasChanged);
    }
}

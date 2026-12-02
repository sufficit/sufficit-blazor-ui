using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Select field; this part handles opening, keyboard movement and choosing an option.</summary>
public partial class SUISelect<TValue>
{
    private void Toggle()
    {
        if (Disabled)
        {
            return;
        }

        _open = !_open;
        if (_open)
        {
            _activeIndex = SelectedIndex();
        }
    }

    private async Task OnKeyDown(KeyboardEventArgs args)
    {
        if (Disabled || _items.Count == 0)
        {
            return;
        }

        switch (args.Key)
        {
            case "Escape":
                _open = false;
                break;
            case "ArrowDown":
                OpenAndMove(1);
                break;
            case "ArrowUp":
                OpenAndMove(-1);
                break;
            case "Home":
                _open = true;
                _activeIndex = FindEnabledIndex(0, 1);
                break;
            case "End":
                _open = true;
                _activeIndex = FindEnabledIndex(_items.Count - 1, -1);
                break;
            case "Enter":
            case " ":
                if (!_open)
                {
                    _open = true;
                    _activeIndex = SelectedIndex();
                }
                else if (_activeIndex >= 0)
                {
                    await SelectAsync(_items[_activeIndex]);
                }
                break;
        }
    }

    private void OpenAndMove(int direction)
    {
        if (!_open)
        {
            _open = true;
            var selected = SelectedItem;
            _activeIndex = selected is not null && !selected.Disabled
                ? _items.IndexOf(selected)
                : FindEnabledIndex(direction > 0 ? 0 : _items.Count - 1, direction);
            return;
        }

        _open = true;
        var current = _activeIndex >= 0 ? _activeIndex : SelectedIndex();
        var next = current + direction;
        if (current < 0)
        {
            next = direction > 0 ? 0 : _items.Count - 1;
        }

        _activeIndex = FindEnabledIndex(next, direction);
    }

    private async Task OnFocusOutAsync(FocusEventArgs _)
    {
        // Keep multiple close paths: toggle, option selection, Escape, and focus loss
        // cover pointer, keyboard, and browser-specific interaction scenarios.
        var focusVersion = ++_focusVersion;
        await Task.Delay(120);
        // A previous blur must not close a menu after focus has returned.
        if (!_open || focusVersion != _focusVersion)
        {
            return;
        }

        _open = false;
        await InvokeAsync(StateHasChanged);
    }

    private async Task SelectAsync(SUISelectItem item)
    {
        if (item.Disabled)
        {
            return;
        }

        _open = false;
        _activeIndex = _items.IndexOf(item);

        if (TryConvertValue(item.Value, out var value))
        {
            await ValueChanged.InvokeAsync(value);
        _field.Notify();
        }
    }

    private int SelectedIndex()
    {
        var selected = SelectedItem;
        if (selected is not null && !selected.Disabled)
        {
            return _items.IndexOf(selected);
        }

        return FindEnabledIndex(0, 1);
    }

    private bool IsSelected(SUISelectItem item)
        => ReferenceEquals(item, SelectedItem);

    private string OptionClass(int index)
    {
        var item = _items[index];
        var classes = new List<string> { "sui-select__option" };
        if (index == _activeIndex)
        {
            classes.Add("sui-select__option--active");
        }

        if (item.Disabled)
        {
            classes.Add("sui-select__option--disabled");
        }

        return string.Join(" ", classes);
    }

    private string OptionId(int index) => $"{EffectiveId}-option-{index}";

    private int FindEnabledIndex(int start, int direction)
    {
        if (_items.Count == 0)
        {
            return -1;
        }

        var index = Math.Clamp(start, 0, _items.Count - 1);
        while (index >= 0 && index < _items.Count)
        {
            if (!_items[index].Disabled)
            {
                return index;
            }

            index += direction;
        }

        return -1;
    }
}

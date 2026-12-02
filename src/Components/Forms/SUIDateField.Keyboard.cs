using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using Sufficit.Blazor.UI.Utilities;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Date field; this part handles keyboard movement in the trigger and the calendar grid.</summary>
public partial class SUIDateField
{
    private void OnTriggerKeyDown(KeyboardEventArgs args)
    {
        if (Disabled)
        {
            return;
        }

        if (args.Key is "Enter" or " " or "ArrowDown")
        {
            if (!_open)
            {
                Toggle();
            }
        }
        else if (args.Key == "Escape")
        {
            Close(restoreFocus: true);
        }
    }

    private void OnPopoverKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Escape")
        {
            Close(restoreFocus: true);
        }
    }

    private async Task OnDayKeyDown(KeyboardEventArgs args, DateOnly date)
    {
        switch (args.Key)
        {
            case "Enter":
            case " ":
                await SelectDateAsync(date);
                return;
            case "ArrowLeft":
                Focus(AddDays(date, EffectiveCulture.TextInfo.IsRightToLeft ? 1 : -1));
                return;
            case "ArrowRight":
                Focus(AddDays(date, EffectiveCulture.TextInfo.IsRightToLeft ? -1 : 1));
                return;
            case "ArrowUp":
                Focus(AddDays(date, -7));
                return;
            case "ArrowDown":
                Focus(AddDays(date, 7));
                return;
            case "Home":
                Focus(AddDays(date, -WeekdayOffset(date)));
                return;
            case "End":
                Focus(AddDays(date, 6 - WeekdayOffset(date)));
                return;
            case "PageUp":
                Focus(AddMonths(date, args.ShiftKey ? -12 : -1));
                return;
            case "PageDown":
                Focus(AddMonths(date, args.ShiftKey ? 12 : 1));
                return;
        }
    }

    private void MoveMonth(int delta)
    {
        if (!CanMoveMonth(delta))
        {
            return;
        }

        Focus(AddMonths(_focusedDate, delta));
    }

    private void Focus(DateOnly date)
    {
        _focusedDate = Clamp(date);
        _displayMonth = StartOfMonth(_focusedDate);
        _focusPending = true;
    }
}

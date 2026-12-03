using Microsoft.AspNetCore.Components.Web;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Sliding tab list with roving keyboard focus.</summary>
public partial class SUISlidingTabs
{
    private async Task HandleKeyDown(KeyboardEventArgs args, int index)
    {
        if (_panels.Count == 0 || args.AltKey || args.CtrlKey || args.MetaKey)
            return;

        var nextIndex = args.Key switch
        {
            "ArrowRight" => (index + 1) % _panels.Count,
            "ArrowLeft" => (index - 1 + _panels.Count) % _panels.Count,
            "Home" => 0,
            "End" => _panels.Count - 1,
            _ => -1,
        };

        if (nextIndex < 0) return;
        var direction = args.Key is "End" or "ArrowLeft" ? -1 : 1;
        for (var skipped = 0; _panels[nextIndex].Disabled; skipped++)
        {
            if (skipped >= _panels.Count - 1) return;
            nextIndex = (nextIndex + direction + _panels.Count) % _panels.Count;
        }

        _pendingFocusIndex = nextIndex;
        await ActivateAsync(nextIndex);
    }
}

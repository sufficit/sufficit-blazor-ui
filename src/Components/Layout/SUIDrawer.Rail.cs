using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Rail (mini) presentation, remembered state, device Back and page scroll lock
/// of <see cref="SUIDrawer"/>.
/// </summary>
public partial class SUIDrawer
{
    /// <summary>
    /// Name of the cascading <see cref="bool"/> that turns top-level <see cref="SUINavGroup"/>
    /// items into rail icons with flyouts and <see cref="SUINavLink"/> items into icon-only
    /// entries with tooltips. The drawer cascades it on its own; host layouts that build a
    /// rail without a drawer can cascade it too.
    /// </summary>
    public const string RailModeCascadeName = "SufficitRailMode";

    private bool _stateRestored;
    private bool _savedOpen;
    private bool _savedRail;

    /// <summary>
    /// Shows the drawer as a narrow rail (<see cref="RailWidth"/>) on wide viewports:
    /// top-level nav groups become icons whose children open in a flyout on hover, focus or
    /// click, and links show only their icon with a tooltip. A compact (modal) drawer
    /// always shows the full menu. Bindable through <see cref="RailChanged"/>.
    /// </summary>
    [Parameter] public bool Rail { get; set; }

    /// <summary>Raised when the drawer changes <see cref="Rail"/> itself (<see cref="ToggleAsync"/> or a restored <see cref="StateKey"/>).</summary>
    [Parameter] public EventCallback<bool> RailChanged { get; set; }

    /// <summary>Width of the rail as a CSS length. Default 64px (a 48px item plus its margins).</summary>
    [Parameter] public string RailWidth { get; set; } = "64px";

    /// <summary>
    /// Opt-in browser storage key (<c>localStorage</c>). When set, the drawer remembers
    /// <see cref="Open"/> and <see cref="Rail"/> chosen on wide viewports and restores them
    /// on the next visit, raising <see cref="OpenChanged"/>/<see cref="RailChanged"/>.
    /// Compact drawers are transient and always start closed. Null (default) stores nothing.
    /// </summary>
    [Parameter] public string? StateKey { get; set; }

    /// <summary>
    /// Stops the page behind an open compact (modal) drawer from scrolling (phones and
    /// tablets), paying the lost scrollbar back as padding so nothing shifts. A full-screen
    /// compact drawer always locks. Off by default.
    /// </summary>
    [Parameter] public bool LockScroll { get; set; }

    /// <summary>
    /// While a compact drawer is open, the device Back button (or back swipe) closes it
    /// instead of leaving the page: opening adds a history entry that closing removes.
    /// A navigation from inside the drawer keeps the new page. Off by default.
    /// </summary>
    [Parameter] public bool CloseOnBack { get; set; }

    /// <summary>True while a responsive drawer is below <see cref="ResponsiveBreakpoint"/> (or always, for a temporary one): the drawer is a modal sheet.</summary>
    public bool IsCompact => _isCompact;

    /// <summary>
    /// The menu button behaviour: on a compact viewport opens or closes the drawer; on a wide
    /// one switches between the rail and the full drawer (or opens a closed drawer).
    /// </summary>
    public async Task ToggleAsync()
    {
        if (_isCompact || !Open)
        {
            await SetOpenAsync(!Open);
            return;
        }

        await SetRailAsync(!Rail);
    }

    /// <summary>Called from JS with the stored state when the drawer is measured on a wide viewport.</summary>
    [JSInvokable]
    public async Task RestoreStateAsync(bool? open, bool? rail)
    {
        if (_disposed)
            return;

        if (!_isCompact)
        {
            if (open is bool storedOpen && !IsTemporary)
            {
                Open = storedOpen;
                await OpenChanged.InvokeAsync(storedOpen);
            }

            if (rail is bool storedRail)
                await SetRailAsync(storedRail);
        }

        _savedOpen = Open;
        _savedRail = Rail;
        _stateRestored = true;
        await InvokeAsync(StateHasChanged);
    }

    /// <summary>Called from JS when the device Back button consumed the history entry of an open compact drawer.</summary>
    [JSInvokable]
    public Task CloseFromBackAsync() => SetOpenAsync(false);

    private async Task SetRailAsync(bool value)
    {
        if (Rail == value)
            return;

        Rail = value;
        await RailChanged.InvokeAsync(value);
        await InvokeAsync(StateHasChanged);
    }

    private async Task SaveStateAsync(IJSObjectReference interop)
    {
        if (string.IsNullOrWhiteSpace(StateKey) || !_stateRestored || _isCompact
            || (_savedOpen == Open && _savedRail == Rail))
            return;

        _savedOpen = Open;
        _savedRail = Rail;
        await interop.InvokeVoidAsync("saveState", Open, Rail);
    }

    /// <summary>True when the rail presentation is in effect: <see cref="Rail"/> on a wide viewport.</summary>
    private bool RailActive => Rail && !_isCompact;

    private string EffectiveWidth => RailActive ? RailWidth : Width;
}

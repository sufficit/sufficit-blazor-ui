using Microsoft.AspNetCore.Components;
using System;
using System.Runtime.CompilerServices;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Keeps a single rail flyout open per user session.
/// </summary>
/// <remarks>
/// The coordinator is looked up by the <see cref="NavigationManager"/> of the
/// component, which the framework scopes to one circuit on Blazor Server and to
/// the single user on WebAssembly. A process-wide event would make one user's
/// rail close another user's flyout and touch that component outside its own
/// dispatcher. The table holds its keys weakly, so a finished circuit releases
/// its coordinator without any explicit cleanup.
/// </remarks>
internal sealed class SUIRailFlyoutCoordinator
{
    private static readonly ConditionalWeakTable<NavigationManager, SUIRailFlyoutCoordinator> Coordinators = new();

    /// <summary>Raised with the group whose flyout has just opened.</summary>
    public event Action<SUINavGroup>? Opened;

    /// <summary>Returns the coordinator of the session that owns <paramref name="navigation"/>.</summary>
    public static SUIRailFlyoutCoordinator For(NavigationManager navigation)
        => Coordinators.GetValue(navigation, static _ => new SUIRailFlyoutCoordinator());

    /// <summary>Tells the other rail groups of the same session that <paramref name="opener"/> opened its flyout.</summary>
    public void NotifyOpened(SUINavGroup opener) => Opened?.Invoke(opener);
}

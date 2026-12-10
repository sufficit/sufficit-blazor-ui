using Microsoft.AspNetCore.Components;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Panel presentation options of <see cref="SUITabs"/>.</summary>
public partial class SUITabs
{
    /// <summary>
    /// Pads the active panel on every side (16px) instead of only above and below,
    /// for tabs inside a card or a bordered area. Any other inset: set the
    /// <c>--sui-tabs-panel-padding</c> variable (a padding shorthand) on the tabs or an ancestor.
    /// </summary>
    [Parameter] public bool PanelInset { get; set; }
}

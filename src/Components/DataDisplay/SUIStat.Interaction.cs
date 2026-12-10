using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Sufficit.Blazor.UI.Components;

/// <summary>
/// Density and interaction surface of <see cref="SUIStat"/>: a compact tile and
/// a card that is itself the link or button, so consumers do not wrap it in a
/// <c>SUIButton</c> and restyle the button's label.
/// </summary>
public partial class SUIStat
{
    /// <summary>
    /// Compact tile for inline summaries: drops the 6.4rem minimum height, tightens
    /// the padding and steps the value down to the h6 size.
    /// </summary>
    [Parameter] public bool Dense { get; set; }

    /// <summary>
    /// Renders the whole card as a link to this URL (an <c>&lt;a&gt;</c> element),
    /// with hover, keyboard focus and the shared focus ring. <see cref="OnClick"/>
    /// still runs when both are set.
    /// </summary>
    [Parameter] public string? Href { get; set; }

    /// <summary>Anchor <c>target</c> (e.g. <c>_blank</c>); only used with <see cref="Href"/>.</summary>
    [Parameter] public string? Target { get; set; }

    /// <summary>
    /// Makes the card a button (or runs alongside <see cref="Href"/>): the card
    /// receives focus, activates with Enter/Space and shows the focus ring.
    /// </summary>
    [Parameter] public EventCallback<MouseEventArgs> OnClick { get; set; }

    /// <summary>
    /// Disables an interactive card (<see cref="Href"/> or <see cref="OnClick"/>):
    /// the button gets <c>disabled</c>; the link loses its <c>href</c> and gets
    /// <c>aria-disabled="true"</c>. Ignored on a static card.
    /// </summary>
    [Parameter] public bool Disabled { get; set; }

    private bool IsLink => !string.IsNullOrWhiteSpace(Href);
    private bool IsButton => !IsLink && OnClick.HasDelegate;
    private bool IsInteractive => IsLink || IsButton;

    private string? LinkRel
        => !string.IsNullOrWhiteSpace(Target) && Target != "_self" ? "noopener noreferrer" : null;

    private Task HandleClickAsync(MouseEventArgs args)
        => Disabled || !OnClick.HasDelegate ? Task.CompletedTask : OnClick.InvokeAsync(args);
}

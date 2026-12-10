using Microsoft.AspNetCore.Components;

namespace Sufficit.Blazor.UI.Components;

/// <summary>Presentation options of <see cref="SUIButton"/> beyond variant, colour and size.</summary>
public partial class SUIButton
{
    /// <summary>
    /// Renders the button as plain inline content, for links inside table cells
    /// and running text: no padding, minimum height, border, fill or shadow, the
    /// surrounding font, start alignment and an underline on hover. Keyboard
    /// focus and the focus ring stay. Overrides the look of <see cref="VariantValue"/>;
    /// <see cref="ColorValue"/> still sets the text colour (<c>Default</c> follows the body text).
    /// </summary>
    [Parameter] public bool Plain { get; set; }

    /// <summary>
    /// Stretches the button to the container's width on phones (below 600px)
    /// only; wider screens keep the natural width. <see cref="FullWidth"/> wins when both are set.
    /// </summary>
    [Parameter] public bool FullWidthOnMobile { get; set; }

    /// <summary>
    /// Secondary line under the label (smaller, regular weight), e.g. what a menu
    /// action or a choice does. The button aligns its content to the start and
    /// lets both lines wrap.
    /// </summary>
    [Parameter] public string? Description { get; set; }

    private bool HasDescription => !string.IsNullOrWhiteSpace(Description);
}

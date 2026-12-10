namespace Sufficit.Blazor.UI.Components;

/// <summary>One entry of <see cref="SUIBreadcrumbs.Items"/>: the visible text, an optional link and an optional icon.</summary>
/// <param name="Text">Visible text of the entry.</param>
/// <param name="Href">Link of the entry; null renders plain text. The last entry is the current page and never a link.</param>
/// <param name="Icon">Optional SUI icon name or inline SVG shown before the text (decorative).</param>
public sealed record SUIBreadcrumb(string Text, string? Href = null, string? Icon = null);

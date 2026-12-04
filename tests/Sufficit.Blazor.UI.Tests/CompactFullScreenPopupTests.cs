namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Mobile fluidity rule (owner, 2026-12-04): on compact screens dialogs (the screens that open in the centre)
/// take the full screen over the product's soft themed background (--sui-overlay-compact-background).
/// Context menus and other popovers stay anchored popovers.
/// </summary>
public sealed class CompactFullScreenPopupTests
{
    [Theory]
    [InlineData("src/styles/sui-shared-dialog-host.css", ".sui-dialog {")]
    [InlineData("src/wwwroot/styles/sui-shared-dialog-host.css", ".sui-dialog {")]
    public void DialogsOpenFullScreenWithTheProductBackgroundOnCompactScreens(string file, string rule)
    {
        var css = File.ReadAllText(Path.Combine(RepositoryLayout.Root, file));
        var compact = css[css.IndexOf("@media (max-width: 599.98px)", StringComparison.Ordinal)..];
        Assert.Contains(rule, compact, StringComparison.Ordinal);
        Assert.Contains("100dvh", compact, StringComparison.Ordinal);
        Assert.Contains("var(--sui-overlay-compact-background, var(--sui-surface))", compact, StringComparison.Ordinal);
        Assert.DoesNotContain(".sui-context-menu", css, StringComparison.Ordinal);
    }
}

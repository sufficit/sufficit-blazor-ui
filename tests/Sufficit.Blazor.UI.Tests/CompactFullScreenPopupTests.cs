using Bunit;
using Sufficit.Blazor.UI.Components;
namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Mobile fluidity rule (owner, 2026-12-04): on compact screens every popup opens full screen, and the
/// product may give it a soft themed background (--sui-overlay-compact-background).
/// </summary>
public sealed class CompactFullScreenPopupTests
{
    [Fact]
    public async Task ContextMenuHasACompactHeaderWhoseCloseButtonDismissesIt()
    {
        using var context = new BunitContext(); context.JSInterop.Mode = JSRuntimeMode.Loose;
        context.JSInterop.SetupSuiModule("Components/Overlays/SUIContextMenu.razor.js");
        var dismissed = 0;
        var cut = context.Render<SUIContextMenu>(p => p.Add(c => c.Label, "Ações da conversa")
            .Add(c => c.OnDismiss, () => dismissed++)
            .AddChildContent("<button role=\"menuitem\">Renomear</button>"));

        Assert.Equal("Ações da conversa", cut.Find(".sui-context-menu__title").TextContent);
        var close = cut.Find(".sui-context-menu__close");
        Assert.Equal("Fechar", close.GetAttribute("aria-label"));
        Assert.Null(close.GetAttribute("role"));
        await close.ClickAsync(new());
        Assert.Equal(1, dismissed);
    }

    [Theory]
    [InlineData("src/styles/sui-shared-dialog-host.css", ".sui-dialog {")]
    [InlineData("src/wwwroot/styles/sui-shared-dialog-host.css", ".sui-dialog {")]
    [InlineData("src/styles/sui-shared-dialog-host.css", ":root .sui-context-menu[popover] {")]
    public void PopupsOpenFullScreenWithTheProductBackgroundOnCompactScreens(string file, string rule)
    {
        var css = File.ReadAllText(Path.Combine(RepositoryLayout.Root, file));
        var compact = css[css.IndexOf("@media (max-width: 599.98px)", StringComparison.Ordinal)..];
        Assert.Contains(rule, compact, StringComparison.Ordinal);
        Assert.Contains("100dvh", compact, StringComparison.Ordinal);
        Assert.Contains("var(--sui-overlay-compact-background, var(--sui-surface))", compact, StringComparison.Ordinal);
    }
}

using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Pieces a consumer migration needed before it could drop its own markup: filter chips,
/// tinted chips, key/value facts, inline disclosures and live activity logs.
/// </summary>
public sealed class MigrationGapComponentsTests
{
    [Fact]
    public void Chip_Selected_IsAPressedToggleAndAccentTintsIt()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIChip>(p => p
            .Add(c => c.OnClick, () => { })
            .Add(c => c.Selected, true)
            .Add(c => c.Accent, "hsl(210 70% 50%)")
            .AddChildContent("github"));

        Assert.Equal("true", cut.Find(".sui-chip__action").GetAttribute("aria-pressed"));
        var root = cut.Find(".sui-chip");
        Assert.True(root.ClassList.Contains("sui-chip--selected"));
        Assert.True(root.ClassList.Contains("sui-chip--accent"));
        Assert.Equal("--sui-chip-accent:hsl(210 70% 50%)", root.GetAttribute("data-sui-style"));
    }

    [Fact]
    public void Chip_WithoutSelected_HasNoPressedState()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIChip>(p => p.Add(c => c.OnClick, () => { }).AddChildContent("a"));
        Assert.False(cut.Find(".sui-chip__action").HasAttribute("aria-pressed"));
    }

    [Fact]
    public void FactList_RendersTermsValuesAndEmptyDash()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIFactList>(p => p.AddChildContent<SUIFact>(f => f
            .Add(x => x.Label, "Nó").Add(x => x.Value, "eveo-k3s-01").Add(x => x.Monospace, true)));
        Assert.Equal("Nó", cut.Find("dl.sui-facts > dt").TextContent);
        Assert.Equal("eveo-k3s-01", cut.Find("dd.sui-facts__value--mono").TextContent.Trim());

        var empty = context.Render<SUIFact>(p => p.Add(x => x.Label, "Rótulos"));
        Assert.Equal("—", empty.Find("dd").TextContent.Trim());
    }

    [Fact]
    public void ExpansionPanel_Dense_AddsTheModifier()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIExpansionPanel>(p => p.Add(x => x.Title, "Ver detalhes").Add(x => x.Dense, true));
        Assert.True(cut.Find(".sui-expansion").ClassList.Contains("sui-expansion--dense"));
    }

    [Fact]
    public void Timeline_FollowLatest_IsALabelledLogAndItemsCarryTheirAppearance()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUITimeline>(p => p
            .Add(x => x.FollowLatest, true).Add(x => x.Dense, true).Add(x => x.ScrollLabel, "Console")
            .AddChildContent<SUITimelineItem>(i => i
                .Add(x => x.Appearance, SUITimelineAppearance.Highlight)
                .Add(x => x.ColorValue, SUIColor.Warning)
                .Add(x => x.Title, "Aprovação")));

        var log = cut.Find(".sui-timeline__viewport");
        Assert.Equal("log", log.GetAttribute("role"));
        Assert.Equal("Console", log.GetAttribute("aria-label"));
        Assert.True(cut.Find("ol.sui-timeline").ClassList.Contains("sui-timeline--dense"));
        var item = cut.Find(".sui-timeline__item");
        Assert.True(item.ClassList.Contains("sui-timeline__item--highlight"));
        Assert.True(item.ClassList.Contains("sui-timeline__item--tone-warning"));
    }
}

using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Layout gaps reported by the sufficit-blazor SUI adoption (checkpoint 4,
/// part 2): table stacking and scrolling, dense sections, tab panel inset,
/// quiet alerts, truncated text and the matching style contracts.
/// </summary>
public sealed class AdoptionGapsLayoutTests : BunitContext
{
    public AdoptionGapsLayoutTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static readonly string[] Rows = ["A", "B"];

    [Fact]
    public void Table_StackOnNarrowContainer_MarksWrapperAndTableAndCarriesTheWidth()
    {
        var cut = Render<SUITable<string>>(p => p.Add(c => c.Items, Rows)
            .Add(c => c.StackOnNarrowContainer, true).Add(c => c.StackContainerWidth, "58rem")
            .Add(c => c.RowTemplate, row => b => b.AddContent(0, row)));

        var wrapper = cut.Find(".sui-table-wrapper");
        Assert.True(wrapper.ClassList.Contains("sui-table-wrapper--stack-container"));
        Assert.Equal("--sui-table-stack-below:58rem", wrapper.GetAttribute("data-sui-style"));
        Assert.True(cut.Find("table").ClassList.Contains("sui-table--stack-container"));
        Assert.False(wrapper.ClassList.Contains("sui-table-wrapper--clip"));
    }

    [Fact]
    public void Table_HorizontalScrollOff_ClipsUnlessVirtualized()
    {
        var clipped = Render<SUITable<string>>(p => p.Add(c => c.Items, Rows).Add(c => c.HorizontalScroll, false));
        Assert.True(clipped.Find(".sui-table-wrapper").ClassList.Contains("sui-table-wrapper--clip"));
        Assert.Null(clipped.Find(".sui-table-wrapper").GetAttribute("data-sui-style"));

        var virtualized = Render<SUITable<string>>(p => p.Add(c => c.Items, Rows).Add(c => c.HorizontalScroll, false).Add(c => c.Virtualize, true));
        Assert.False(virtualized.Find(".sui-table-wrapper").ClassList.Contains("sui-table-wrapper--clip"));
    }

    [Fact]
    public void Section_Dense_AppliesToCardSectionsOnly()
    {
        var card = Render<SUISection>(p => p.Add(c => c.Title, "Extrato").Add(c => c.Dense, true));
        Assert.True(card.Find("section").ClassList.Contains("sui-section--dense"));

        var flat = Render<SUISection>(p => p.Add(c => c.Title, "Extrato").Add(c => c.Dense, true).Add(c => c.Flat, true));
        Assert.False(flat.Find("section").ClassList.Contains("sui-section--dense"));
    }

    [Fact]
    public void Tabs_PanelInset_AddsTheInsetModifier()
    {
        var cut = Render<SUITabs>(p => p.Add(c => c.PanelInset, true));
        Assert.True(cut.Find(".sui-tabs").ClassList.Contains("sui-tabs--inset"));
    }

    [Fact]
    public void Alert_Quiet_KeepsTheToneAndAddsTheQuietSurface()
    {
        var cut = Render<SUIAlert>(p => p.Add(c => c.Quiet, true).Add(c => c.ToneValue, SUITone.Neutral).AddChildContent("Nota"));
        var alert = cut.Find(".sui-alert");
        Assert.True(alert.ClassList.Contains("sui-alert--quiet"));
        Assert.True(alert.ClassList.Contains("sui-alert--neutral"));
    }

    [Fact]
    public void Text_TruncateWinsOverNoWrap()
    {
        var truncated = Render<SUIText>(p => p.Add(c => c.Truncate, true).Add(c => c.NoWrap, true).AddChildContent("x"));
        Assert.True(truncated.Find(".sui-text").ClassList.Contains("sui-text--truncate"));
        Assert.False(truncated.Find(".sui-text").ClassList.Contains("sui-text--nowrap"));

        var nowrap = Render<SUIText>(p => p.Add(c => c.NoWrap, true).AddChildContent("x"));
        Assert.True(nowrap.Find(".sui-text").ClassList.Contains("sui-text--nowrap"));
    }

    [Fact]
    public void Styles_ShipTheAdoptionContracts()
    {
        var root = RepositoryLayout.Root;
        string Read(string relative) => File.ReadAllText(Path.Combine(root, relative));

        var stat = Read("src/Components/DataDisplay/SUIStat.razor.css");
        Assert.Contains("color-mix(in srgb,var(--_stat) 80%,var(--sui-text-primary))", stat, StringComparison.Ordinal);
        Assert.Contains(".sui-stat--interactive:focus-visible", stat, StringComparison.Ordinal);

        var table = Read("src/Components/DataDisplay/SUITable.razor.css");
        Assert.Contains("background-image: linear-gradient(var(--sui-table-row-hover", table, StringComparison.Ordinal);
        Assert.DoesNotContain(".sui-table__row:hover { background:", table, StringComparison.Ordinal);

        var responsive = RepositoryLayout.ReadStyles("sui-table-responsive.css");
        Assert.Contains("@container sui-table (width < 40em)", responsive, StringComparison.Ordinal);
        Assert.Contains("--sui-table-stack-below", responsive, StringComparison.Ordinal);

        Assert.Contains("--sui-tabs-panel-padding", Read("src/Components/Navigation/SUITabs.razor.css"), StringComparison.Ordinal);
        Assert.Contains(".sui-alert--quiet", RepositoryLayout.ReadStyles("sui-shared-alert.css"), StringComparison.Ordinal);
    }
}

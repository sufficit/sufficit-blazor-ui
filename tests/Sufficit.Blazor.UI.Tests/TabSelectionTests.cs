using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class TabSelectionTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(8)]
    public void InvalidIndexKeepsOneTabReachable(int index)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUITabs>(p => p.Add(t => t.ActiveIndex, index)
            .AddChildContent<SUITabPanel>(c => c.Add(t => t.Text, "One")));
        Assert.Single(cut.FindAll("[role=tab][tabindex='0'][aria-selected=true]"));
    }

    [Fact]
    public void SlidingTabsSkipDisabledMiddleOption()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUISlidingTabs>(p => p.Add(t => t.ActiveIndex, -1)
            .AddChildContent<SUISlidingTabPanel>(c => c.Add(t => t.Text, "One"))
            .AddChildContent<SUISlidingTabPanel>(c => c.Add(t => t.Text, "Two").Add(t => t.Disabled, true))
            .AddChildContent<SUISlidingTabPanel>(c => c.Add(t => t.Text, "Three")));
        cut.Find("[tabindex='0'][role=tab]").KeyDown("ArrowRight");
        Assert.Equal("Three", cut.Find("[tabindex='0'][role=tab]").GetAttribute("aria-label"));
    }
}

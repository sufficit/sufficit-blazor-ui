using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Application shell gaps from the sufficit-blazor adoption (release C, G1/G2): the drawer
/// rail with flyouts, remembered state and device Back, the hiding app bar and breadcrumbs.
/// </summary>
public sealed class ShellGapsTests : BunitContext
{
    public ShellGapsTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    private static RenderFragment RailNavigation => builder =>
    {
        builder.OpenComponent<SUINavGroup>(0);
        builder.AddAttribute(1, nameof(SUINavGroup.Title), "Telefonia");
        builder.AddAttribute(2, nameof(SUINavGroup.Icon), SUIIcons.Info);
        builder.AddAttribute(3, nameof(SUINavGroup.ChildContent), (RenderFragment)(child =>
        {
            child.OpenComponent<SUINavLink>(0);
            child.AddAttribute(1, nameof(SUINavLink.Title), "Ramais");
            child.AddAttribute(2, nameof(SUINavLink.Href), "/ramais");
            child.CloseComponent();
        }));
        builder.CloseComponent();
    };

    [Fact]
    public void Drawer_Rail_UsesTheRailWidthAndTurnsGroupsIntoFlyouts()
    {
        var cut = Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.Rail, true)
            .Add(c => c.Width, "260px").AddChildContent(RailNavigation));

        var drawer = cut.Find("aside.sui-drawer");
        Assert.Contains("sui-drawer--rail", drawer.ClassList);
        Assert.Equal("--sui-drawer-width:64px", drawer.GetAttribute("data-sui-style"));
        Assert.NotNull(cut.Find(".sui-rail-group button.sui-rail-trigger"));

        cut.Render(p => p.Add(c => c.Rail, false));
        drawer = cut.Find("aside.sui-drawer");
        Assert.DoesNotContain("sui-drawer--rail", drawer.ClassList);
        Assert.Equal("--sui-drawer-width:260px", drawer.GetAttribute("data-sui-style"));
        Assert.Empty(cut.FindAll(".sui-rail-group"));
    }

    [Fact]
    public async Task Drawer_Rail_NeverAppliesToACompactDrawer()
    {
        var cut = Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.Rail, true)
            .Add(c => c.Variant, "responsive").AddChildContent(RailNavigation));
        await cut.InvokeAsync(() => cut.Instance.SetCompactStateAsync(true));

        Assert.True(cut.Instance.IsCompact);
        Assert.DoesNotContain("sui-drawer--rail", cut.Find("aside.sui-drawer").ClassList);
        Assert.Empty(cut.FindAll(".sui-rail-group"));
    }

    [Fact]
    public async Task Drawer_ToggleAsync_SwitchesTheRailWhenWideAndOpensWhenCompact()
    {
        bool? rail = null, open = null;
        var cut = Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.Variant, "responsive")
            .Add(c => c.RailChanged, value => rail = value).Add(c => c.OpenChanged, value => open = value));
        await cut.InvokeAsync(() => cut.Instance.SetCompactStateAsync(false));

        await cut.InvokeAsync(cut.Instance.ToggleAsync);
        Assert.True(rail);
        Assert.Null(open);

        cut.Render(p => p.Add(c => c.Open, false));
        await cut.InvokeAsync(() => cut.Instance.SetCompactStateAsync(true));
        await cut.InvokeAsync(cut.Instance.ToggleAsync);
        Assert.True(open);
    }

    [Fact]
    public async Task Drawer_RestoreState_AppliesTheStoredChoiceOnWideViewportsOnly()
    {
        bool? rail = null, open = null;
        var cut = Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.Variant, "responsive")
            .Add(c => c.StateKey, "app.menu")
            .Add(c => c.RailChanged, value => rail = value).Add(c => c.OpenChanged, value => open = value));
        await cut.InvokeAsync(() => cut.Instance.SetCompactStateAsync(false));

        await cut.InvokeAsync(() => cut.Instance.RestoreStateAsync(true, true));
        Assert.True(rail);
        Assert.True(open);
        Assert.Contains("sui-drawer--rail", cut.Find("aside.sui-drawer").ClassList);
    }

    [Fact]
    public void Drawer_StateKey_LoadsTheModuleEvenForAPermanentDrawer()
    {
        var module = JSInterop.SetupSuiModule("Components/Layout/SUIDrawer.razor.js");
        module.Mode = JSRuntimeMode.Loose;

        Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.StateKey, "app.menu"));

        var initialize = Assert.Single(module.Invocations["initialize"]);
        Assert.Equal("app.menu", initialize.Arguments[^1]);
    }

    [Fact]
    public void Drawer_WithoutStateKey_APermanentDrawerNeedsNoBrowser()
    {
        Render<SUIDrawer>(p => p.Add(c => c.Open, true));

        Assert.DoesNotContain(JSInterop.Invocations, invocation => invocation.Identifier == "import");
    }

    [Fact]
    public async Task Drawer_CloseFromBack_ClosesTheDrawer()
    {
        var open = true;
        var cut = Render<SUIDrawer>(p => p.Add(c => c.Open, true).Add(c => c.Variant, "temporary")
            .Add(c => c.CloseOnBack, true).Add(c => c.OpenChanged, value => open = value));

        await cut.InvokeAsync(cut.Instance.CloseFromBackAsync);

        Assert.False(open);
    }

    [Fact]
    public void RailFlyout_EscapeClosesAndTheTriggerControlsTheFlyout()
    {
        var cut = Render<SUINavGroup>(p => p.AddCascadingValue(SUIDrawer.RailModeCascadeName, true)
            .Add(c => c.Title, "Telefonia").AddChildContent("<a href=\"/ramais\">Ramais</a>"));

        var trigger = cut.Find("button.sui-rail-trigger");
        Assert.Equal(cut.Find(".sui-rail-flyout").Id, trigger.GetAttribute("aria-controls"));
        trigger.Click();
        Assert.False(cut.Find(".sui-rail-flyout").HasAttribute("hidden"));

        cut.Find(".sui-rail-group").KeyDown(new KeyboardEventArgs { Key = "Escape" });
        Assert.True(cut.Find(".sui-rail-flyout").HasAttribute("hidden"));
        Assert.Equal("false", cut.Find("button.sui-rail-trigger").GetAttribute("aria-expanded"));

        cut.Find(".sui-rail-group").KeyDown(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.False(cut.Find(".sui-rail-flyout").HasAttribute("hidden"));
    }

    [Fact]
    public void AppBar_HideOnScroll_AttachesTheWatcherOnlyWhenAsked()
    {
        var module = JSInterop.SetupSuiModule("Components/Layout/SUIAppBar.razor.js");
        module.Mode = JSRuntimeMode.Loose;

        var plain = Render<SUIAppBar>(p => p.AddChildContent("Central"));
        Assert.DoesNotContain("sui-appbar--hide-on-scroll", plain.Find("header").ClassList);
        Assert.Empty(module.Invocations["hideOnScroll"]);

        var cut = Render<SUIAppBar>(p => p.Add(c => c.HideOnScroll, true).AddChildContent("Central"));
        Assert.Contains("sui-appbar--hide-on-scroll", cut.Find("header").ClassList);
        Assert.Single(module.Invocations["hideOnScroll"]);
    }

    [Fact]
    public void Breadcrumbs_Items_RenderANavLandmarkWithTheLastEntryAsCurrentPage()
    {
        var cut = Render<SUIBreadcrumbs>(p => p.Add(c => c.Items, new[]
        {
            new SUIBreadcrumb("Início", "/", SUIIcons.Info),
            new SUIBreadcrumb("Telefonia", "/telefonia"),
            new SUIBreadcrumb("Filas", "/filas"),
        }));

        var nav = cut.Find("nav.sui-breadcrumbs");
        Assert.Equal("Navegação estrutural", nav.GetAttribute("aria-label"));
        Assert.Contains("sui-breadcrumbs--collapse", nav.ClassList);
        Assert.Equal(3, cut.FindAll("ol.sui-breadcrumbs__list > li.sui-breadcrumbs__item").Count);
        Assert.Equal(new[] { "/", "/telefonia" }, cut.FindAll("a.sui-breadcrumbs__link").Select(a => a.GetAttribute("href")));
        var current = cut.Find("[aria-current='page']");
        Assert.Equal("Filas", current.TextContent.Trim());
        Assert.Equal("true", cut.Find(".sui-breadcrumbs__icon").GetAttribute("aria-hidden"));
    }

    [Fact]
    public void BreadcrumbItems_AsChildContent_HonourCurrentAndDisabled()
    {
        var cut = Render<SUIBreadcrumbs>(p => p.Add(c => c.CollapseOnMobile, false).AddChildContent<SUIBreadcrumbItem>(item => item
            .Add(c => c.Text, "Contratos").Add(c => c.Href, "/contratos").Add(c => c.Disabled, true)));

        Assert.DoesNotContain("sui-breadcrumbs--collapse", cut.Find("nav").ClassList);
        Assert.Empty(cut.FindAll("a"));
        Assert.Null(cut.Find(".sui-breadcrumbs__text").GetAttribute("aria-current"));

        var current = Render<SUIBreadcrumbItem>(p => p.Add(c => c.Text, "Contrato 118").Add(c => c.Href, "/c/118").Add(c => c.Current, true));
        Assert.Empty(current.FindAll("a"));
        Assert.Equal("page", current.Find("span.sui-breadcrumbs__text--current").GetAttribute("aria-current"));
    }
}

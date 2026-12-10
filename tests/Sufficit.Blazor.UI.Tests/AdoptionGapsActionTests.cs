using Bunit;
using Microsoft.AspNetCore.Components.Web;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Gaps reported by the sufficit-blazor SUI adoption (checkpoint 4, part 2):
/// interactive and dense stat cards, plain and described buttons, the icon
/// size of an icon button and the menu panel width.
/// </summary>
public sealed class AdoptionGapsActionTests : BunitContext
{
    public AdoptionGapsActionTests() => JSInterop.Mode = JSRuntimeMode.Loose;

    [Fact]
    public void Stat_Dense_AddsTheCompactModifierAndStaysStatic()
    {
        var cut = Render<SUIStat>(p => p.Add(c => c.Value, "12").Add(c => c.Label, "Ativos").Add(c => c.Dense, true));

        var root = cut.Find("div.sui-stat");
        Assert.True(root.ClassList.Contains("sui-stat--dense"));
        Assert.False(root.ClassList.Contains("sui-stat--interactive"));
    }

    [Fact]
    public void Stat_OnClick_RendersAButtonWithPhrasingContentOnly()
    {
        var clicks = 0;
        var cut = Render<SUIStat>(p => p.Add(c => c.Value, "12").Add(c => c.Label, "Ativos").Add(c => c.Icon, "phone")
            .Add(c => c.OnClick, (MouseEventArgs _) => clicks++));

        var button = cut.Find("button.sui-stat");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.True(button.ClassList.Contains("sui-stat--interactive"));
        Assert.Equal("span", cut.Find(".sui-stat__copy").TagName.ToLowerInvariant());
        Assert.Equal("span", cut.Find(".sui-stat__value").TagName.ToLowerInvariant());
        Assert.Equal("span", cut.Find(".sui-stat__label").TagName.ToLowerInvariant());
        button.Click();
        Assert.Equal(1, clicks);
    }

    [Fact]
    public void Stat_Href_RendersALinkAndDisabledDropsTheHref()
    {
        var cut = Render<SUIStat>(p => p.Add(c => c.Value, "R$ 10").Add(c => c.Href, "/finance").Add(c => c.Target, "_blank"));
        var link = cut.Find("a.sui-stat");
        Assert.Equal("/finance", link.GetAttribute("href"));
        Assert.Equal("noopener noreferrer", link.GetAttribute("rel"));
        Assert.Null(link.GetAttribute("aria-disabled"));

        cut.Render(p => p.Add(c => c.Disabled, true));
        link = cut.Find("a.sui-stat");
        Assert.False(link.HasAttribute("href"));
        Assert.Equal("true", link.GetAttribute("aria-disabled"));
        Assert.True(link.ClassList.Contains("is-disabled"));
    }

    [Fact]
    public void Stat_DisabledButton_IgnoresClicks()
    {
        var clicks = 0;
        var cut = Render<SUIStat>(p => p.Add(c => c.Value, "1").Add(c => c.Disabled, true)
            .Add(c => c.OnClick, (MouseEventArgs _) => clicks++));

        Assert.True(cut.Find("button.sui-stat").HasAttribute("disabled"));
        Assert.Equal(0, clicks);
    }

    [Fact]
    public void Button_PlainFullWidthOnMobileAndDescription()
    {
        var cut = Render<SUIButton>(p => p.Add(c => c.Plain, true).Add(c => c.FullWidthOnMobile, true)
            .Add(c => c.Description, "Fluxo guiado").AddChildContent("Conectar"));

        var button = cut.Find("button.sui-btn");
        Assert.True(button.ClassList.Contains("sui-btn--plain"));
        Assert.True(button.ClassList.Contains("sui-btn--full-width-mobile"));
        Assert.True(button.ClassList.Contains("sui-btn--described"));
        Assert.Equal("Conectar", cut.Find(".sui-btn__title").TextContent);
        Assert.Equal("Fluxo guiado", cut.Find(".sui-btn__description").TextContent);
    }

    [Fact]
    public void Button_WithoutDescription_KeepsTheLabelMarkup()
    {
        var cut = Render<SUIButton>(p => p.Add(c => c.FullWidth, true).Add(c => c.FullWidthOnMobile, true).AddChildContent("Salvar"));

        Assert.Empty(cut.FindAll(".sui-btn__text"));
        Assert.False(cut.Find("button").ClassList.Contains("sui-btn--full-width-mobile"));
        Assert.Equal("Salvar", cut.Find(".sui-btn__label").TextContent.Trim());
    }

    [Fact]
    public void IconButton_IconSizeValue_IsIndependentOfTheButtonSize()
    {
        var cut = Render<SUIIconButton>(p => p.Add(c => c.Icon, "info").Add(c => c.Title, "Info")
            .Add(c => c.SizeValue, SUISize.Medium).Add(c => c.IconSizeValue, SUISize.Small));

        Assert.True(cut.Find("button").ClassList.Contains("sui-btn--medium"));
        Assert.True(cut.Find(".sui-icon").ClassList.Contains("sui-icon--small"));
    }

    [Fact]
    public void Menu_PanelWidth_TravelsAsACspSafeCustomProperty()
    {
        var cut = Render<SUIMenu>(p => p.Add(c => c.PanelWidth, "22rem"));
        Assert.Equal("--sui-menu-panel-width:22rem", cut.Find(".sui-menu__panel").GetAttribute("data-sui-style"));

        var unsafeWidth = Render<SUIMenu>(p => p.Add(c => c.PanelWidth, "url(x)"));
        Assert.Null(unsafeWidth.Find(".sui-menu__panel").GetAttribute("data-sui-style"));
    }
}

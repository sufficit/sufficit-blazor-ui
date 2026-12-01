using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// WCAG 2.5.3 (Label in Name): what assistive technology announces for a
/// control has to contain the text a sighted user reads on it. A default
/// <c>aria-label</c> replaces that text, so no component may ship one.
/// </summary>
public sealed class AccessibleNameTests
{
    [Fact]
    public void ActionableChip_IsNamedByItsVisibleText()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIChip>(parameters => parameters
            .Add(chip => chip.ChildContent, "Situação: Ativo")
            .Add(chip => chip.OnClick, () => { }));

        var action = cut.Find(".sui-chip__action");

        Assert.False(action.HasAttribute("aria-label"));
        Assert.False(action.HasAttribute("title"));
        Assert.Equal("Situação: Ativo", action.TextContent.Trim());
    }

    [Fact]
    public void ActionableChip_KeepsAnExplicitLabel()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIChip>(parameters => parameters
            .Add(chip => chip.ChildContent, "Situação: Ativo")
            .Add(chip => chip.ActionLabel, "Editar filtro Situação: Ativo")
            .Add(chip => chip.OnClick, () => { }));

        Assert.Equal("Editar filtro Situação: Ativo", cut.Find(".sui-chip__action").GetAttribute("aria-label"));
    }

    [Fact]
    public void LoadingButtonLink_ToAnotherContext_IsIsolatedFromTheOpener()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUILoadingButton>(parameters => parameters
            .Add(button => button.Href, "https://example.test/")
            .Add(button => button.Target, "_blank")
            .AddChildContent("Abrir"));

        Assert.Equal("noopener noreferrer", cut.Find("a").GetAttribute("rel"));
    }

    [Fact]
    public void LoadingButtonLink_Disabled_HasNoDestination()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUILoadingButton>(parameters => parameters
            .Add(button => button.Href, "https://example.test/")
            .Add(button => button.Disabled, true)
            .AddChildContent("Abrir"));

        var anchor = cut.Find("a");
        Assert.False(anchor.HasAttribute("href"));
        Assert.Equal("link", anchor.GetAttribute("role"));
        Assert.Equal("true", anchor.GetAttribute("aria-disabled"));
    }

    [Fact]
    public void DateField_WithLabel_IsNamedByLabelAndSelectedDate()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUIDateField>(parameters => parameters
            .Add(field => field.Id, "due")
            .Add(field => field.Label, "Vencimento")
            .Add(field => field.Culture, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))
            .Add(field => field.Value, new DateOnly(2026, 12, 1)));

        var trigger = cut.Find("button.sui-date-field__trigger");
        var ids = trigger.GetAttribute("aria-labelledby")!.Split(' ');

        Assert.Equal(2, ids.Length);
        Assert.Equal("Vencimento", cut.Find("#" + ids[0]).TextContent.Trim());
        Assert.Equal("01/12/2026", cut.Find("#" + ids[1]).TextContent.Trim());
        Assert.False(trigger.HasAttribute("aria-label"));
    }

    [Fact]
    public void DateField_WithoutLabel_CarriesTheSelectedDateInItsName()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUIDateField>(parameters => parameters
            .Add(field => field.AriaLabel, "Vencimento")
            .Add(field => field.Culture, System.Globalization.CultureInfo.GetCultureInfo("pt-BR"))
            .Add(field => field.Value, new DateOnly(2026, 12, 1)));

        Assert.Equal("Vencimento: 01/12/2026",
            cut.Find("button.sui-date-field__trigger").GetAttribute("aria-label"));
    }

    [Fact]
    public void SlidingTabs_OnlyCollapseTheLabelOfTabsThatHaveAnIcon()
    {
        var css = File.ReadAllText(Path.Combine(
            RepositoryLayout.Src, "Components", "Navigation", "SUISlidingTabs.razor.css"));

        Assert.Contains(".sui-sliding-tab--icon .sui-sliding-tab__label { display: none; }", css, StringComparison.Ordinal);
        Assert.DoesNotMatch(@"(?m)^\s*\.sui-sliding-tab__label\s*\{\s*display:\s*none", css);
    }

    [Fact]
    public void SlidingTabs_MarkOnlyTabsWithAnIcon()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUISlidingTabs>(parameters => parameters
            .AddChildContent<SUISlidingTabPanel>(panel => panel.Add(p => p.Text, "Resumo").Add(p => p.Icon, "clock"))
            .AddChildContent<SUISlidingTabPanel>(panel => panel.Add(p => p.Text, "Histórico")));

        var tabs = cut.FindAll("[role=tab]");

        Assert.Contains("sui-sliding-tab--icon", tabs[0].ClassList);
        Assert.DoesNotContain("sui-sliding-tab--icon", tabs[1].ClassList);
    }
}

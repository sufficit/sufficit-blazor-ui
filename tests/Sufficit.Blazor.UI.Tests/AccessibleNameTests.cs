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
}

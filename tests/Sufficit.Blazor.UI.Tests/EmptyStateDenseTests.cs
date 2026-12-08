using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>The dense empty state is the inline line used inside cards; the default stays the block.</summary>
public sealed class EmptyStateDenseTests
{
    [Fact]
    public void Dense_AddsTheModifierAndShrinksTheIcon()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIEmptyState>(parameters => parameters
            .Add(component => component.Dense, true)
            .Add(component => component.Icon, "inbox")
            .Add(component => component.ToneValue, SUITone.Info)
            .Add(component => component.Description, "Nenhuma mensagem coletada ainda."));

        var root = cut.Find("div.sui-empty");
        Assert.True(root.ClassList.Contains("sui-empty--dense"));
        Assert.True(root.ClassList.Contains("sui-empty--info"));
        Assert.Equal("18", cut.Find(".sui-empty__icon svg").GetAttribute("width"));
        Assert.Equal("Nenhuma mensagem coletada ainda.", cut.Find(".sui-empty__description").TextContent);
    }

    [Fact]
    public void Default_KeepsTheCentredBlock()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIEmptyState>(parameters => parameters
            .Add(component => component.Title, "Nada aqui"));

        Assert.False(cut.Find("div.sui-empty").ClassList.Contains("sui-empty--dense"));
    }
}

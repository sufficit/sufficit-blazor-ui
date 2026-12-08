using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// A labelled skeleton replaces a visible "Carregando…" paragraph, so it must still tell
/// assistive technology what is loading; without a label it stays decorative.
/// </summary>
public sealed class SkeletonLoaderLabelTests
{
    [Fact]
    public void Label_MakesTheLoaderABusyStatusWithHiddenText()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUISkeletonLoader>(parameters => parameters
            .Add(component => component.Type, SUISkeletonType.Table)
            .Add(component => component.Label, "Carregando canais…"));

        var root = cut.Find("div.sui-skeleton-loader");
        Assert.Equal("status", root.GetAttribute("role"));
        Assert.Equal("true", root.GetAttribute("aria-busy"));
        Assert.Equal("Carregando canais…", cut.Find(".sui-sr-only").TextContent);
    }

    [Fact]
    public void WithoutLabel_TheLoaderStaysDecorative()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUISkeletonLoader>();

        var root = cut.Find("div.sui-skeleton-loader");
        Assert.False(root.HasAttribute("role"));
        Assert.False(root.HasAttribute("aria-busy"));
        Assert.Empty(cut.FindAll(".sui-sr-only"));
    }
}

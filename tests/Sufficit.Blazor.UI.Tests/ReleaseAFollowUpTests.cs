using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>Follow-ups found while retiring sufficit-blazor's wrappers.</summary>
public sealed class ReleaseAFollowUpTests
{
    [Fact]
    public void PageHeader_OnBackRunsTheCallbackAndCanBeDisabled()
    {
        using var context = new BunitContext();
        var clicked = false;
        var cut = context.Render<SUIPageHeader>(p => p.Add(x => x.Title, "Editor")
            .Add(x => x.OnBack, () => clicked = true).Add(x => x.BackHref, "/ignored"));
        var back = cut.Find(".sui-page-header__back");
        Assert.False(back.HasAttribute("href"));
        back.Click();
        Assert.True(clicked);

        var disabled = context.Render<SUIPageHeader>(p => p.Add(x => x.Title, "Editor")
            .Add(x => x.BackHref, "/list").Add(x => x.BackDisabled, true));
        Assert.True(disabled.Find(".sui-page-header__back").HasAttribute("disabled")
            || disabled.Find(".sui-page-header__back").GetAttribute("aria-disabled") == "true");
    }

    [Fact]
    public void DialogBody_GapAddsTheStackModifier()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIDialogBody>(p => p.Add(x => x.Gap, 3).AddChildContent("x"));
        var body = cut.Find(".sui-dialog__body");
        Assert.True(body.ClassList.Contains("sui-dialog__body--gap"));
        Assert.Equal("--sui-dialog-body-gap:var(--sui-space-3)", body.GetAttribute("data-sui-style"));
        Assert.False(context.Render<SUIDialogBody>().Find(".sui-dialog__body").ClassList.Contains("sui-dialog__body--gap"));
    }
}

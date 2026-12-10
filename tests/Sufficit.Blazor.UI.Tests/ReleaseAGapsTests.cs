using Bunit;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Pieces sufficit-blazor needed to retire its own wrappers: configurable confirmation,
/// dialog parts, header status/back, section avatar/header content, captioned spinner and a
/// pending-changes bar that can hold a field and show a save in progress.
/// </summary>
public sealed class ReleaseAGapsTests
{
    [Fact]
    public void ConfirmDialog_UsesDescriptionTextsAndColor()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIConfirmDialog>(p => p
            .Add(x => x.Message, "Excluir nota?").Add(x => x.Description, "Não pode ser desfeito.")
            .Add(x => x.ConfirmText, "Excluir").Add(x => x.CancelText, "Voltar").Add(x => x.ConfirmColor, SUIColor.Primary));
        Assert.Equal("Não pode ser desfeito.", cut.Find(".sui-dialog__description").TextContent);
        var buttons = cut.FindAll(".sui-dialog__actions button");
        Assert.Equal("Voltar", buttons[0].TextContent.Trim());
        Assert.Equal("Excluir", buttons[1].TextContent.Trim());
        Assert.Contains("sui-btn--color-primary", buttons[1].ClassName);
    }

    [Fact]
    public void DialogParts_RenderTheHostClasses()
    {
        using var context = new BunitContext();
        Assert.NotNull(context.Render<SUIDialogBody>(p => p.AddChildContent("x")).Find("div.sui-dialog__body"));
        Assert.NotNull(context.Render<SUIDialogActions>(p => p.AddChildContent("x")).Find("div.sui-dialog__actions"));
    }

    [Fact]
    public void PageHeader_ShowsStatusAndBack()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIPageHeader>(p => p.Add(x => x.Title, "Cliente")
            .Add(x => x.BackHref, "/customers").Add(x => x.Status, "<b>Ativo</b>"));
        Assert.Equal("/customers", cut.Find(".sui-page-header__back").GetAttribute("href"));
        Assert.Equal("Ativo", cut.Find(".sui-page-header__status").TextContent.Trim());
        Assert.Equal("Cliente", cut.Find(".sui-page-header__title-row h1").TextContent);
    }

    [Fact]
    public void Section_ForwardsAvatarAndHeaderContent()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUISection>(p => p.Add(x => x.Title, "Ramal")
            .Add(x => x.AvatarContent, "<i>A</i>").Add(x => x.HeaderContent, "<em>online</em>"));
        Assert.Equal("A", cut.Find(".sui-card__header-avatar").TextContent);
        Assert.Equal("online", cut.Find(".sui-card__header-copy em").TextContent);
    }

    [Fact]
    public void ProgressCircular_CaptionIsAVisibleStatus()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressCircular>(p => p.Add(x => x.Indeterminate, true).Add(x => x.Caption, "Carregando…"));
        Assert.Equal("status", cut.Find(".sui-progress-circular-captioned").GetAttribute("role"));
        Assert.Equal("Carregando…", cut.Find(".sui-progress-circular__caption").TextContent);
        var plain = context.Render<SUIProgressCircular>(p => p.Add(x => x.Indeterminate, true));
        Assert.Empty(plain.FindAll(".sui-progress-circular-captioned"));
    }

    [Fact]
    public void PendingChangesBar_HoldsContentAndShowsSaving()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIPendingChangesBar>(p => p
            .Add(x => x.OnSave, () => { }).Add(x => x.OnCancel, () => { })
            .Add(x => x.Saving, true).AddChildContent("<input id=reason />"));
        Assert.NotNull(cut.Find(".sui-pending-changes-bar__content #reason"));
        var buttons = cut.FindAll(".sui-pending-changes-bar__actions button");
        Assert.All(buttons, b => Assert.True(b.HasAttribute("disabled")));
        Assert.Contains("Salvando", buttons[^1].TextContent);

        var saveOnly = context.Render<SUIPendingChangesBar>(p => p
            .Add(x => x.OnSave, () => { }).Add(x => x.OnCancel, () => { }).Add(x => x.SaveDisabled, true));
        var b2 = saveOnly.FindAll(".sui-pending-changes-bar__actions button");
        Assert.False(b2[0].HasAttribute("disabled"));
        Assert.True(b2[^1].HasAttribute("disabled"));
    }
}

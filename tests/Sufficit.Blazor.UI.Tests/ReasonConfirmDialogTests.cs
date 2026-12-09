using Bunit;
using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// The reason confirmation never completes without a reason: confirm stays disabled until the
/// field has text, completes with the trimmed reason, and cancel completes with null.
/// </summary>
public sealed class ReasonConfirmDialogTests
{
    [Fact]
    public async Task Confirm_RequiresAReasonAndCompletesWithItTrimmed()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var reference = new SUIDialogReference();
        var cut = Render(context, reference);

        var confirm = cut.FindAll(".sui-dialog__actions button")[1];
        Assert.True(confirm.HasAttribute("disabled"));

        cut.Find("input").Input("  troca de plano  ");
        cut.FindAll(".sui-dialog__actions button")[1].Click();

        Assert.Equal("troca de plano", await reference.Result);
        Assert.Equal("Pausar", cut.FindAll(".sui-dialog__actions button")[1].TextContent.Trim());
        Assert.Contains("Novas chamadas aguardam", cut.Find(".sui-alert").TextContent);
    }

    [Fact]
    public async Task Cancel_CompletesWithNull()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var reference = new SUIDialogReference();
        var cut = Render(context, reference);

        cut.FindAll(".sui-dialog__actions button")[0].Click();

        Assert.Null(await reference.Result);
    }

    private static IRenderedComponent<SUIReasonConfirmDialog> Render(BunitContext context, SUIDialogReference reference)
        => context.Render<SUIReasonConfirmDialog>(parameters => parameters
            .AddCascadingValue(reference)
            .Add(component => component.Consequence, "Novas chamadas aguardam até a fila ser retomada.")
            .Add(component => component.ConfirmText, "Pausar")
            .Add(component => component.ConfirmColor, SUIColor.Error));
}

using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Sufficit.Blazor.UI.Components;
using Sufficit.Blazor.UI.Services;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Texts the library writes with no parameter in between come from one
/// registered <see cref="SUITexts"/>, so an application in another language
/// can replace them. Portuguese stays the default with or without registration.
/// </summary>
public sealed class BuiltInTextsTests
{
    [Fact]
    public void WithoutRegistration_ComponentsSpeakPortuguese()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIAlert>(parameters => parameters
            .Add(alert => alert.ShowCloseIcon, true)
            .AddChildContent("Aviso"));

        Assert.Equal("Fechar", cut.Find(".sui-alert__close").GetAttribute("aria-label"));
    }

    [Fact]
    public void RegisteredTexts_ReplaceTheBuiltInOnes()
    {
        using var context = new BunitContext();
        context.Services.AddSufficitUI(options => options.Texts = SUITexts.English);

        var alert = context.Render<SUIAlert>(parameters => parameters
            .Add(component => component.ShowCloseIcon, true)
            .AddChildContent("Notice"));
        var confirm = context.Render<SUIConfirmDialog>(parameters => parameters
            .Add(component => component.Message, "Sure?"));

        Assert.Equal("Close", alert.Find(".sui-alert__close").GetAttribute("aria-label"));
        Assert.Equal(new[] { "Cancel", "Confirm" },
            confirm.FindAll("button").Select(button => button.TextContent.Trim()).ToArray());
    }

    [Fact]
    public void ACopy_ChangesOneTextAndKeepsTheRest()
    {
        var texts = SUITexts.Portuguese with { Confirm = "Excluir" };

        Assert.Equal("Excluir", texts.Confirm);
        Assert.Equal("Cancelar", texts.Cancel);
    }

    [Theory]
    [InlineData("src/Components/Feedback/SUISnackbarHost.razor")]
    [InlineData("src/Components/Feedback/SUIAlert.razor")]
    [InlineData("src/Components/Overlays/SUIConfirmDialog.razor")]
    public void Markup_HasNoHardCodedBuiltInText(string component)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryLayout.Root, component));

        Assert.DoesNotContain("aria-label=\"Fechar\"", source, StringComparison.Ordinal);
        Assert.DoesNotContain(">Cancelar<", source, StringComparison.Ordinal);
        Assert.DoesNotContain(">Confirmar<", source, StringComparison.Ordinal);
    }
}

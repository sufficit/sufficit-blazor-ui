using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class SUIProgressStepsReleaseBTests
{
    [Fact]
    public void ShowsStepIconsAndCaptions()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressSteps>(parameters => parameters
            .Add(component => component.Steps, ["Dados", "Membros", "Revisão"])
            .Add(component => component.ActiveIndex, 1)
            .Add(component => component.Icons, ["tune", "group", null])
            .Add(component => component.Captions, ["Feito", null]));

        var items = cut.FindAll("li");
        Assert.NotNull(items[0].QuerySelector("svg"));           // completed: check
        Assert.NotNull(items[1].QuerySelector(".sui-avatar svg")); // icon instead of number
        Assert.Equal("3", items[2].QuerySelector(".sui-avatar")!.TextContent.Trim());
        Assert.Equal("Feito", items[0].QuerySelector(".sui-progress-steps__caption")!.TextContent);
        Assert.Null(items[1].QuerySelector(".sui-progress-steps__caption"));
    }

    [Fact]
    public void ReadOnlyRendersStaticMilestonesWithoutButtons()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressSteps>(parameters => parameters
            .Add(component => component.Steps, ["Pedido", "Envio", "Entrega"])
            .Add(component => component.ActiveIndex, 1)
            .Add(component => component.ReadOnly, true)
            .Add(component => component.ActiveIndexChanged, _ => { }));

        Assert.Empty(cut.FindAll("button"));
        var current = cut.Find("[aria-current=step]");
        Assert.Contains("Envio", current.GetAttribute("aria-label"), StringComparison.Ordinal);
        Assert.Contains("sui-progress-steps__step--static", current.ClassName, StringComparison.Ordinal);
    }

    [Fact]
    public void DisabledBlocksEverySelection()
    {
        using var context = new BunitContext();
        var selected = -1;
        var cut = context.Render<SUIProgressSteps>(parameters => parameters
            .Add(component => component.Steps, ["A", "B"])
            .Add(component => component.ActiveIndex, 1)
            .Add(component => component.Disabled, true)
            .Add(component => component.ActiveIndexChanged, index => selected = index));

        Assert.All(cut.FindAll("button"), button => Assert.True(button.HasAttribute("disabled")));
        Assert.Equal(-1, selected);
    }

    [Fact]
    public void FreeOrderEditorsDoNotMarkEarlierStepsCompleted()
    {
        using var context = new BunitContext();
        var cut = context.Render<SUIProgressSteps>(parameters => parameters
            .Add(component => component.Steps, ["A", "B", "C"])
            .Add(component => component.ActiveIndex, 2)
            .Add(component => component.MarkCompleted, false)
            .Add(component => component.ActiveIndexChanged, _ => { }));

        Assert.Empty(cut.FindAll(".is-completed"));
        Assert.Contains("não iniciada", cut.FindAll("button")[0].GetAttribute("aria-label"), StringComparison.Ordinal);
    }
}

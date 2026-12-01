using Bunit;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Regressions for the component defects found by the 2026-12-01 evaluation.
/// </summary>
public sealed class EvaluationCorrectnessTests
{
    [Fact]
    public void Select_ShowsTheItemWhoseTextValueMatchesATypedModel()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUISelect<int>>(parameters => parameters
            .Add(select => select.Placeholder, "Escolha")
            .Add(select => select.Value, 2)
            .AddChildContent<SUISelectItem>(item => item.Add(x => x.Value, "1").AddChildContent("Um"))
            .AddChildContent<SUISelectItem>(item => item.Add(x => x.Value, "2").AddChildContent("Dois")));

        Assert.Equal("Dois", cut.Find(".sui-select__value").TextContent.Trim());
    }

    [Fact]
    public void TextField_NullableNumber_IsClearedByAnEmptiedBox()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        int? value = 7;
        var cut = context.Render<SUITextField<int?>>(parameters => parameters
            .Add(field => field.InputType, "number")
            .Add(field => field.Value, value)
            .Add(field => field.ValueChanged, changed => value = changed));

        cut.Find("input").Change(string.Empty);

        Assert.Null(value);
        Assert.Empty(cut.FindAll(".sui-field__error"));
    }

    [Fact]
    public void TextField_RequiredNumber_StillRejectsAnEmptiedBox()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var value = 7;
        var cut = context.Render<SUITextField<int>>(parameters => parameters
            .Add(field => field.InputType, "number")
            .Add(field => field.Value, value)
            .Add(field => field.ValueChanged, changed => value = changed));

        cut.Find("input").Change(string.Empty);

        Assert.Equal(7, value);
    }

    [Fact]
    public void DataTable_PageBeyondTheEnd_ShowsTheLastPageLikeItsPager()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<SUIDataTable<string>>(parameters => parameters
            .Add(table => table.Items, ["a", "b", "c", "d", "e"])
            .Add(table => table.ShowPagination, true)
            .Add(table => table.PageSize, 2)
            .Add(table => table.PageIndex, 9)
            .Add(table => table.RowTemplate, text => builder =>
            {
                builder.OpenElement(0, "td");
                builder.AddAttribute(1, "data-row", text);
                builder.AddContent(2, text);
                builder.CloseElement();
            }));

        var rows = cut.FindAll("[data-row]").Select(cell => cell.GetAttribute("data-row")!).ToArray();

        Assert.Equal(new[] { "e" }, rows);
    }

    [Fact]
    public void Autocomplete_AbandonedText_GoesBackToTheBoundValueOnFocusOut()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var value = "Ana";
        var cut = context.Render<SUIAutocomplete<string>>(parameters => parameters
            .Add(field => field.Value, value)
            .Add(field => field.ValueChanged, changed => value = changed)
            .Add(field => field.SearchFunc, _ => Task.FromResult<IEnumerable<string>>(["Ana", "Bruno"])));

        var input = cut.Find("input[role=combobox]");
        input.Input("Bru");
        Assert.Equal("Bru", cut.Find("input[role=combobox]").GetAttribute("value"));

        cut.Find(".sui-autocomplete").TriggerEvent("onfocusout", new Microsoft.AspNetCore.Components.Web.FocusEventArgs());

        cut.WaitForAssertion(() => Assert.Equal("Ana", cut.Find("input[role=combobox]").GetAttribute("value")));
        Assert.Equal("Ana", value);
    }
}

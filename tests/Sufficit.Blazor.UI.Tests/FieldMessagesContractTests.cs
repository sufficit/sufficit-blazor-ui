using Bunit;
using Microsoft.AspNetCore.Components;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// The helper, warning and error under a field come from one shared fragment,
/// so every field announces its validation message the same way. Before, only
/// the checkbox, the switch and the file upload marked the error as a live
/// region.
/// </summary>
public sealed class FieldMessagesContractTests
{
    public static TheoryData<Type> Fields() => new()
    {
        typeof(SUITextField<string>), typeof(SUINumericField<int>), typeof(SUISelect<string>),
        typeof(SUIAutocomplete<string>), typeof(SUIDateField), typeof(SUICheckbox), typeof(SUISwitch),
    };

    [Theory]
    [MemberData(nameof(Fields))]
    public void Error_IsALiveRegionLinkedToTheControl(Type field)
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render(builder =>
        {
            builder.OpenComponent(0, field);
            builder.AddAttribute(1, "ErrorText", "Valor obrigatório.");
            builder.AddAttribute(2, "HelperText", "Dica do campo.");
            builder.CloseComponent();
        });

        var error = cut.Find(".sui-field__error");

        Assert.Equal("alert", error.GetAttribute("role"));
        Assert.Equal("Valor obrigatório.", error.TextContent.Trim());
        Assert.False(string.IsNullOrWhiteSpace(error.Id));
        Assert.Contains(cut.FindAll("[aria-errormessage]"), control => control.GetAttribute("aria-errormessage") == error.Id);
        Assert.Equal("Dica do campo.", cut.Find(".sui-field__helper").TextContent.Trim());
    }

    [Theory]
    [InlineData("SUITextField.razor")]
    [InlineData("SUINumericField.razor")]
    [InlineData("SUISelect.razor")]
    [InlineData("SUIAutocomplete.razor")]
    [InlineData("SUIDateField.razor")]
    public void FieldFamily_UsesTheSharedMessagesFragment(string file)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryLayout.Src, "Components", "Forms", file));

        Assert.Contains("SUIFieldParts.Messages(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("class=\"sui-field__error", source, StringComparison.Ordinal);
    }
}

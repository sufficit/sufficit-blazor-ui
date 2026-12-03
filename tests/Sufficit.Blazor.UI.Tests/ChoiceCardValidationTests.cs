using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

public sealed class ChoiceCardValidationTests
{
    [Fact]
    public void NamedRadiosReferenceOneFieldError()
    {
        using var context = new BunitContext();
        string selected = "";
        var edit = new EditContext(new object());
        var messages = new ValidationMessageStore(edit);
        messages.Add(FieldIdentifier.Create(() => selected), "Choose an option");
        var cut = context.Render<CascadingValue<EditContext>>(p => p.Add(x => x.Value, edit)
            .AddChildContent<SUIChoiceCard<string>>(c => c.Add(x => x.Name, "option")
                .Add(x => x.Value, "a").Add(x => x.Title, "A").Add(x => x.SelectedValueExpression, () => selected))
            .AddChildContent<SUIChoiceCard<string>>(c => c.Add(x => x.Name, "option")
                .Add(x => x.Value, "b").Add(x => x.Title, "B").Add(x => x.SelectedValueExpression, () => selected)));
        var error = Assert.Single(cut.FindAll("[role=alert]"));
        var radios = cut.FindAll("input[aria-invalid=true]");
        Assert.Equal(2, radios.Count);
        Assert.All(radios, radio => Assert.Equal(error.Id, radio.GetAttribute("aria-describedby")));
    }
}

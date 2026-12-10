using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;
using Sufficit.Blazor.UI.Components;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Renders <see cref="Content"/> while <see cref="Show"/> is true, inside the rail
/// cascade of <see cref="SUIDrawer"/> when <see cref="Rail"/> is set, so a test can
/// remove a component between its first render and the end of its async setup.
/// </summary>
internal sealed class ToggleHost : ComponentBase
{
    [Parameter] public bool Show { get; set; } = true;
    [Parameter] public bool Rail { get; set; }
    [Parameter] public RenderFragment? Content { get; set; }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenComponent<CascadingValue<bool>>(0);
        builder.AddAttribute(1, "Name", SUIDrawer.RailModeCascadeName);
        builder.AddAttribute(2, "Value", Rail);
        builder.AddAttribute(3, "ChildContent", (RenderFragment)(inner =>
        {
            if (Show)
                inner.AddContent(0, Content);
        }));
        builder.CloseComponent();
    }
}

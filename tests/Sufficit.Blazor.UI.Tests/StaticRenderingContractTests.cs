namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Under static server rendering a click never produces a re-render, so a
/// control whose look depends on a class written by the component stays
/// frozen. Native state selectors keep it honest in every render mode.
/// </summary>
public sealed class StaticRenderingContractTests
{
    [Fact]
    public void Switch_ThumbFollowsTheNativeCheckedState()
    {
        var css = RepositoryLayout.ReadStyles("sui-shared-switch.css");

        Assert.Contains(".sui-switch__input:checked + .sui-switch__track::after", css, StringComparison.Ordinal);
        Assert.Contains(".sui-switch__input:checked + .sui-switch__track {", css, StringComparison.Ordinal);
    }
}

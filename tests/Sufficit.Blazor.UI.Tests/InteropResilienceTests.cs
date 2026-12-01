using System.Text.RegularExpressions;

namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// Blazor can remove the render tree before a queued browser call arrives, so
/// a module entry point may receive a null element. Dereferencing it raises a
/// script error inside <c>OnAfterRenderAsync</c>, and an unhandled exception
/// there ends the whole circuit.
/// </summary>
public sealed class InteropResilienceTests
{
    public static TheoryData<string, string> ElementEntryPoints() => new()
    {
        { "Components/Navigation/SUISlidingTabs.razor.js", "initialize" },
        { "Components/DataDisplay/SUITable.razor.js", "initialize" },
        { "Components/Layout/SUIDrawer.razor.js", "initialize" },
        { "Components/Forms/SUINumericField.razor.js", "configure" },
        { "Components/Navigation/SUITabs.razor.js", "initialize" },
    };

    [Theory]
    [MemberData(nameof(ElementEntryPoints))]
    public void ModuleEntryPoint_ChecksItsElementBeforeUsingIt(string module, string function)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryLayout.Src, module));
        var body = Regex.Match(source, $@"export function {function}\((\w+)[^)]*\)\s*\{{(?<head>[\s\S]{{0,400}})");

        Assert.True(body.Success, $"{module} does not export {function}.");
        var element = body.Groups[1].Value;
        Assert.Matches($@"if\s*\(\s*!\(\s*{element}\s+instanceof\s+HTMLElement\s*\)", body.Groups["head"].Value);
    }

    [Theory]
    [InlineData("Components/Overlays/SUITooltip.razor")]
    [InlineData("Components/Overlays/SUIDialogHost.razor.cs")]
    [InlineData("Components/Layout/SUIDrawer.razor.cs")]
    [InlineData("Components/Navigation/SUISlidingTabs.razor")]
    [InlineData("Components/DataDisplay/SUITable.razor.cs")]
    public void LifecycleInterop_ToleratesABrowserThatIsGone(string component)
    {
        var source = File.ReadAllText(Path.Combine(RepositoryLayout.Src, component));
        var start = source.IndexOf("OnAfterRenderAsync", StringComparison.Ordinal);

        Assert.True(start >= 0);
        Assert.Contains("SUIInterop.IsBrowserGone", source[start..], StringComparison.Ordinal);
    }

    [Fact]
    public void Tooltip_IsDismissableAndHoverable()
    {
        var module = File.ReadAllText(Path.Combine(
            RepositoryLayout.Src, "Components", "Overlays", "SUITooltip.razor.js"));
        var css = RepositoryLayout.ReadStyles("sui-portals.css");

        Assert.Contains("event.key === 'Escape'", module, StringComparison.Ordinal);
        Assert.Contains("tooltipElement.addEventListener('pointerenter'", module, StringComparison.Ordinal);
        Assert.Matches(@"\.sui-tooltip\.is-visible\s*\{[^}]*pointer-events:\s*auto", css);
    }
}

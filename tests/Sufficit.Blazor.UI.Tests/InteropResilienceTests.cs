using Bunit;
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
        Assert.Matches(@"SUIInterop\.Is(BrowserGone|Teardown)", source[start..]);
    }

    /// <summary>
    /// Every component that imports a browser module keeps a disposed flag it
    /// checks after its awaits and filters lifecycle failures through
    /// SUIInterop (or swallows them all, for courtesy-only scripts), so a
    /// component removed mid-setup never ends the circuit. Behaviour is covered
    /// by <see cref="DisposeSafeInteropTests"/>; this keeps new components honest.
    /// </summary>
    [Fact]
    public void EveryModuleImporter_IsDisposeSafe()
    {
        var offenders = RepositoryLayout.Files(Path.Combine(RepositoryLayout.Src, "Components"), "*.razor", "*.cs")
            .Where(file => File.ReadAllText(file).Contains("\"import\"", StringComparison.Ordinal))
            .Select(file => (file, source: string.Concat(Directory
                .GetFiles(Path.GetDirectoryName(file)!, Path.GetFileName(file).Split('.')[0] + ".*")
                .Where(part => part.EndsWith(".cs", StringComparison.Ordinal) || part.EndsWith(".razor", StringComparison.Ordinal))
                .Select(File.ReadAllText))))
            .Where(entry => !entry.source.Contains("_disposed", StringComparison.Ordinal)
                || !(entry.source.Contains("SUIInterop.IsTeardown", StringComparison.Ordinal)
                    || entry.source.Contains("catch (Exception)", StringComparison.Ordinal)))
            .Select(entry => RepositoryLayout.Relative(entry.file))
            .ToArray();

        Assert.True(offenders.Length == 0,
            "Guard the module import with a disposed flag and SUIInterop.IsTeardown:\n" + string.Join("\n", offenders));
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

    /// <summary>
    /// A fixed module address lets a browser keep an old copy after an
    /// upgrade; the new component then calls a function that copy does not
    /// have. Every import goes through the versioned address.
    /// </summary>
    [Fact]
    public void EveryModuleImport_CarriesTheLibraryVersion()
    {
        var offenders = RepositoryLayout.Files(Path.Combine(RepositoryLayout.Src, "Components"), "*.razor", "*.cs")
            .Where(file => File.ReadAllText(file).Contains("\"import\"", StringComparison.Ordinal))
            .Where(file => Regex.IsMatch(File.ReadAllText(file), "\"import\"\\s*,\\s*\"\\./_content"))
            .Select(RepositoryLayout.Relative)
            .ToArray();

        Assert.True(offenders.Length == 0,
            "Import the module through SUIInterop.Module(...):\n" + string.Join("\n", offenders));
    }

    [Fact]
    public void DateField_SurvivesAModuleWithoutLocalToday()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var module = context.JSInterop.SetupSuiModule("Components/Forms/SUIDateField.razor.js");
        module.Mode = JSRuntimeMode.Loose;
        module.Setup<string?>("localToday").SetException(new Microsoft.JSInterop.JSException("localToday is not a function"));

        var field = context.Render<Sufficit.Blazor.UI.Components.SUIDateField>(parameters => parameters
            .Add(component => component.Label, "Vencimento"));

        Assert.NotNull(field.Find("button.sui-date-field__trigger"));
    }
}

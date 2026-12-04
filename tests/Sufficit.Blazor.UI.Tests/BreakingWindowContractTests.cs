using System.Text.RegularExpressions;

namespace Sufficit.Blazor.UI.Tests;

public sealed class BreakingWindowContractTests
{
    [Fact]
    public void SourceHasNoOutstandingObsoleteBridges()
    {
        var files = Directory.EnumerateFiles(RepositoryLayout.Src, "*", SearchOption.AllDirectories)
            .Where(path => Path.GetExtension(path) is ".cs" or ".razor")
            .Where(path => !path.Split(Path.DirectorySeparatorChar).Any(part => part is "obj" or "bin"));
        Assert.DoesNotContain(files, path => Regex.IsMatch(File.ReadAllText(path), @"\bObsolete\b"));
    }

    [Fact]
    public void GuidesRecordTheTypographyAndSelectContracts()
    {
        var guide = File.ReadAllText(Path.Combine(RepositoryLayout.Root, "docs", "DESIGN-TYPOGRAPHY-RAMP.md"));
        foreach (var component in new[] { "SUIDrawer", "SUIPagination", "SUIStat", "SUITableEmpty" })
            Assert.Contains(component, guide);
        Assert.Contains("preserves the Material family", guide);

        var compatibility = File.ReadAllText(Path.Combine(RepositoryLayout.Root, "docs", "ARCHITECTURE-RELEASE-VERSIONING-AND-TFM.md"));
        Assert.Contains("SUISelectItem.Value", compatibility);
    }
}

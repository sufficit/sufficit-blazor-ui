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
    public void TypographyPlanRecordsThePendingDecisions()
    {
        var plan = File.ReadAllText(Path.Combine(RepositoryLayout.Root, "docs", "PLAN-TYPOGRAPHY-DECISIONS.md"));
        foreach (var component in new[] { "SUIDrawer", "SUIPagination", "SUIStat", "SUITableEmpty" })
            Assert.Contains(component, plan);
        Assert.Contains("Material typography family remains supported", plan);
        Assert.Contains("SUISelectItem.Value", plan);
    }
}

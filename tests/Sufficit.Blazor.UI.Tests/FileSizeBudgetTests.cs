namespace Sufficit.Blazor.UI.Tests;

/// <summary>
/// File size budgets. A component that outgrows its budget is a component that
/// is doing more than one thing; the fix is to split it, not to raise the
/// number. Files listed in <see cref="Debt"/> are known offenders frozen at
/// their current size: they may shrink, never grow, and the entry must be
/// removed once the file drops back under the category budget.
/// </summary>
public sealed class FileSizeBudgetTests
{
    private const int RazorBudget = 250;
    private const int CSharpBudget = 400;
    private const int ComponentCssBudget = 200;
    private const int JsModuleBudget = 320;
    private const int TestFileBudget = 400;

    /// <summary>Path (repo-relative) to the frozen ceiling of a known offender.</summary>
    private static readonly Dictionary<string, int> Debt = new(StringComparer.Ordinal)
    {
        // Foundations retain the shared tokens and accessibility rules.
        ["src/styles/sui-foundations.css"] = 388,
    };

    public static TheoryData<string, int> BudgetedFiles()
    {
        var data = new TheoryData<string, int>();

        foreach (var file in RepositoryLayout.Files(RepositoryLayout.Src, "*.razor"))
            data.Add(RepositoryLayout.Relative(file), RazorBudget);

        foreach (var file in RepositoryLayout.Files(RepositoryLayout.Src, "*.cs"))
            data.Add(RepositoryLayout.Relative(file), CSharpBudget);

        // CSS line budgets apply to authored modules only. The generated
        // compatibility copies under src/wwwroot/styles are published assets,
        // not independent sources and must not be counted a second time.
        foreach (var file in RepositoryLayout.Files(RepositoryLayout.Styles, "*.css"))
            data.Add(RepositoryLayout.Relative(file), ComponentCssBudget);

        foreach (var file in RepositoryLayout.Files(RepositoryLayout.Src, "*.js"))
            data.Add(RepositoryLayout.Relative(file), JsModuleBudget);

        foreach (var file in RepositoryLayout.Files(Path.Combine(RepositoryLayout.Root, "tests"), "*.cs"))
            data.Add(RepositoryLayout.Relative(file), TestFileBudget);

        return data;
    }

    [Theory]
    [MemberData(nameof(BudgetedFiles))]
    public void File_StaysWithinItsLineBudget(string relativePath, int budget)
    {
        var effective = Debt.TryGetValue(relativePath, out var frozen) ? frozen : budget;
        var lines = File.ReadAllLines(Path.Combine(RepositoryLayout.Root, relativePath)).Length;

        Assert.True(lines <= effective,
            $"{relativePath} has {lines} lines, budget is {effective}. Split the file instead of raising the budget.");
    }

    [Fact]
    public void DebtEntries_StillPointAtRealOffenders()
    {
        var stale = new List<string>();

        foreach (var (relativePath, frozen) in Debt)
        {
            var absolute = Path.Combine(RepositoryLayout.Root, relativePath);
            if (!File.Exists(absolute))
            {
                stale.Add($"{relativePath}: file no longer exists, drop the debt entry");
                continue;
            }

            var lines = File.ReadAllLines(absolute).Length;
            if (lines > frozen)
                stale.Add($"{relativePath}: grew to {lines} lines, over its frozen ceiling of {frozen}");
        }

        Assert.True(stale.Count == 0, string.Join(Environment.NewLine, stale));
    }

    [Fact]
    public void GeneratedStylesheet_StaysWithinItsSizeBudget()
    {
        var bundle = Path.Combine(RepositoryLayout.WebRoot, "sufficit-ui.css");
        var bytes = new FileInfo(bundle).Length;

        // Headroom rule (see AssetBudgetTests): measured 59,213 B (2026-10-04)
        // after the F1 cascading density token — control heights and paddings
        // now derive from --sui-density-scale via calc(), the byte cost of six
        // var() indirections. 59,213 × 1.03 → 61,184.
        // 2026-10-28: SUISection ToneValue and header decision row, measured
        // 61,251 B → 63,232 (same ceiling as AssetBudgetTests).
        // 2026-11-17: opt-in chip wrapping, measured 63,741 B. Existing
        // measured×1.03/256 B rule → 65,792; compressed limits unchanged.
        // 2026-12-04: compact full-screen popups (dialogs and context menus open full screen on phones),
        // measured 66,637 B → same ceiling as AssetBudgetTests.BundleRawBudget (66,816).
        // 2026-12-09 (adoption gaps): measured 71,128 B → AssetBudgetTests.BundleRawBudget.
        // 2026-12-10 (release C): measured 74,034 B → AssetBudgetTests.BundleRawBudget.
        // 2026-12-10 (release C follow-up): rail pre-script width and FullScreenOnPhone,
        // measured 74,364 B → AssetBudgetTests.BundleRawBudget.
        // 2026-12-12: full-width app bar slot, measured 75,517 B.
        const int budget = 77_824;
        Assert.True(bytes <= budget,
            $"sufficit-ui.css is {bytes} bytes, budget is {budget}. See AssetBudgetTests for the compressed budgets.");
    }
}

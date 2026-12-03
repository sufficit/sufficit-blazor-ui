using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Globalization;
using System.Text.Json;

namespace Sufficit.Blazor.UI.BrowserTests;

[Parallelizable(ParallelScope.Self)]
public sealed partial class CatalogBrowserTests : PageTest
{
    private static string BaseUrl
        => Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180";

    [SetUp]
    public async Task OpenCatalogAsync()
    {
        await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-catalog-ready]")).ToBeVisibleAsync();
    }

    [Test]
    public async Task Catalog_HasNoSeriousOrCriticalAxeViolations()
        => await AssertNoBlockingAxeViolationsAsync("light");

    [Test]
    public async Task CatalogDarkTheme_HasNoSeriousOrCriticalAxeViolations()
    {
        await Page.SwitchToDarkThemeAsync();
        await Page.WaitForTimeoutAsync(400);
        await AssertNoBlockingAxeViolationsAsync("dark");
    }

    [Test]
    public async Task LegacyThemeDarkClass_ActivatesDarkFoundationTokens()
    {
        var values = await Page.EvaluateAsync<string[]>(
            """
            () => {
                document.documentElement.classList.add('theme-dark');
                const styles = getComputedStyle(document.documentElement);
                return [
                    styles.getPropertyValue('--sui-surface').trim(),
                    styles.colorScheme
                ];
            }
            """);

        Assert.That(values[0], Is.EqualTo("#0f172a"));
        Assert.That(values[1], Does.Contain("dark"));
    }

    [Test]
    public async Task BundledCss_LoadsFoundationsPortalsAndIsolatedComponents()
    {
        var cssResources = await Page.EvaluateAsync<string[]>(
            "performance.getEntriesByType('resource').map(entry => entry.name).filter(name => name.includes('.css'))");

        Assert.That(cssResources.Any(url => url.Contains("/sufficit-ui.css", StringComparison.Ordinal)), Is.True);
        Assert.That(cssResources.Any(url => url.Contains("/styles/sui-foundations.css", StringComparison.Ordinal)), Is.False);
        Assert.That(cssResources.Any(url => url.Contains("/styles/sui-portals.css", StringComparison.Ordinal)), Is.False);
        Assert.That(cssResources.Any(url => url.Contains("Sufficit.Blazor.UI.Catalog", StringComparison.Ordinal)
            && url.EndsWith(".styles.css", StringComparison.Ordinal)), Is.True);

        var styles = await Page.EvaluateAsync<string[]>(
            """
            () => {
                const read = (selector, property) =>
                    getComputedStyle(document.querySelector(selector)).getPropertyValue(property).trim();
                return [
                    read(':root', '--sui-surface'),
                    read('.sui-choice-card', 'display'),
                    read('.sui-status-badge', 'display'),
                    read('.sui-timeline', 'display'),
                    read('.sui-timeline__item', 'position'),
                    read('.sui-empty', 'display'),
                    read('.sui-page-header', 'display'),
                    read('.sui-table', 'border-collapse'),
                    read('.sui-tabs__list', 'display')
                ];
            }
            """);

        Assert.That(styles[0], Is.Not.Empty);
        Assert.That(styles[1], Is.EqualTo("grid"));
        // The first badge is a flex item, so CSS Display blockifies
        // `inline-flex` to the computed value `flex`.
        Assert.That(styles[2], Is.EqualTo("flex"));
        Assert.That(styles[3], Is.EqualTo("flex"));
        Assert.That(styles[4], Is.EqualTo("relative"));
        Assert.That(styles[5], Is.EqualTo("flex"));
        // Commands wrap before compressing the title on tablet-sized containers.
        Assert.That(styles[6], Is.EqualTo("flex"));
        Assert.That(styles[7], Is.EqualTo("collapse"));
        Assert.That(styles[8], Is.EqualTo("flex"));

        var scopedRoots = await Page.Locator(
            ".sui-choice-card, .sui-status-badge, .sui-timeline, .sui-empty, .sui-page-header, .sui-table, .sui-tabs")
            .EvaluateAllAsync<bool>(
                "elements => elements.every(element => [...element.attributes].some(attribute => attribute.name.startsWith('b-')))");
        Assert.That(scopedRoots, Is.True);
    }

    private async Task AssertNoBlockingAxeViolationsAsync(string theme)
    {
        await Page.WaitForSettledStylesAsync();
        var results = await Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions
            {
                Type = "tag",
                Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22a", "wcag22aa"],
            },
        });
        if (Environment.GetEnvironmentVariable("SUI_AXE_REPORT_DIR") is { Length: > 0 } directory)
        {
            Directory.CreateDirectory(directory);
            var evidence = new
            {
                browser = BrowserName,
                theme,
                revision = Environment.GetEnvironmentVariable("GITHUB_SHA"),
                passes = results.Passes.Select(rule => rule.Id),
                violations = results.Violations.Select(rule => new { rule.Id, rule.Impact, rule.Tags }),
                incomplete = results.Incomplete.Select(rule => new { rule.Id, rule.Tags })
            };
            var path = Path.Combine(directory, $"{BrowserName}-{theme}.json");
            await File.WriteAllTextAsync(path, JsonSerializer.Serialize(evidence));
        }
        var blocking = results.Violations
            .Where(violation => violation.Impact is "serious" or "critical")
            .ToArray();

        Assert.That(blocking, Is.Empty,
            string.Join(Environment.NewLine, blocking.SelectMany(violation =>
                violation.Nodes.Select(node => $"{violation.Id}: {violation.Help} — {JsonSerializer.Serialize(node)}"))));
    }

}

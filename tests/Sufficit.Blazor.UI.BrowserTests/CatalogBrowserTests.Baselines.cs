using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Globalization;
using System.Text.Json;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>
/// The committed visual-baseline comparisons (Chromium-only) — split from
/// CatalogBrowserTests.cs to respect its frozen line budget.
/// </summary>
public sealed partial class CatalogBrowserTests
{
    [Test]
    public async Task Catalog_MatchesCommittedVisualBaselines()
    {
        if (!string.Equals(BrowserName, "chromium", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore("Committed visual baselines are intentionally Chromium-only.");
        }

        var baselineDirectory = Environment.GetEnvironmentVariable("SUI_BASELINE_DIR")
            ?? Path.Combine(AppContext.BaseDirectory, "baselines", "catalog");
        var artifactDirectory = Environment.GetEnvironmentVariable("SUI_VISUAL_ARTIFACT_DIR")
            ?? Path.Combine(TestContext.CurrentContext.WorkDirectory, "visual-artifacts", BrowserName);
        var updateBaselines = Environment.GetEnvironmentVariable("SUI_UPDATE_BASELINES") == "1";
        Directory.CreateDirectory(baselineDirectory);
        Directory.CreateDirectory(artifactDirectory);

        var scenarios = new[]
        {
            new VisualScenario("catalog-light-desktop.png", 1440, 1000, false),
            new VisualScenario("catalog-light-mobile.png", 390, 844, false),
            new VisualScenario("catalog-dark-desktop.png", 1440, 1000, true),
            new VisualScenario("catalog-dark-mobile.png", 390, 844, true),
        };

        foreach (var scenario in scenarios)
        {
            await Page.SetViewportSizeAsync(scenario.Width, scenario.Height);
            await Page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
            await Expect(Page.Locator("[data-catalog-ready]")).ToBeVisibleAsync();
            if (scenario.Dark)
            {
                await Page.SwitchToDarkThemeAsync();
            }

            await Page.EvaluateAsync("document.fonts.ready");
            var actualPath = Path.Combine(artifactDirectory, scenario.FileName);
            await Page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = actualPath,
                FullPage = true,
                Animations = ScreenshotAnimations.Disabled,
                Caret = ScreenshotCaret.Hide,
            });

            var baselinePath = Path.Combine(baselineDirectory, scenario.FileName);
            if (updateBaselines)
            {
                File.Copy(actualPath, baselinePath, true);
                continue;
            }

            Assert.That(File.Exists(baselinePath), Is.True,
                $"Missing visual baseline: {baselinePath}. Set SUI_UPDATE_BASELINES=1 for an intentional update.");
            var comparison = await ComparePngsInBrowserAsync(baselinePath, actualPath);
            Assert.That(comparison.DimensionsMatch, Is.True,
                $"Visual dimensions changed for {scenario.FileName}: expected "
                + $"{comparison.ExpectedWidth}x{comparison.ExpectedHeight}, actual "
                + $"{comparison.ActualWidth}x{comparison.ActualHeight}. Actual: {actualPath}");
            Assert.That(comparison.DiffRatio, Is.LessThanOrEqualTo(0.005),
                $"Visual regression in {scenario.FileName}: {comparison.DifferentPixels:N0}/"
                + $"{comparison.TotalPixels:N0} pixels ({comparison.DiffRatio:P3}) differ; "
                + $"changed bounds={comparison.ChangedBounds}. Actual: {actualPath}");
        }
    }

    private async Task<VisualComparison> ComparePngsInBrowserAsync(string expectedPath, string actualPath)
    {
        var reportJson = await Page.EvaluateAsync<string>(
            """
            async images => {
                const load = source => new Promise((resolve, reject) => {
                    const image = new Image();
                    image.onload = () => resolve(image);
                    image.onerror = reject;
                    image.src = `data:image/png;base64,${source}`;
                });
                const expected = await load(images.expected);
                const actual = await load(images.actual);
                if (expected.width !== actual.width || expected.height !== actual.height) {
                    return JSON.stringify({
                        dimensionsMatch: false,
                        expectedWidth: expected.width,
                        expectedHeight: expected.height,
                        actualWidth: actual.width,
                        actualHeight: actual.height,
                        differentPixels: 0,
                        totalPixels: Math.max(expected.width * expected.height, actual.width * actual.height),
                        diffRatio: 1,
                        changedBounds: 'dimensions',
                    });
                }

                const canvas = document.createElement('canvas');
                canvas.width = expected.width;
                canvas.height = expected.height;
                const context = canvas.getContext('2d', { willReadFrequently: true });
                context.drawImage(expected, 0, 0);
                const expectedPixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
                context.clearRect(0, 0, canvas.width, canvas.height);
                context.drawImage(actual, 0, 0);
                const actualPixels = context.getImageData(0, 0, canvas.width, canvas.height).data;
                let differentPixels = 0;
                let minX = canvas.width;
                let minY = canvas.height;
                let maxX = -1;
                let maxY = -1;
                for (let offset = 0; offset < expectedPixels.length; offset += 4) {
                    const delta = Math.max(
                        Math.abs(expectedPixels[offset] - actualPixels[offset]),
                        Math.abs(expectedPixels[offset + 1] - actualPixels[offset + 1]),
                        Math.abs(expectedPixels[offset + 2] - actualPixels[offset + 2]),
                        Math.abs(expectedPixels[offset + 3] - actualPixels[offset + 3]));
                    if (delta <= 24) continue;
                    differentPixels++;
                    const pixel = offset / 4;
                    const x = pixel % canvas.width;
                    const y = Math.floor(pixel / canvas.width);
                    minX = Math.min(minX, x);
                    minY = Math.min(minY, y);
                    maxX = Math.max(maxX, x);
                    maxY = Math.max(maxY, y);
                }
                const totalPixels = canvas.width * canvas.height;
                return JSON.stringify({
                    dimensionsMatch: true,
                    expectedWidth: expected.width,
                    expectedHeight: expected.height,
                    actualWidth: actual.width,
                    actualHeight: actual.height,
                    differentPixels,
                    totalPixels,
                    diffRatio: differentPixels / totalPixels,
                    changedBounds: differentPixels === 0 ? 'none' : `${minX},${minY}-${maxX},${maxY}`,
                });
            }
            """,
            new
            {
                expected = Convert.ToBase64String(await File.ReadAllBytesAsync(expectedPath)),
                actual = Convert.ToBase64String(await File.ReadAllBytesAsync(actualPath)),
            });
        using var report = JsonDocument.Parse(reportJson);
        var root = report.RootElement;
        return new VisualComparison(
            root.GetProperty("dimensionsMatch").GetBoolean(),
            root.GetProperty("expectedWidth").GetInt32(),
            root.GetProperty("expectedHeight").GetInt32(),
            root.GetProperty("actualWidth").GetInt32(),
            root.GetProperty("actualHeight").GetInt32(),
            root.GetProperty("differentPixels").GetInt32(),
            root.GetProperty("totalPixels").GetInt32(),
            root.GetProperty("diffRatio").GetDouble(),
            root.GetProperty("changedBounds").GetString() ?? "unknown");
    }

    private sealed record VisualScenario(string FileName, int Width, int Height, bool Dark);

    private sealed record VisualComparison(
        bool DimensionsMatch,
        int ExpectedWidth,
        int ExpectedHeight,
        int ActualWidth,
        int ActualHeight,
        int DifferentPixels,
        int TotalPixels,
        double DiffRatio,
        string ChangedBounds);
}

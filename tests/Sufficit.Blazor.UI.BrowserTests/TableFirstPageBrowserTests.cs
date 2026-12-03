using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Text.RegularExpressions;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed class TableFirstPageBrowserTests : PageTest
{
    [Test]
    public async Task InitialHttpPageSurvivesHydrationAndTheNextPageLoads()
    {
        var url = Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180";
        var response = await Page.GotoAsync(url.TrimEnd('/') + "/fixtures/table-first-page");
        var html = await response!.TextAsync();
        Assert.That(html, Does.Contain("<output data-loads>1</output>"));
        var initial = Regex.Match(html, @"Page 1 / [a-f0-9]{32}");
        Assert.That(initial.Success, Is.True, "The first row must be present in the HTTP response.");
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();
        await Expect(Page.Locator("[data-row]")).ToHaveTextAsync(initial.Value);
        await Expect(Page.Locator("[data-loads]")).ToHaveTextAsync("0");
        var boundIndex = Page.Locator("[data-page-index]");
        await Expect(boundIndex).ToHaveTextAsync("0");
        await Page.Locator("nav button").Last.ClickAsync();
        await Expect(Page.Locator("[data-row]")).ToContainTextAsync("Page 2 /");
        await Expect(boundIndex).ToHaveTextAsync("1");
    }
}

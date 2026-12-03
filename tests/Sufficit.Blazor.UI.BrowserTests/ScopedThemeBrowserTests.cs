using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed class ScopedThemeBrowserTests : PageTest
{
    [Test]
    public async Task DetachedTooltipsFollowSiblingAndNestedProviders()
    {
        var url = Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180";
        await Page.GotoAsync(url.TrimEnd('/') + "/fixtures/scoped-themes",
            new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();
        const string primary = "el => getComputedStyle(el).getPropertyValue('--sui-color-primary').trim()";
        var colors = new HashSet<string>();
        foreach (var preview in new[] { "Light", "Nested", "Dark" })
        {
            var button = Page.GetByRole(AriaRole.Button, new() { Name = preview + " preview" });
            var color = await button.EvaluateAsync<string>(primary);
            Assert.That(color, Is.Not.Empty);
            Assert.That(colors.Add(color), Is.True);
            await button.FocusAsync();
            var tooltip = Page.GetByRole(AriaRole.Tooltip);
            await Expect(tooltip).ToHaveTextAsync(preview);
            Assert.That(await tooltip.EvaluateAsync<string>(primary), Is.EqualTo(color));
            await Page.Keyboard.PressAsync("Escape");
        }
    }
}

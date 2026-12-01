using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>
/// WCAG 1.4.13 (Content on Hover or Focus): a tooltip has to be dismissable
/// without moving the pointer or the focus, and has to stay while the pointer
/// rests on it.
/// </summary>
[Parallelizable(ParallelScope.Self)]
public sealed class TooltipContentOnHoverBrowserTests : PageTest
{
    private static string BaseUrl
        => (Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180").TrimEnd('/');

    [SetUp]
    public async Task OpenCatalogAsync()
    {
        await Page.GotoAsync($"{BaseUrl}/", new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        // The circuit re-renders once it connects and replaces the prerendered
        // elements; acting before that detaches the anchor under WebKit.
        await Page.WaitForInteractiveCatalogAsync();
        var anchor = Page.Locator("[data-testid='tooltip']");
        await anchor.ScrollIntoViewIfNeededAsync();
        await Page.WaitForTimeoutAsync(100);
        await anchor.HoverAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToHaveAttributeAsync("aria-hidden", "false");
    }

    [Test]
    public async Task Escape_DismissesTheTooltipWithoutMovingThePointer()
    {
        await Page.Keyboard.PressAsync("Escape");

        await Expect(Page.Locator("[role='tooltip']")).ToHaveAttributeAsync("aria-hidden", "true");
    }

    [Test]
    public async Task Tooltip_StaysWhileThePointerRestsOnIt()
    {
        var tooltip = Page.Locator("[role='tooltip']");
        await Expect(tooltip).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("is-visible"));
        var box = await tooltip.BoundingBoxAsync();
        Assert.That(box, Is.Not.Null);

        await Page.Mouse.MoveAsync(box!.X + box.Width / 2, box.Y + box.Height / 2, new MouseMoveOptions { Steps = 4 });
        await Page.WaitForTimeoutAsync(600);

        await Expect(tooltip).ToHaveAttributeAsync("aria-hidden", "false");

        await Page.Mouse.MoveAsync(2, 2);
        await Expect(tooltip).ToHaveAttributeAsync("aria-hidden", "true");
    }
}

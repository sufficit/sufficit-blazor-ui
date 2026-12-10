using System.Text.Json;
using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>
/// The application shell fixture (<c>/shell</c>): drawer rail with flyouts, remembered
/// state, device Back and scroll lock on phones, the hiding app bar, breadcrumbs and slider.
/// </summary>
[Parallelizable(ParallelScope.Self)]
public sealed class ShellBrowserTests : PageTest
{
    private static string ShellUrl(string query = "")
        => (Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180").TrimEnd('/') + "/shell" + query;

    private async Task OpenAsync(int width, int height, string query = "?state=none")
    {
        await Page.SetViewportSizeAsync(width, height);
        await Page.GotoAsync(ShellUrl(query), new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-shell-ready]")).ToHaveAttributeAsync("data-interactive", "true");
    }

    private ILocator Drawer => Page.Locator("aside.sui-drawer");
    private ILocator Menu => Page.Locator("[data-testid='shell-menu']");

    [Test]
    public async Task Desktop_RailFlyoutOpensOnHoverAndKeyboardAndEscapeReturnsToTheTrigger()
    {
        await OpenAsync(1280, 800);
        await Expect(Drawer).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        Assert.That((await Drawer.BoundingBoxAsync())!.Width, Is.EqualTo(64).Within(1));

        var trigger = Page.Locator(".sui-rail-trigger").First;
        var flyout = Page.Locator(".sui-rail-flyout").First;
        await trigger.HoverAsync();
        await Expect(flyout).ToBeVisibleAsync();
        await Expect(flyout.GetByRole(AriaRole.Link, new() { Name = "Ramais" })).ToBeVisibleAsync();

        await Page.Mouse.MoveAsync(900, 600);
        await Expect(flyout).ToBeHiddenAsync(new() { Timeout = 4000 });

        await trigger.FocusAsync();
        await Expect(flyout).ToBeVisibleAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(flyout.GetByRole(AriaRole.Link, new() { Name = "Ramais" })).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(flyout.GetByRole(AriaRole.Link, new() { Name = "Filas" })).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("End");
        await Expect(flyout.GetByRole(AriaRole.Link, new() { Name = "Gravações" })).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(flyout).ToBeHiddenAsync();
        await Expect(trigger).ToBeFocusedAsync();
    }

    [Test]
    public async Task Desktop_MenuSwitchesBetweenRailAndFullDrawerAndTheChoiceIsRemembered()
    {
        await OpenAsync(1280, 800, "");
        await Page.EvaluateAsync("localStorage.removeItem('sui-catalog-shell')");
        await Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-shell-ready]")).ToHaveAttributeAsync("data-interactive", "true");
        await Expect(Drawer).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));

        await Menu.ClickAsync();
        await Expect(Drawer).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        await Expect(Page.GetByRole(AriaRole.Button, new() { Name = "Telefonia" })).ToBeVisibleAsync();
        await Page.WaitForFunctionAsync("localStorage.getItem('sui-catalog-shell') === '{\"open\":true,\"rail\":false}'");

        await Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-shell-ready]")).ToHaveAttributeAsync("data-interactive", "true");
        await Expect(Drawer).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        Assert.That((await Drawer.BoundingBoxAsync())!.Width, Is.EqualTo(260).Within(1));
        await Page.EvaluateAsync("localStorage.removeItem('sui-catalog-shell')");
    }

    [Test]
    public async Task Phone_DrawerLocksThePageAndDeviceBackClosesIt()
    {
        await OpenAsync(390, 844);
        var url = Page.Url;
        await Menu.ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog, new() { Name = "Menu de navegação" });
        await Expect(dialog).ToBeVisibleAsync();
        await Expect(Drawer).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow === 'hidden'");

        await Page.GoBackAsync();
        await Expect(dialog).ToBeHiddenAsync();
        Assert.That(Page.Url, Is.EqualTo(url));
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow !== 'hidden'");

        var length = await Page.EvaluateAsync<int>("history.length");
        await Menu.ClickAsync();
        await Expect(dialog).ToBeVisibleAsync();
        await dialog.GetByRole(AriaRole.Button, new() { Name = "Fechar menu de navegação" }).ClickAsync();
        await Expect(dialog).ToBeHiddenAsync();
        await Page.WaitForFunctionAsync("history.state?.suiDrawer === undefined");
        Assert.That(Page.Url, Is.EqualTo(url));
        Assert.That(await Page.EvaluateAsync<int>("history.length"), Is.GreaterThanOrEqualTo(length));
    }

    [Test]
    public async Task AppBar_HidesOnScrollDownAndReturnsOnScrollUp()
    {
        await OpenAsync(1280, 700);
        var bar = Page.Locator("header.sui-appbar");
        await Page.Mouse.MoveAsync(700, 400);
        await Page.Mouse.WheelAsync(0, 900);
        await Expect(bar).ToHaveAttributeAsync("data-sui-scroll-hidden", "");
        await Page.Mouse.WheelAsync(0, -300);
        await Expect(bar).Not.ToHaveAttributeAsync("data-sui-scroll-hidden", "");
    }

    [Test]
    public async Task Phone_BreadcrumbsCollapseToFirstAndCurrent()
    {
        await OpenAsync(390, 844);
        var crumbs = Page.GetByRole(AriaRole.Navigation, new() { Name = "Navegação estrutural" });
        await Expect(crumbs.Locator("li:visible")).ToHaveCountAsync(2);
        await Expect(crumbs.Locator("[aria-current='page']")).ToHaveTextAsync("Fila de suporte técnico");
        Assert.That(await Page.EvaluateAsync<bool>("document.documentElement.scrollWidth > innerWidth + 1"), Is.False);
    }

    [Test]
    public async Task Slider_FollowsTheKeyboardAndAnnouncesItsValue()
    {
        await OpenAsync(1280, 800);
        var slider = Page.GetByRole(AriaRole.Slider, new() { Name = "Canais simultâneos" });
        await slider.FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(slider).ToHaveAttributeAsync("aria-valuetext", "5 canais");
        await Expect(Page.Locator("output.sui-slider__value")).ToHaveTextAsync("5 canais");
    }

    [TestCase(1280, 800, "light")]
    [TestCase(1280, 800, "dark")]
    [TestCase(390, 844, "light")]
    [TestCase(390, 844, "dark")]
    public async Task Shell_HasNoSeriousOrCriticalAxeViolations(int width, int height, string theme)
    {
        await OpenAsync(width, height, $"?state=none&theme={theme}");
        if (width > 1024)
        {
            await Page.Locator(".sui-rail-trigger").First.HoverAsync();
            await Expect(Page.Locator(".sui-rail-flyout").First).ToBeVisibleAsync();
        }
        await Page.WaitForSettledStylesAsync();
        var results = await Page.RunAxe(new AxeRunOptions
        {
            RunOnly = new RunOnlyOptions { Type = "tag", Values = ["wcag2a", "wcag2aa", "wcag21a", "wcag21aa", "wcag22a", "wcag22aa"] },
        });
        var blocking = results.Violations.Where(violation => violation.Impact is "serious" or "critical").ToArray();
        Assert.That(blocking, Is.Empty, string.Join(Environment.NewLine, blocking.SelectMany(violation =>
            violation.Nodes.Select(node => $"{violation.Id}: {violation.Help} — {JsonSerializer.Serialize(node.Target)}"))));
    }
}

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
    public async Task FullWidthAppBar_KeepsDrawerBelowTheHeaderAndScrollsIndependently()
    {
        await OpenAsync(1280, 650, "?state=none&fullbar=1");
        await Expect(Drawer).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--ready"));
        var shell = (await Page.Locator(".sui-layout--full-width-appbar").BoundingBoxAsync())!;
        var bar = (await Page.Locator("header.sui-appbar").BoundingBoxAsync())!;
        var drawer = (await Drawer.BoundingBoxAsync())!;
        var main = (await Page.Locator(".sui-layout__main").BoundingBoxAsync())!;
        Assert.That(bar.Width, Is.EqualTo(shell.Width).Within(1));
        Assert.That(bar.Height, Is.EqualTo(56).Within(1));
        Assert.That(drawer.Y, Is.EqualTo(bar.Y + bar.Height).Within(1));
        Assert.That(drawer.Y + drawer.Height, Is.EqualTo(650).Within(1));
        Assert.That(main.X, Is.EqualTo(drawer.X + drawer.Width).Within(1));

        await Drawer.Locator(".sui-drawer__content").HoverAsync();
        await Page.Mouse.WheelAsync(0, 500);
        await Page.WaitForFunctionAsync("document.querySelector('.sui-drawer__content').scrollTop > 0");
        Assert.That(await Page.EvaluateAsync<int>("window.scrollY"), Is.Zero);

        await Page.EvaluateAsync("window.scrollTo(0, 500)");
        await Expect(Page.Locator("header.sui-appbar")).ToHaveAttributeAsync("data-sui-scroll-hidden", "");
        Assert.That((await Drawer.BoundingBoxAsync())!.Y, Is.EqualTo(0).Within(1));
        await Page.EvaluateAsync("window.scrollTo(0, 0)");
        await Expect(Page.Locator("header.sui-appbar")).Not.ToHaveAttributeAsync("data-sui-scroll-hidden", "");

        await Page.SetViewportSizeAsync(1000, 650);
        await Expect(Drawer).ToHaveAttributeAsync("aria-hidden", "true");
        var compactMain = (await Page.Locator(".sui-layout__main").BoundingBoxAsync())!;
        Assert.That(compactMain.X, Is.EqualTo(shell.X).Within(1));
        await Menu.ClickAsync();
        await Expect(Drawer).ToHaveAttributeAsync("aria-modal", "true");
        await Expect(Drawer.Locator("[data-sui-drawer-close]")).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(Drawer).ToHaveAttributeAsync("aria-hidden", "true");
    }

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

    /// <summary>
    /// A rail group removed while its first render still loads the flyout module (the
    /// stored full menu replacing the initial rail, then rapid add/remove) used to throw
    /// ObjectDisposedException in OnAfterRenderAsync, which ended the circuit.
    /// </summary>
    [Test]
    public async Task Desktop_RailGroupRemovedDuringItsFirstRenderKeepsTheCircuitAlive()
    {
        var failures = new List<string>();
        Page.Console += (_, message) =>
        {
            if (message.Type == "error") failures.Add(message.Text);
        };
        await OpenAsync(1280, 800, "?transient=1");
        await Page.EvaluateAsync("localStorage.setItem('sui-catalog-shell', JSON.stringify({ open: true, rail: false }))");
        await Page.ReloadAsync(new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-shell-ready]")).ToHaveAttributeAsync("data-interactive", "true");

        // The restored state removed the rail-only group right after its first render.
        await Expect(Drawer).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        await Expect(Page.Locator("[data-testid='shell-transient']")).ToHaveCountAsync(0);

        await Menu.ClickAsync();
        await Expect(Drawer).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        for (var burst = 0; burst < 3; burst++)
            await Page.Locator("[data-testid='shell-flicker']").ClickAsync();
        await Expect(Page.Locator("[data-testid='shell-transient']")).ToHaveCountAsync(1);

        // A dead circuit no longer answers: the menu button must still switch the drawer
        // and the surviving group's flyout must still open.
        await Menu.ClickAsync();
        await Expect(Drawer).Not.ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        await Menu.ClickAsync();
        await Expect(Drawer).ToHaveClassAsync(new System.Text.RegularExpressions.Regex("sui-drawer--rail"));
        var transient = Page.Locator("[data-testid='shell-transient'] .sui-rail-trigger");
        await transient.HoverAsync();
        await Expect(Page.Locator("[data-testid='shell-transient'] .sui-rail-flyout")).ToBeVisibleAsync();
        Assert.That(failures.Where(text => text.Contains("unhandled exception", StringComparison.OrdinalIgnoreCase)
            || text.Contains("ObjectDisposed", StringComparison.Ordinal)), Is.Empty, string.Join(Environment.NewLine, failures));
        await Page.EvaluateAsync("localStorage.removeItem('sui-catalog-shell')");
    }

    /// <summary>Before the style script applies <c>--sui-drawer-width</c>, a rail is already 64px wide.</summary>
    [Test]
    public async Task Desktop_RailIsRailWideBeforeTheStyleScript()
    {
        await Page.SetViewportSizeAsync(1280, 800);
        await Page.SetContentAsync(
            "<!doctype html><html><head><link rel=\"stylesheet\" href=\"" + ShellUrl().Replace("/shell", "/_content/Sufficit.Blazor.UI/sufficit-ui.css") + "\"></head>"
            + "<body><aside class=\"sui-drawer sui-drawer--responsive sui-drawer--open sui-drawer--rail\">menu</aside></body></html>");
        await Page.WaitForFunctionAsync("getComputedStyle(document.querySelector('aside')).display === 'flex'");
        // 64px of content plus the 1px inline-end border.
        Assert.That((await Page.Locator("aside").BoundingBoxAsync())!.Width, Is.EqualTo(65).Within(1));
    }

    /// <summary>FullScreenOnPhone: full screen below 600px, a Width-wide sheet on tablets.</summary>
    [TestCase(390, 844, true)]
    [TestCase(800, 1100, false)]
    public async Task Compact_FullScreenOnPhoneCoversOnlyPhones(int width, int height, bool fullScreen)
    {
        await OpenAsync(width, height, "?state=none&phone=1");
        await Menu.ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog, new() { Name = "Menu de navegação" });
        await Expect(dialog).ToBeVisibleAsync();
        await Page.WaitForSettledStylesAsync();
        var box = (await Drawer.BoundingBoxAsync())!;
        if (fullScreen)
            Assert.That(box.Width, Is.EqualTo(width).Within(1));
        else
            Assert.That(box.Width, Is.EqualTo(261).Within(1));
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
        // The bar hides mid-animation and wheel distances vary across engines.
        // Wait for the page to settle before reversing the wheel.
        await Page.WaitForFunctionAsync("""
            async () => {
                const y = scrollY;
                for (let i = 0; i < 4; i++) await new Promise(requestAnimationFrame);
                return y === scrollY;
            }
            """);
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

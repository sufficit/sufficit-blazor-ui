using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Globalization;
using System.Text.Json;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>Themes, small viewports, RTL, touch targets, reduced motion and forced colours.</summary>
public sealed partial class CatalogBrowserTests
{
    [Test]
    public async Task ThemeToggle_UpdatesGlobalColorScheme()
    {
        await Page.SwitchToDarkThemeAsync();

        var colorScheme = await Page.EvaluateAsync<string>("getComputedStyle(document.documentElement).colorScheme");
        Assert.That(colorScheme, Does.Contain("dark"));
    }

    [Test]
    public async Task PrimaryActions_UseDedicatedAccessibleFillAcrossThemes()
    {
        var root = Page.Locator("[data-catalog-ready]");
        var button = Page.Locator(".sui-btn.sui-btn--filled.sui-btn--color-primary:not(:disabled)").First;

        foreach (var theme in new[] { "light", "dark" })
        {
            await Expect(root).ToHaveAttributeAsync("data-theme", theme);
            await button.ScrollIntoViewIfNeededAsync();
            await Page.Mouse.MoveAsync(0, 0);
            await Page.WaitForTimeoutAsync(220);

            var resting = await ReadPrimaryActionAppearanceAsync(button);
            Assert.That(resting[0], Is.EqualTo("183,68,14"), $"unexpected {theme} action surface");
            Assert.That(resting[1], Is.EqualTo("255,247,237"), $"unexpected {theme} action foreground");
            Assert.That(resting[4], Is.Not.EqualTo(resting[5]),
                $"{theme} filled action reused the bright accent surface");
            Assert.That(ParseRatio(resting[2]), Is.GreaterThanOrEqualTo(4.5),
                $"insufficient resting text contrast in {theme}");
            Assert.That(ParseRatio(resting[3]), Is.GreaterThanOrEqualTo(3),
                $"insufficient action boundary contrast in {theme}");

            await button.FocusAsync();
            await Page.Keyboard.PressAsync("Shift+Tab");
            await Page.Keyboard.PressAsync("Tab");
            await Expect(button).ToBeFocusedAsync();
            var focused = await ReadPrimaryActionAppearanceAsync(button);
            Assert.That(focused[6], Is.Not.EqualTo("none"), $"missing focus outline in {theme}");

            await button.HoverAsync();
            await Page.WaitForTimeoutAsync(220);
            var hovered = await ReadPrimaryActionAppearanceAsync(button);
            Assert.That(hovered[0], Is.Not.EqualTo(resting[0]), $"missing hover feedback in {theme}");
            Assert.That(ParseRatio(hovered[2]), Is.GreaterThanOrEqualTo(4.5),
                $"insufficient hover text contrast in {theme}");

            var bounds = await button.BoundingBoxAsync();
            Assert.That(bounds, Is.Not.Null);
            await Page.Mouse.MoveAsync(bounds!.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
            await Page.Mouse.DownAsync();
            try
            {
                await Page.WaitForTimeoutAsync(220);
                var pressed = await ReadPrimaryActionAppearanceAsync(button);
                Assert.That(pressed[0], Is.Not.EqualTo(hovered[0]), $"missing pressed feedback in {theme}");
                Assert.That(ParseRatio(pressed[2]), Is.GreaterThanOrEqualTo(4.5),
                    $"insufficient pressed text contrast in {theme}");
            }
            finally
            {
                await Page.Mouse.UpAsync();
            }

            if (theme == "light")
            {
                await Page.SwitchToDarkThemeAsync();
            }
        }
    }

    [Test]
    public async Task Catalog_DoesNotOverflowAt320PixelsOrTwoHundredPercentZoom()
    {
        await Page.SetViewportSizeAsync(320, 800);
        await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });
        Assert.That(await HasHorizontalOverflowAsync(), Is.False, "horizontal overflow at 320px");

        await Page.SetViewportSizeAsync(640, 900);
        await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Page.EvaluateAsync("document.documentElement.style.zoom = '2'");
        Assert.That(await HasHorizontalOverflowAsync(), Is.False, "horizontal overflow at 200% zoom");
    }

    [Test]
    public async Task Catalog_SupportsRtlWithoutHorizontalOverflow()
    {
        await Page.SetViewportSizeAsync(320, 800);
        await Page.EvaluateAsync("document.documentElement.dir = 'rtl'");
        Assert.That(await HasHorizontalOverflowAsync(), Is.False, "horizontal overflow in RTL at 320px");

        var markerNearLogicalStart = await Page.Locator(".sui-timeline__item").Nth(0)
            .EvaluateAsync<bool>(
                "item => { const marker = item.querySelector('.sui-timeline__marker').getBoundingClientRect(); const row = item.getBoundingClientRect(); return Math.abs(row.right - marker.right) < 2; }");
        Assert.That(markerNearLogicalStart, Is.True);
    }

    [Test]
    public async Task TouchViewport_ProvidesFortyFourPixelCriticalTargets()
    {
        await Page.SetViewportSizeAsync(390, 844);
        await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });

        var selectors = new[]
        {
            "[data-testid='theme-toggle']",
            ".sui-field__input",
            ".sui-select__trigger",
            ".sui-switch",
            ".sui-tab",
            ".sui-alert__close",
        };
        foreach (var selector in selectors)
        {
            var box = await Page.Locator(selector).Nth(0).BoundingBoxAsync();
            Assert.That(box, Is.Not.Null, $"missing touch target: {selector}");
            Assert.That(box!.Height, Is.GreaterThanOrEqualTo(44), $"short touch target: {selector}");
        }

        await Page.Locator("[data-testid='open-dialog']").ClickAsync();
        var closeBox = await Page.GetByRole(AriaRole.Dialog)
            .GetByRole(AriaRole.Button, new() { Name = "Fechar" }).BoundingBoxAsync();
        Assert.That(closeBox!.Width, Is.GreaterThanOrEqualTo(44));
        Assert.That(closeBox.Height, Is.GreaterThanOrEqualTo(44));
        await Page.Keyboard.PressAsync("Escape");
    }

    [Test]
    public async Task ReducedMotion_DisablesComponentAnimationsAndTransitions()
    {
        await Page.EmulateMediaAsync(new PageEmulateMediaOptions { ReducedMotion = ReducedMotion.Reduce });
        await Page.ReloadAsync(new PageReloadOptions { WaitUntil = WaitUntilState.NetworkIdle });

        var motion = await Page.EvaluateAsync<string[]>(
            """
            () => {
                const style = selector => getComputedStyle(document.querySelector(selector));
                return [
                    style('.sui-progress-circular').animationName,
                    style('.sui-progress-linear__bar').transitionDuration,
                    style('.sui-field__input').transitionDuration,
                    style('.sui-select__trigger').transitionDuration,
                    style('.sui-switch__track').transitionDuration,
                    style('.sui-tab').transitionDuration
                ];
            }
            """);
        Assert.That(motion[0], Is.EqualTo("none"));
        Assert.That(motion.Skip(1), Is.All.EqualTo("0s"));

        await Page.Locator("[data-testid='open-dialog']").ClickAsync();
        Assert.That(await Page.Locator(".sui-dialog-overlay")
            .EvaluateAsync<string>("element => getComputedStyle(element).animationName"), Is.EqualTo("none"));
        await Page.Keyboard.PressAsync("Escape");

        await Page.GetByRole(AriaRole.Button, new() { Name = "Mostrar snackbar" }).ClickAsync();
        Assert.That(await Page.Locator(".sui-snackbar")
            .EvaluateAsync<string>("element => getComputedStyle(element).animationName"), Is.EqualTo("none"));
    }

    [Test]
    public async Task Catalog_RemainsOperableInForcedColors()
    {
        if (!string.Equals(BrowserName, "chromium", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Ignore("Forced-colors contract is exercised once in Chromium.");
        }

        await using var context = await Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ForcedColors = ForcedColors.Active,
            ViewportSize = new ViewportSize { Width = 1280, Height = 900 },
        });
        var page = await context.NewPageAsync();
        await page.GotoAsync(BaseUrl, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(page.Locator("[data-catalog-ready]")).ToBeVisibleAsync();

        Assert.That(await page.EvaluateAsync<bool>("matchMedia('(forced-colors: active)').matches"), Is.True);
        foreach (var selector in new[]
        {
            ".sui-btn",
            ".sui-field__input",
            ".sui-select__trigger",
            ".sui-tab",
            ".sui-alert",
        })
        {
            await Expect(page.Locator(selector).First).ToBeVisibleAsync();
        }

        var themeToggle = page.Locator("[data-testid='theme-toggle']");
        await themeToggle.FocusAsync();
        var focus = await themeToggle.EvaluateAsync<string[]>(
            "element => { const style = getComputedStyle(element); return [style.outlineStyle, style.outlineWidth]; }");
        Assert.That(focus[0], Is.Not.EqualTo("none"));
        Assert.That(focus[1], Is.Not.EqualTo("0px"));
    }

    private async Task<bool> HasHorizontalOverflowAsync()
        => await Page.EvaluateAsync<bool>(
            "document.documentElement.scrollWidth > document.documentElement.clientWidth + 1");

    private static double ParseRatio(string value)
        => double.Parse(value, CultureInfo.InvariantCulture);

    private static async Task<string[]> ReadPrimaryActionAppearanceAsync(ILocator button)
        => await button.EvaluateAsync<string[]>(
            """
            element => {
                const canvas = document.createElement('canvas');
                canvas.width = canvas.height = 1;
                const context = canvas.getContext('2d', { willReadFrequently: true });
                const rgb = value => {
                    context.clearRect(0, 0, 1, 1);
                    context.fillStyle = '#000';
                    context.fillStyle = value;
                    context.fillRect(0, 0, 1, 1);
                    return [...context.getImageData(0, 0, 1, 1).data.slice(0, 3)];
                };
                const luminance = color => {
                    const channels = color.map(value => value / 255)
                        .map(value => value <= .04045 ? value / 12.92 : ((value + .055) / 1.055) ** 2.4);
                    return .2126 * channels[0] + .7152 * channels[1] + .0722 * channels[2];
                };
                const contrast = (left, right) => {
                    const values = [luminance(left), luminance(right)].sort((a, b) => b - a);
                    return ((values[0] + .05) / (values[1] + .05)).toFixed(3);
                };
                const style = getComputedStyle(element);
                const rootStyle = getComputedStyle(document.documentElement);
                const background = rgb(style.backgroundColor);
                const foreground = rgb(style.color);
                const border = rgb(style.borderTopColor);
                const canvasBackground = rgb(getComputedStyle(document.body).backgroundColor);
                return [
                    background.join(','),
                    foreground.join(','),
                    contrast(background, foreground),
                    contrast(border, canvasBackground),
                    rootStyle.getPropertyValue('--sui-color-primary-action').trim(),
                    rootStyle.getPropertyValue('--sui-color-primary').trim(),
                    style.outlineStyle,
                ];
            }
            """);
}

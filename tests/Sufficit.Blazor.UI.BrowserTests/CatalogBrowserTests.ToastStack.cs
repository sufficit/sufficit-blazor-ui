using Microsoft.Playwright;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed partial class CatalogBrowserTests
{
    [TestCase(1024)]
    [TestCase(360)]
    public async Task ToastRowsStayWithinTheirStackDuringEntrance(int viewportWidth)
    {
        await Page.SetViewportSizeAsync(viewportWidth, 480);
        await Page.GotoAsync(BaseUrl.TrimEnd('/') + "/fixtures/toast-focus");
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();
        await Page.Locator(".sui-toast-host").EvaluateAsync("host => host.style.setProperty('--sui-space-2', '4px')");
        await Page.GetByRole(AriaRole.Button, new() { Name = "Show notifications" }).ClickAsync();

        var toasts = Page.Locator(".sui-toast-host .sui-toast");
        await Expect(toasts).ToHaveCountAsync(2);
        var dimensions = await toasts.EvaluateAllAsync<double[]>(
            """
            ([first, second]) => {
                // Hold the first row at the start of its entrance while its neighbor is settled.
                for (const animation of first.getAnimations()) {
                    animation.pause();
                    animation.currentTime = 0;
                }
                for (const animation of second.getAnimations()) animation.finish();
                const host = first.parentElement.getBoundingClientRect();
                const upper = first.getBoundingClientRect();
                const lower = second.getBoundingClientRect();
                return [lower.top - upper.bottom, upper.left - host.left, host.right - upper.right];
            }
            """);

        Assert.Multiple(() =>
        {
            Assert.That(dimensions[0], Is.EqualTo(4).Within(0.5), "Vertical gap during entrance");
            Assert.That(dimensions[1], Is.EqualTo(0).Within(0.5), "Leading edge");
            Assert.That(dimensions[2], Is.EqualTo(0).Within(0.5), "Trailing edge");
        });
    }
}

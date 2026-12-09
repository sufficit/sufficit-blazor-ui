using Microsoft.Playwright;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed partial class CatalogBrowserTests
{
    [TestCase(360)]
    [TestCase(1024)]
    public async Task ApplicationToastsKeepTheirContentAndActionsInOneStack(int viewportWidth)
    {
        await Page.SetViewportSizeAsync(viewportWidth, 480);
        await Page.GotoAsync(BaseUrl.TrimEnd('/') + "/fixtures/toast-stack");
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();

        var stack = Page.Locator(".sui-toast-stack");
        await Expect(stack).ToBeHiddenAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Drop connection" }).ClickAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Show update" }).ClickAsync();

        var rows = stack.GetByRole(AriaRole.Alert);
        await Expect(rows).ToHaveCountAsync(2);
        await Expect(rows.First).ToContainTextAsync("Installing update");
        var bounds = await rows.EvaluateAllAsync<double[]>(
            """
            ([first, second]) => {
                const upper = first.getBoundingClientRect();
                const lower = second.getBoundingClientRect();
                return [lower.top - upper.bottom, upper.left - lower.left, upper.right - lower.right];
            }
            """);
        Assert.That(bounds, Is.EqualTo(new[] { 8.0, 0.0, 0.0 }).Within(0.5));

        await Page.GetByRole(AriaRole.Button, new() { Name = "Complete update" }).ClickAsync();
        await Expect(rows.First).ToContainTextAsync("Update installed");
        await stack.GetByRole(AriaRole.Button, new() { Name = "Dismiss connection" }).ClickAsync();
        await Expect(rows).ToHaveCountAsync(1);
        await Expect(rows.First).ToContainTextAsync("Update installed");
        await stack.GetByRole(AriaRole.Button, new() { Name = "Dismiss update" }).ClickAsync();
        await Expect(stack).ToBeHiddenAsync();
    }
}

using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed class DialogFocusBrowserTests : PageTest
{
    [Test]
    public async Task HiddenDescendantsAreSkippedOnOpenAndWhenWrappingFocus()
    {
        var url = Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180";
        await Page.GotoAsync(url.TrimEnd('/') + "/stacked-dialogs", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var opener = Page.GetByRole(AriaRole.Button, new() { Name = "Focus fixture" });
        await opener.PressAsync("Enter");
        var dialog = Page.GetByRole(AriaRole.Dialog);
        var first = dialog.GetByRole(AriaRole.Button, new() { Name = "First action" });
        var last = dialog.GetByRole(AriaRole.Button, new() { Name = "Last action" });
        await Expect(first).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Shift+Tab");
        await Expect(last).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Tab");
        await Expect(first).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(opener).ToBeFocusedAsync();
    }
}

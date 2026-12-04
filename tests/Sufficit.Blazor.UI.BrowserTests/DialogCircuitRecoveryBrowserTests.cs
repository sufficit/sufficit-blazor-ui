using System.Text.RegularExpressions;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;

namespace Sufficit.Blazor.UI.BrowserTests;

public sealed class DialogCircuitRecoveryBrowserTests : PageTest
{
    [Test]
    public Task StackedDialogsResumeAndRestoreFocusAfterCircuitReconnects()
        => VerifyRecoveryAsync(Recovery.OriginalCircuit);

    [Test]
    public Task PersistedCircuitRemountsDialogsWithoutReloadingThePage()
        => VerifyRecoveryAsync(Recovery.PersistedCircuit);

    [Test]
    public Task ExpiredDialogCircuitReloadsWithScrollAndFreshDialogs()
        => VerifyRecoveryAsync(Recovery.ReloadedPage);

    private async Task VerifyRecoveryAsync(Recovery recovery)
    {
        var catalog = Environment.GetEnvironmentVariable("SUI_CATALOG_URL") ?? "http://127.0.0.1:5180";
        var circuitEndpoint = new Regex(@"/_blazor(?:[/?]|$)");
        var disconnected = false;
        await Page.RouteAsync(circuitEndpoint, route => Volatile.Read(ref disconnected)
            ? route.AbortAsync()
            : route.ContinueAsync());
        await Page.AddInitScriptAsync("""
            window.WebSocket = class extends WebSocket {
                constructor(url, protocols) {
                    super(url, protocols);
                    if (new URL(this.url).pathname.endsWith('/_blazor')) {
                        window.suiDialogTestSocket = this;
                    }
                }
            };
            """);

        await Page.GotoAsync(catalog.TrimEnd('/') + "/stacked-dialogs");
        var opener = Page.GetByRole(AriaRole.Button, new() { Name = "Abrir editor" });
        var editor = Page.GetByRole(AriaRole.Dialog, new() { Name = "Editor", Exact = true });
        var review = editor.GetByRole(AriaRole.Button, new() { Name = "Revisar alteração" });
        var confirmation = Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirmar alteração" });
        var reconnectModal = Page.Locator("#components-reconnect-modal");

        await Expect(opener).ToHaveAttributeAsync("data-interactive", "true");
        var originalInstance = await opener.GetAttributeAsync("data-page-instance");
        Assert.That(originalInstance, Is.Not.Null.And.Not.Empty);
        await opener.PressAsync("Enter");
        await review.PressAsync("Enter");
        await Expect(confirmation).ToBeVisibleAsync();
        await Expect(confirmation.Locator(":focus")).ToHaveCountAsync(1);
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow === 'hidden'");

        Volatile.Write(ref disconnected, true);
        await Page.EvaluateAsync("""
            () => {
                window.suiDialogTestDocument = true;
                if (window.suiDialogTestSocket?.readyState !== WebSocket.OPEN) {
                    throw new Error('No active Blazor WebSocket to interrupt.');
                }
                window.suiDialogTestSocket.close(4000, 'Test connection interruption');
            }
            """);
        await Expect(reconnectModal).ToBeVisibleAsync();
        if (recovery == Recovery.PersistedCircuit)
        {
            // Retire the original circuit before the persisted state expires.
            await Task.Delay(TimeSpan.FromSeconds(9));
        }
        else if (recovery == Recovery.ReloadedPage)
        {
            // Allow the live circuit and its persisted state to expire in the catalog.
            await Task.Delay(TimeSpan.FromSeconds(28));
        }
        Volatile.Write(ref disconnected, false);

        if (recovery == Recovery.ReloadedPage)
        {
            try
            {
                await Page.WaitForFunctionAsync("window.suiDialogTestDocument === undefined", null, new() { Timeout = 30_000 });
            }
            catch (TimeoutException)
            {
                TestContext.Out.WriteLine(await reconnectModal.EvaluateAsync<string>("modal => modal.outerHTML"));
                throw;
            }
        }
        else
        {
            await Expect(reconnectModal).ToBeHiddenAsync(new() { Timeout = 15_000 });
            Assert.That(await Page.EvaluateAsync<bool>("window.suiDialogTestDocument === true"), Is.True);
        }

        await Expect(opener).ToHaveAttributeAsync("data-interactive", "true");
        if (recovery == Recovery.OriginalCircuit)
        {
            await Expect(opener).ToHaveAttributeAsync("data-page-instance", originalInstance!);
            await Expect(confirmation).ToBeVisibleAsync();
            await Page.Keyboard.PressAsync("Escape");
            await Expect(confirmation).ToHaveCountAsync(0);
            await Expect(review).ToBeFocusedAsync();
        }
        else
        {
            await Expect(opener).Not.ToHaveAttributeAsync("data-page-instance", originalInstance!);
            await Expect(editor).ToHaveCountAsync(0);
            await Expect(confirmation).ToHaveCountAsync(0);
            await Page.WaitForFunctionAsync("document.documentElement.style.overflow !== 'hidden'");

            await opener.PressAsync("Enter");
            await Expect(editor).ToBeVisibleAsync();
            await Expect(editor.Locator(":focus")).ToHaveCountAsync(1);
            await Page.WaitForFunctionAsync("document.documentElement.style.overflow === 'hidden'");
        }

        await Page.Keyboard.PressAsync("Escape");
        await Expect(editor).ToHaveCountAsync(0);
        await Expect(opener).ToBeFocusedAsync();
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow !== 'hidden'");
        await Page.AddStyleTagAsync(new() { Content = "body { min-height: 200vh; }" });
        await Page.Mouse.MoveAsync(100, 200);
        await Page.Mouse.WheelAsync(0, 500);
        await Page.WaitForFunctionAsync("document.scrollingElement.scrollTop > 0");
    }

    private enum Recovery
    {
        OriginalCircuit,
        PersistedCircuit,
        ReloadedPage
    }
}

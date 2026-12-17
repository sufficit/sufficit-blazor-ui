using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using System.Globalization;
using System.Text.Json;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>Keyboard operation, focus handling and module lifecycle of interactive components.</summary>
public sealed partial class CatalogBrowserTests
{
    [Test]
    public async Task SnackbarKeepsKeyboardFocusWhenAnOlderMessageExpires()
    {
        var trigger = Page.GetByRole(AriaRole.Button, new() { Name = "Mostrar snackbar" });
        await trigger.ClickAsync();
        await trigger.ClickAsync();

        var closeButtons = Page.Locator(".sui-snackbar").GetByRole(AriaRole.Button);
        await Expect(closeButtons).ToHaveCountAsync(2);
        await closeButtons.Last.FocusAsync();
        await Expect(closeButtons).ToHaveCountAsync(1, new() { Timeout = 10000 });
        await Expect(closeButtons).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Enter");
        await Expect(closeButtons).ToHaveCountAsync(0);
    }

    [Test]
    public async Task ToastActionKeepsFocusWhenAnOlderMessageExpires()
    {
        await Page.GotoAsync(BaseUrl.TrimEnd('/') + "/fixtures/toast-focus");
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Show notifications" }).ClickAsync();
        var alerts = Page.GetByRole(AriaRole.Alert);
        var retry = Page.GetByRole(AriaRole.Button, new() { Name = "Retry" });
        await Expect(alerts).ToHaveCountAsync(2);
        await retry.FocusAsync();
        await Expect(alerts).ToHaveCountAsync(1, new() { Timeout = 10000 });
        await Expect(retry).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Enter");
        await Expect(alerts).ToContainTextAsync("Retry requested");
    }

    [Test]
    public async Task TabListsRecoverSelectionAndSkipDisabledTabs()
    {
        await Page.GotoAsync(BaseUrl.TrimEnd('/') + "/fixtures/tab-selection", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("main[data-interactive=true]")).ToBeVisibleAsync();
        var first = Page.GetByRole(AriaRole.Tab, new() { Name = "First" });
        await first.PressAsync("ArrowRight");
        await Expect(Page.GetByRole(AriaRole.Tab, new() { Name = "Last" })).ToBeFocusedAsync();
        await Page.GetByRole(AriaRole.Button, new() { Name = "Remove selected section" }).PressAsync("Enter");
        await Expect(first).ToHaveAttributeAsync("tabindex", "0");
        await Expect(first).ToHaveAttributeAsync("aria-selected", "true");
        var summary = Page.GetByRole(AriaRole.Tab, new() { Name = "Summary" });
        await summary.PressAsync("ArrowRight");
        var history = Page.GetByRole(AriaRole.Tab, new() { Name = "History" });
        await Expect(history).ToBeFocusedAsync();
        await history.PressAsync("ArrowLeft");
        await Expect(summary).ToBeFocusedAsync();
    }

    [Test]
    public async Task RouteRemovalReleasesDialogScrollLock()
    {
        var url = BaseUrl.TrimEnd('/') + "/stacked-dialogs";
        await Page.GotoAsync(url, new() { WaitUntil = WaitUntilState.NetworkIdle });
        var trigger = Page.GetByRole(AriaRole.Button, new() { Name = "Abrir editor" });
        await trigger.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow === 'hidden'");
        await Page.EvaluateAsync("url => Blazor.navigateTo(url)", BaseUrl.TrimEnd('/') + "/fixtures/identity-users-filter");
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
        await Page.WaitForFunctionAsync("document.documentElement.style.overflow !== 'hidden'");
        await Page.EvaluateAsync("url => Blazor.navigateTo(url)", url);
        await trigger.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToHaveCountAsync(0);
    }

    [Test]
    public async Task StackedDialogs_RestoreFocusToEachOpenerOnEscape()
    {
        await Page.GotoAsync(BaseUrl.TrimEnd('/') + "/stacked-dialogs", new() { WaitUntil = WaitUntilState.NetworkIdle });
        var trigger = Page.GetByRole(AriaRole.Button, new() { Name = "Abrir editor" });
        await trigger.FocusAsync();
        await trigger.PressAsync("Enter");
        var editor = Page.GetByRole(AriaRole.Dialog, new() { Name = "Editor", Exact = true });
        var review = editor.GetByRole(AriaRole.Button, new() { Name = "Revisar alteração" });
        await review.FocusAsync();
        await review.PressAsync("Enter");
        var confirmation = Page.GetByRole(AriaRole.Dialog, new() { Name = "Confirmar alteração" });
        await Expect(confirmation).ToBeVisibleAsync();
        await Expect(confirmation.Locator(":focus")).ToHaveCountAsync(1);
        await Page.Keyboard.PressAsync("Escape");
        await Expect(confirmation).ToBeHiddenAsync();
        await Expect(review).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
        await Expect(editor).ToBeHiddenAsync();
        await Expect(trigger).ToBeFocusedAsync();
    }

    [Test]
    public async Task Select_AllowsTabToReachTheNextControl()
    {
        var trigger = Page.Locator("[data-testid='select']");
        await trigger.FocusAsync();
        await Page.Keyboard.PressAsync("Tab");

        await Expect(Page.Locator("[data-testid='autocomplete'] input")).ToBeFocusedAsync();
    }

    [Test]
    public async Task Select_SupportsListboxKeyboardNavigation()
    {
        var trigger = Page.Locator("[data-testid='select']");
        await trigger.FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");

        await Expect(trigger).ToHaveAttributeAsync("aria-expanded", "true");
        var activeId = await trigger.GetAttributeAsync("aria-activedescendant");
        Assert.That(activeId, Is.Not.Null.And.Not.Empty);
        await Expect(Page.Locator($"#{activeId}")).ToHaveAttributeAsync("role", "option");

        await Page.Keyboard.PressAsync("Enter");
        await Expect(trigger).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(trigger).ToContainTextAsync("Sudeste");

        await Page.Keyboard.PressAsync("ArrowDown");
        await Page.Keyboard.PressAsync("Escape");
        await Expect(trigger).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(trigger).ToBeFocusedAsync();
    }

    [Test]
    public async Task Tabs_UseAssociatedPanelsRovingTabindexAndArrowKeys()
    {
        // Scoped to the classic SUITabs demo: the page also renders a
        // SUISlidingTabs demo, and an unscoped [role=tab] matches both.
        var tabs = Page.Locator(".sui-tabs [role='tab']");
        await Expect(tabs).ToHaveCountAsync(3);
        var first = tabs.Nth(0);
        var second = tabs.Nth(1);

        var firstId = await first.GetAttributeAsync("id");
        var firstPanelId = await first.GetAttributeAsync("aria-controls");
        Assert.That(firstId, Is.Not.Null.And.Not.Empty);
        Assert.That(firstPanelId, Is.Not.Null.And.Not.Empty);
        await Expect(Page.Locator($"#{firstPanelId}")).ToHaveAttributeAsync("role", "tabpanel");
        await Expect(Page.Locator($"#{firstPanelId}")).ToHaveAttributeAsync("aria-labelledby", firstId!);
        await Expect(first).ToHaveAttributeAsync("tabindex", "0");
        await Expect(second).ToHaveAttributeAsync("tabindex", "-1");

        await first.FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(second).ToBeFocusedAsync();
        await Expect(second).ToHaveAttributeAsync("aria-selected", "true");
        await Expect(second).ToHaveAttributeAsync("tabindex", "0");
        await Expect(first).ToHaveAttributeAsync("tabindex", "-1");
        await Expect(Page.Locator($"#{firstPanelId}")).ToBeHiddenAsync();
        await Expect(Page.Locator(".sui-tabs [role='tabpanel']:visible")).ToContainTextAsync("Konfigurationseinstellungen");

        await Page.Keyboard.PressAsync("End");
        await Expect(tabs.Nth(2)).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Home");
        await Expect(first).ToBeFocusedAsync();
    }

    [Test]
    public async Task Autocomplete_SupportsComboboxKeyboardNavigation()
    {
        var input = Page.Locator("[data-testid='autocomplete'] input");
        await input.ClickAsync(); // Fill's input event is unreliable on WebKit.
        await input.PressSequentiallyAsync("s");

        await Expect(input).ToHaveAttributeAsync("aria-expanded", "true");
        await Expect(Page.Locator("[data-testid='autocomplete'] [role='option']")).Not.ToHaveCountAsync(0);
        var firstActiveId = await input.GetAttributeAsync("aria-activedescendant");
        Assert.That(firstActiveId, Is.Not.Null.And.Not.Empty);

        await Page.Keyboard.PressAsync("ArrowDown"); // End only moves the caret.
        var lastActiveId = await input.GetAttributeAsync("aria-activedescendant");
        Assert.That(lastActiveId, Is.Not.Null.And.Not.Empty);
        await Page.Keyboard.PressAsync("Enter");
        await Expect(input).ToHaveAttributeAsync("aria-expanded", "false");
        await Expect(input).Not.ToHaveValueAsync(string.Empty);

        await input.PressAsync("ControlOrMeta+a"); // Enter left the pick behind.
        await input.PressSequentiallyAsync("s");
        await Expect(input).ToHaveAttributeAsync("aria-expanded", "true");
        await Page.Keyboard.PressAsync("Escape");
        await Expect(input).ToHaveAttributeAsync("aria-expanded", "false");
    }

    [Test]
    public async Task Tooltip_WorksWithoutOpeningSelectOrRail()
    {
        var anchor = Page.Locator("[data-testid='tooltip']");
        await anchor.ScrollIntoViewIfNeededAsync();
        await Page.WaitForTimeoutAsync(100);
        await anchor.HoverAsync();

        await Expect(Page.Locator("[role='tooltip']")).ToContainTextAsync("Descrição disponível");
        await Expect(Page.Locator("[role='tooltip']")).ToHaveAttributeAsync("aria-hidden", "false");
    }

    [Test]
    public async Task InteropModules_HandleMultipleInstancesRemovalAndRecreation()
    {
        await Page.GotoAsync(new Uri(new Uri($"{BaseUrl.TrimEnd('/')}/"), "interop").ToString(),
            new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-interop-ready]")).ToBeVisibleAsync();

        var tooltipA = Page.Locator("[data-testid='tooltip-a']");
        var tooltipB = Page.Locator("[data-testid='tooltip-b']");
        await tooltipA.HoverAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToContainTextAsync("Tooltip A");
        await tooltipB.HoverAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToContainTextAsync("Tooltip B");
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToHaveCountAsync(1);

        var railTriggers = Page.Locator(".sui-rail-trigger");
        await railTriggers.Nth(0).FocusAsync();
        await Expect(Page.Locator(".sui-rail-flyout").Nth(0)).ToBeVisibleAsync();
        await railTriggers.Nth(1).FocusAsync();
        await Expect(Page.Locator(".sui-rail-flyout").Nth(0)).ToBeHiddenAsync();
        await Expect(Page.Locator(".sui-rail-flyout").Nth(1)).ToBeVisibleAsync();

        await Page.Locator("[data-testid='select-a']").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Page.Locator("[data-testid='select-a']")).ToHaveAttributeAsync("aria-expanded", "true");

        var scriptResources = await Page.EvaluateAsync<string[]>(
            "performance.getEntriesByType('resource').map(entry => entry.name).filter(name => name.endsWith('.js') || name.includes('.js?'))");
        Assert.That(scriptResources.Any(url => url.Contains("SUISelect.", StringComparison.Ordinal)
            && new Uri(url).AbsolutePath.EndsWith(".razor.js", StringComparison.Ordinal)), Is.True);
        Assert.That(scriptResources.Any(url => url.Contains("SUITooltip.", StringComparison.Ordinal)
            && new Uri(url).AbsolutePath.EndsWith(".razor.js", StringComparison.Ordinal)), Is.True);
        Assert.That(scriptResources.Any(url => url.Contains("SUINavGroup.", StringComparison.Ordinal)
            && new Uri(url).AbsolutePath.EndsWith(".razor.js", StringComparison.Ordinal)), Is.True);
        Assert.That(scriptResources.Any(url => url.Contains("/sufficit-ui.js", StringComparison.Ordinal)), Is.False);

        await Page.Locator("[data-testid='toggle-instances']").ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToHaveCountAsync(0);
        await Expect(Page.Locator(":popover-open")).ToHaveCountAsync(0);

        await Page.Locator("[data-testid='toggle-instances']").ClickAsync();
        await Page.Locator("[data-testid='tooltip-a']").HoverAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToContainTextAsync("Tooltip A");
    }

    [Test]
    public async Task CollocatedModules_WorkUnderConfiguredBasePath()
    {
        var subpathUrl = Environment.GetEnvironmentVariable("SUI_CATALOG_SUBPATH_URL");
        if (string.IsNullOrWhiteSpace(subpathUrl))
        {
            Assert.Ignore("SUI_CATALOG_SUBPATH_URL is not configured.");
        }

        await Page.GotoAsync($"{subpathUrl!.TrimEnd('/')}/",
            new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        var firstTab = Page.GetByRole(AriaRole.Tab).Nth(0);
        await firstTab.FocusAsync();
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(Page.GetByRole(AriaRole.Tab).Nth(1)).ToBeFocusedAsync();
        var tabsModuleUrls = await Page.EvaluateAsync<string[]>(
            "performance.getEntriesByType('resource').map(entry => entry.name).filter(name => name.includes('SUITabs.') && new URL(name).pathname.endsWith('.razor.js'))");
        Assert.That(tabsModuleUrls, Is.Not.Empty);
        Assert.That(tabsModuleUrls.All(url => new Uri(url).AbsolutePath.StartsWith("/app/_content/", StringComparison.Ordinal)), Is.True);

        await Page.GotoAsync(new Uri(new Uri($"{subpathUrl!.TrimEnd('/')}/"), "interop").ToString(),
            new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-interop-ready]")).ToBeVisibleAsync();

        var tooltip = Page.Locator("[data-testid='tooltip-a']");
        await tooltip.HoverAsync();
        await Expect(Page.GetByRole(AriaRole.Tooltip)).ToContainTextAsync("Tooltip A");
        await Page.Locator("[data-testid='select-a']").FocusAsync();
        await Page.Keyboard.PressAsync("ArrowDown");
        await Expect(Page.Locator("[data-testid='select-a']")).ToHaveAttributeAsync("aria-expanded", "true");

        var moduleUrls = await Page.EvaluateAsync<string[]>(
            "performance.getEntriesByType('resource').map(entry => entry.name).filter(name => name.includes('_content/Sufficit.Blazor.UI/') && new URL(name).pathname.endsWith('.razor.js'))");
        Assert.That(moduleUrls, Is.Not.Empty);
        Assert.That(moduleUrls.All(url => new Uri(url).AbsolutePath.StartsWith("/app/_content/", StringComparison.Ordinal)), Is.True);
    }

    [Test]
    public async Task Dialog_MovesFocusInsideAndRestoresTheTrigger()
    {
        var trigger = Page.Locator("[data-testid='open-dialog']");
        await trigger.ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog);
        await Expect(dialog).ToBeVisibleAsync();

        Assert.That(await dialog.EvaluateAsync<bool>("dialog => dialog.contains(document.activeElement)"), Is.True);
        await Page.Keyboard.PressAsync("Escape");
        await Expect(dialog).ToBeHiddenAsync();
        await Expect(trigger).ToBeFocusedAsync();
    }

    [Test]
    public async Task Dialog_LocksThePageScrollWhileOpenAndGivesItBack()
    {
        var trigger = Page.Locator("[data-testid='open-dialog']");
        await trigger.ScrollIntoViewIfNeededAsync();
        var widthBefore = await Page.EvaluateAsync<double>("document.querySelector('[data-catalog-ready]').getBoundingClientRect().width");
        await trigger.ClickAsync();
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToBeVisibleAsync();

        // The module locks the page after the render that shows the dialog, so
        // the lock is awaited: asserting it at once raced on Firefox.
        await Page.WaitForFunctionAsync("getComputedStyle(document.documentElement).overflowY === 'hidden'");
        // The lost scrollbar is compensated: the page content keeps its width.
        var widthOpen = await Page.EvaluateAsync<double>("document.querySelector('[data-catalog-ready]').getBoundingClientRect().width");
        Assert.That(widthOpen, Is.EqualTo(widthBefore).Within(0.5));

        await Page.Keyboard.PressAsync("Escape");
        await Expect(Page.GetByRole(AriaRole.Dialog)).ToBeHiddenAsync();
        await Page.WaitForFunctionAsync(
            "document.documentElement.style.overflow === '' && document.documentElement.style.paddingInlineEnd === ''");
    }

    [Test]
    public async Task Dialog_TrapsForwardAndBackwardTab()
    {
        await Page.Locator("[data-testid='open-dialog']").ClickAsync();
        var dialog = Page.GetByRole(AriaRole.Dialog);
        var close = dialog.GetByRole(AriaRole.Button, new() { Name = "Fechar" });
        var confirm = dialog.GetByRole(AriaRole.Button, new() { Name = "Confirmar" });

        await confirm.FocusAsync();
        await Page.Keyboard.PressAsync("Tab");
        await Expect(close).ToBeFocusedAsync();

        await Page.Keyboard.PressAsync("Shift+Tab");
        await Expect(confirm).ToBeFocusedAsync();
        await Page.Keyboard.PressAsync("Escape");
    }

    [Test]
    public async Task Table_UsesScopedHeadersFullEmptyColspanAndGridRows()
    {
        var dataSection = Page.Locator("#data");
        var headers = dataSection.Locator(".sui-table").Nth(0).Locator("thead th");
        await Expect(headers).ToHaveCountAsync(3);
        Assert.That(await headers.EvaluateAllAsync<bool>(
            "elements => elements.every(element => element.getAttribute('scope') === 'col')"), Is.True);

        await Expect(dataSection.Locator(".sui-table").Nth(1).Locator("tbody td"))
            .ToHaveAttributeAsync("colspan", "3");

        var row = dataSection.Locator(".sui-table").Nth(0).Locator("tbody tr").Nth(0);
        await Expect(dataSection.Locator(".sui-table").Nth(0)).ToHaveAttributeAsync("role", "grid");
        await Expect(row).ToHaveAttributeAsync("tabindex", "0");
        await row.FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.Locator(".sui-snackbar")).ToContainTextAsync("Selecionado: API de autenticação");
    }
}

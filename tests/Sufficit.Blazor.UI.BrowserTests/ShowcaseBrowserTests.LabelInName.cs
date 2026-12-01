using System.Text.Json;
using Microsoft.Playwright;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>
/// WCAG 2.5.3 (Label in Name) over every catalogued component: when a control
/// shows text and also carries an <c>aria-label</c>, the label has to contain
/// that text. A label that replaces it makes the control announce something
/// other than what is on screen, and speech-input users cannot activate it by
/// the words they read. axe does not flag a label that is merely different.
/// </summary>
public sealed partial class ShowcaseBrowserTests
{
    private const string LabelInNameProbe = """
        () => {
            const normalize = text => (text || '').replace(/\s+/g, ' ').trim().toLowerCase();
            const visibleText = element => {
                const clone = element.cloneNode(true);
                clone.querySelectorAll('[aria-hidden="true"], svg, .sui-sr-only, [hidden]').forEach(node => node.remove());
                return normalize(clone.textContent);
            };
            const offenders = [];
            let examined = 0;
            const controls = document.querySelectorAll(
                'button[aria-label], a[href][aria-label], [role="button"][aria-label], [role="tab"][aria-label], [role="menuitem"][aria-label], [role="link"][aria-label]');
            for (const control of controls) {
                if (!control.closest('.all-components__preview') || !control.getClientRects().length) continue;
                const text = visibleText(control);
                // Symbols and counters ("×", "3") are not a readable label.
                if (text.length < 3 || !/[a-zà-ú]{3}/i.test(text)) continue;
                examined += 1;
                const label = normalize(control.getAttribute('aria-label'));
                if (!label.includes(text)) {
                    const owner = control.closest('.all-components__item')?.querySelector('h3')?.textContent.trim();
                    offenders.push(`${owner}: shows "${text}" but is labelled "${label}"`);
                }
            }
            return { examined, offenders: [...new Set(offenders)] };
        }
        """;

    [Test]
    public async Task AllComponents_VisibleTextIsPartOfTheAccessibleName()
    {
        await Page.GotoAsync($"{BaseUrl}?view=all", new() { WaitUntil = WaitUntilState.NetworkIdle });
        await Expect(Page.Locator("[data-all-components-ready]")).ToBeVisibleAsync();

        var result = await Page.EvaluateAsync<JsonElement>(LabelInNameProbe);
        var offenders = result.GetProperty("offenders").EnumerateArray().Select(item => item.GetString()).ToArray();

        // Guards the probe itself: a selector that matches nothing would pass forever.
        Assert.That(result.GetProperty("examined").GetInt32(), Is.GreaterThan(0),
            "The probe found no labelled control showing text; its selector no longer matches the catalog.");
        Assert.That(offenders, Is.Empty,
            "Controls whose aria-label hides their visible text:\n" + string.Join("\n", offenders));
    }
}

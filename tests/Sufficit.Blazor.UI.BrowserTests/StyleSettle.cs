using Microsoft.Playwright;

namespace Sufficit.Blazor.UI.BrowserTests;

/// <summary>
/// Waits until the page has stopped changing colour before it is measured.
/// </summary>
/// <remarks>
/// axe reads computed colours at one instant. A theme or viewport change
/// starts colour transitions, and a click leaves the pointer over the control
/// it pressed; a fixed pause is usually long enough and occasionally not.
/// When it is not, axe reports a contrast failure on a colour no theme
/// defines, such as the light primary over the dark hover surface (WebKit,
/// runs of 2026-12-01: a different test each time, green on rerun).
/// Waiting for the transitions themselves removes the guess.
/// </remarks>
internal static class StyleSettle
{
    private const string NoFiniteAnimationIsRunning = """
        () => new Promise(resolve => {
            const settled = () => document.getAnimations().every(animation => {
                if (animation.playState !== 'running') return true;
                const timing = animation.effect?.getComputedTiming?.();
                // Spinners and skeletons loop forever by design and do not
                // change which colours a text is drawn in.
                return timing?.iterations === Infinity;
            });
            const deadline = performance.now() + 5000;
            const check = () => {
                if (settled() || performance.now() > deadline) {
                    // Two frames so the last transition frame is committed.
                    requestAnimationFrame(() => requestAnimationFrame(() => resolve(settled())));
                    return;
                }
                requestAnimationFrame(check);
            };
            check();
        })
        """;

    /// <summary>
    /// Moves the pointer off any control, then waits for every finite CSS
    /// transition and animation to finish.
    /// </summary>
    public static async Task WaitForSettledStylesAsync(this IPage page)
    {
        await page.Mouse.MoveAsync(0, 0);
        var settled = await page.EvaluateAsync<bool>(NoFiniteAnimationIsRunning);
        if (!settled)
            throw new TimeoutException("CSS transitions were still running 5 s after the last interaction.");
    }
}

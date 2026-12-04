# Dialog keyboard focus and Lighthouse evidence

1. Completed — 2,760 consumer tests passed and 23 were skipped. The new dialog test failed on initial focus in Chromium.
2. Completed — The focus regression and stacked dialog test passed on Chromium, Firefox and WebKit.
3. Completed — Required timing, size and count evidence is checked against the configured limits. Eight CLI cases cover incomplete and over-budget reports.
4. Completed — 1,518 SUI tests passed. The sibling suite passed before and after the change (2,760 passed and 23 skipped). The Chromium paint measurement test passed.

The initial-focus regression failed on Chromium at c05e3fd. With the fix,
initial focus reached the first available button, Shift+Tab wrapped to the
last one, Tab returned to the first, and Escape restored focus to the opener.
These checks and the existing stacked-dialog test passed on all three engines.

The Lighthouse 12.8.2 [previous build](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47014009938)
reported resource-summary rows and omitted the performance-budget audit.
The gate now checks the measured bytes, request counts and timings against
the [committed budgets](../../eng/lighthouse-budget.json). The workflow
serves the publish output so transfer measurements include its compressed
static assets. The local report scored 1.00 in all four categories with
24,948 stylesheet bytes across four requests and 146,766 bytes in total.

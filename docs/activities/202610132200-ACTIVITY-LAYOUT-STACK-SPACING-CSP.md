# SUIStack.Spacing sob CSP — 13/10/2026

Checkout Sufficit revealed that `SUIStack.Spacing="4"` rendered `style="gap: var(--sui-space-4)"`, but the production CSP ruled out this style. Chrome calculated `gap: normal` and actual distance of 0 px between children.

`SUIStack` now uses CSS classes for 0–6 values and leaves `Style` only for explicit consumer statements. The 3 default value continues to match 12 px. Contract tests have been updated to require classes, absence of inline style generated and preservation of `Style`; Before the correction, three tests failed.

Validation: `npm run build:css` and `npm run check:css` passed; bundle 59.390 bytes gross, 10.894 gzip and 9.528 Brotli, within the current limits. The library suite passed with 960 tests. Checkout has been compiled and published with the new library; the Chrome tablet measured 16 px of `gap` and effective distance in widths of 1280 px and 390 px. The gross limit of the CSS script was 2 bytes margin for the next change; any new selector requires reviewing the budget or reducing the bundle.

# Linear-inspired discrete theme — 2026-09-24 19:43 -03

## Objective

Save as reusable preset of the Sufficit.Blazor.UI the approved visual direction for the composer Genius: less obvious structure, focus without external halo and actions with own contrast.

## Initial State

`SUITheme.Light`/`Dark` were public presets. Fields, selectors and checkboxes were focused on `Primary` and the `PrimarySoft` halo; There were no tokens for focus. The window kept its presets independent.

## Entrega

- Added `SUITheme.LinearInspiredLight` and `LinearInspiredDark`, opt-in, with own palettes, neutral surfaces and contained shadows.
- Added `SUIPalette.Focus` and `SUILayout.FocusShadow`, published as `--sui-focus-color` and `--sui-focus-shadow`. Fallback maintains exactly the previous visual behavior of existing themes.
- Fields, selectors and checkboxes began to consume the focus tokens. In the new preset, the field has 2 px visual contour and no external halo; the other controls preserve keyboard indicator.
- Without providing, the styles retreat directly to the current primary of the document. This keeps the dark fallback correct even when `.theme-dark` is nested.
- Updated `DESIGN.md`, [Contract theme](../DESIGN-THEMES-LINEAR-INSPIRED.md), provider's guide, bundle and compatibility copies.
- Genius SVGs remain their own; were not replaced by Linear icons.

## Decisions and references

- [View View Linear](https://linear.app/now/behind-the-latest-design-refresh): Inspiration for discrete separators and auxiliary controls without copying your brand or palette.
- [W3C Focus Appearance](https://www.w3.org/WAI/WCAG22/Understanding/focus-appearance): the contour preserves focus area. In the color comparison defined by the CSS, the clear focus has approximate ratio of 3,22:1 against the previous strong edge; the dark, approximately 3,1:1. That doesn't replace auditing the entire screen.
- `PrimaryAction` separate from `Focus` keeps the filled action readable.

## Validation

- `npm run build:css` and `npm run check:css`: passed; bundle 56.711 B gross / 10.455 B gzip / 9.109 B Brotli, within the repository budget.
- `dotnet test tests/Sufficit.Blazor.UI.Tests/Sufficit.Blazor.UI.Tests.csproj`: 895 tests have passed. Public API Baseline has been updated to the four new members.
- Preview rendered with the actual CSS in modes [claro](/mnt/workspaces/sufficit/tmp/sui-theme-preview/light.png) e [escuro](/mnt/workspaces/sufficit/tmp/sui-theme-preview/dark.png).
- The local Genius package was published with the SUI project of this tree; the installed CSS has the same hash as the source bundle.

## Limits

Optional preset; doesn't change the default theme or the display. Local work, no NuGet package, PR or push. The policy of choice and persistence claro/escuro remains the responsibility of the consumer host.

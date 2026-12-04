# Design consolidation — V3: reduced central movement policy

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `sui-foundations.css` (central policy), 11 CSS files (peripheral blocks removed), `StyleContractTests`.

## Problema

`prefers-reduced-motion` was treated block by block: 11 files covered their own selectors and any new component was born out of politics by forgetfulness. Switch, select, drawer and nav had already been left out before previous point corrections.

## Implementado

- Single policy in `sui-foundations.css`:
  - `.sui-root *` covers the contents under the provider;
  - `[class*="sui-"]` covers components without supply and surfaces ported to `document.body` (tooltips), which always carry class `sui-*`.
  - Forced statements (`duration: .01ms`, `iteration-count: 1`) are deliberate: CSS scoped loads later and cannot return movement to those who requested less.
- Preserved documented exception: pending button spinner (`animation-duration: 2.4s`, infinite iteration) is progress feedback, not decoration.
- 11 peripheral blocks removed (global and scoped), including those missing total coverage.
- `StyleContractTests`:
  - `ReducedMotion_IsCentralizedInFoundations` — no other authorial CSS may declare `prefers-reduced-motion`;
  - `!important` scan now ignores comments (prose is not rule) and sanctions only the duração/iteração statements of central policy.

## Validation

- `node scripts/build-css.mjs`: passou (raw=56652, gzip=10487, brotli=9173).
- `dotnet test tests/Sufficit.Blazor.UI.Tests`: 903 passed, 0 failed.

## Next steps

V4/V5/V7: duração/easing tokens, token-derived control radius and size scale navigation.

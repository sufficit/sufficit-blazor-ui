# Design consolidation — V4/V5/V7: motion tokens, control radius and nav on the system

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `sui-foundations.css` (tokens), navigation (3 modules), transient feedback, portals, popover, sliding tabs, drawer.

## Problema

- Duration and easing were inseparable: `--sui-transition` was the combined string `160ms cubic-bezier(...)`. Modules that needed "only duration" invented literal (`120ms ease`, `220ms cubic-bezier(...)`, `var(--sui-transition-duration, 200ms)` with magical fallback).
- The button beam lived as a factor `calc(var(--sui-radius) * 1.25)` in the CSS of buttons — a consumer who changed the base ray depended on this hidden factor.
- Navigation was the only family outside the size range: `min-height: 50px`, `padding: 11px 14px`, 48px targets repeated in literals.

## Implementado

**V4 — decomposed motion tokens** (`sui-foundations.css`):
- `--sui-dur-fast: 120ms`, `--sui-dur: 160ms`, `--sui-dur-slow: 280ms`
- `--sui-ease` (default) and `--sui-ease-enter` (input with smooth overshoot)
- `--sui-transition`/`--sui-transition-slow` have seen composite shortcuts from atomic tokens
- `--sui-transition-duration` maintained as aliases for the delay in drewer visibility and consumer overrides
- Migrados: tooltip do portal (120ms→fast/enter), toast (220ms→slow/enter), snackbar (180ms→dur), dialog (160ms→dur), popover (120ms→fast), painel das sliding tabs (240ms→slow)
- Loops kept literal by documented decision: spinner (.7s/1.4s), shimmer (1.4s), and the slider-signature movement tabs (380ms/320ms with own overshoot)

**V5 — navigation on scale**:
- `--sui-nav-item-h: 48px` e `--sui-nav-item-h-nested: 40px` em foundations
- Nav Item: `min-height 50px → var(--sui-nav-item-h)` (48px, the value the rail already used), `padding 11px 14px → var(--sui-space-3) var(--sui-space-4)`
- Rail/flyout: 48px literais → token; `border-radius: 14px` → `var(--sui-radius-lg)`

**V7 — control radius**:
- `--sui-radius-control: calc(var(--sui-radius) * 1.25)` em foundations; botões consomem o token

**Contrato** (`StyleContractTests.MotionDurations_Easings_AndControlShape_ComeFromTokens`):
- declared and consumed tokens;
- no literal duration in `transition`/`animation` statements outside the list of documented exceptions (progress loops and motion-signature).

**Byte budget** (`FileSizeBudgetTests`): 56 High Bundle Raw Ceiling KiB to 59.136 B following the documented headroom rule (57.400 measured × 1,03) — the cost of exchanging literals for `var()`.

## Validation

- `node scripts/build-css.mjs`: passed (raw=57400, gzip=10567, brotli=9224 — within the `AssetBudgetTests` budgets).
- `dotnet test tests/Sufficit.Blazor.UI.Tests`: 904 passed, 0 failed.

## Next steps

Final stage P0: dark parity CSS×C# (V6), inline style guard (L2) and icon aliases (P5).

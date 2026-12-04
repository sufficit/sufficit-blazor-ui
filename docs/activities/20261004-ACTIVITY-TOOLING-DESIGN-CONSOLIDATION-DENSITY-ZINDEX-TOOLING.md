# Design consolidation — F1/F4 + L1/L4: cascade density, z-index/FsField thematizable, .editorconfig and documented scripts

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `sui-foundations.css`, `SUILayout`, `SUITypography`, `SUIThemeCssWriter`, display (density), `DesignTokenContractTests`, asset budgets, `.editorconfig`, `scripts/README.md`.

## Background

Last step of the scan prioritized by the 2026-10-04 evaluation. Three findings:

- **F1** — density was not systemic: `Dense` existed as a parameter in `SUIList`/`SUITable`/`SUIAppBar`, and the display pretended global density overwriting `ControlHMd` (32px/40px) — a single control, not the system.
- **F4** — `--sui-z-dropdown…tooltip` (7 tokens) and `--sui-fs-field` existed only in the author CSS: outside the `SUILayout`/`SUITypography` model, outside the `SUIThemeCssWriter`, which the consumer would be in trouble with.
- **L1/L4** — without `.editorconfig` at the root; `scripts/` mix `.mjs` and `.py` without explaining which runtime covers what.

## Changes

1. **F1 — density as cascaded token** (`sui-foundations.css`, `SUILayout`):
   - `--sui-density-scale: 1` published in `:root`; consumer (or any
     subtree) overlaps `0.8` and the entire system presses together.
   - `--sui-control-h-sm/md/lg` and `--sui-control-px-sm/md/lg` now drift
     via `calc(Npx * var(--sui-density-scale))` — no CSS autoral **e** nos
     defaults do `SUILayout` (uma única fonte da regra).
   - `SUILayout.DensityScale` (string, default `"1"`) + writer publica
     `--sui-density-scale` junto dos demais tokens.
   - **Navigation touch areas are literal** (`48px`/`40px`):
     non-scale density accessibility floor — documented in CSS,
     in the model and stored by test (`DoesNotContain … nav-item-h: calc(`).
   - Showcase: `ShowcaseTheme` exchanges the `ControlHMd = 32px/40px` override for
     `DensityScale = "0.85"/"1"`, e o snippet gerado pelo `ThemeEditor`
     passa a mostrar o token certo.

2. **F4 — z-index and FsField in the theme model** (`SUILayout`, `SUITypography`, `SUIThemeCssWriter`):
   - `SUILayout.ZDropdown/ZSticky/ZDrawer/ZBackdrop/ZModal/ZToast/ZTooltip`
     (defaults 1000–1600, espelhando o CSS autoral).
   - `SUITypography.FsField` (default `.8125rem`) — the token that a consumer
     with its own typography more need to reach, today unreachable.
   - Writer publica os 8 tokens novos.

3. **L1 — `.editorconfig`**at the root: charset/EOF/indentação per file family (4 cs/razor/py spaces; 2 css/json/mjs/yml), file-scoped namesspaces, `using` with `System` first, `var` preferred — nothing but code**já**; Now publishers and agents agree for free.

4. **L4 — `scripts/README.md`**: papel de cada runtime (Node = pipeline de CSS/Lighthouse; Python = catalog and release), regra de bolso no fim.

## New contracts

- `DesignTokenContractTests`:
  - `DensityToken_ScalesControlSizing_InFoundationsAndTheme` — token existe,
    deriva alturas/paddings, nav fica literal, modelo publica e defaults C#
    derivam igualmente.
  - `StackingOrder_AndFieldFontSize_AreThemeableTokens` — writer emite os 7
    z-index and `--sui-fs-field`. The authored CSS remains the source.

## Budget (headroom rule ×1,03)

- Bundle measured: **59,213 / 10,877 / 9,490 B** (raw/gzip/brotli) — the cost of the six `calc(...var(--sui-density-scale))`.
- `build-css.mjs` raw: 59,136 → **59,392** (gzip/brotli follow the ceilings).
- `FileSizeBudgetTests` raw: 59,136 → **61,184** with measured comment.
- `AssetBudgetTests` already had headroom (60,928/11,264/9,984) — untouched.

## Editing Incident (transparent)

An `fs_edit` with wrong anchor briefly corrupted `DesignTokenContractTests.cs` (entered the new test in the middle of the body of the `MotionDurations…`). Repaired by script with uniqueness assertions before any test runs; Final file with 198 lines, within the budget of 400, and the suite passed in the first execution after repair.

## Validation

- Unit suite: **928/928** (was 926; +2 contract tests).
- `Sufficit.Blazor.UI.Demos`, `Sufficit.Blazor.UI.Showcase`, `Sufficit.Blazor.UI.BrowserTests`: builds verdes, 0 warnings.
- Regenerated `eng/PublicApiBaseline.txt`: +9 properties (`DensityScale`, 7×`Z*`, `FsField`).

## Not done (outside the scope of this wave)

- F5 (convergence snackbar/toast + pause hover WCAG 2.2.1) — requires timer verification, evaluation asks for separate steps.
- P3 (generics `TValue`/`TItem`) — source break window to plan.
- `dotnet format --verify-no-changes` in the IC — assessment proposal to monitor `.editorconfig`; add in pipeline own change.

# Post-merge CI for reduced motion, package compatibility, and visual baselines

**Data:**2026-10-05**Branch:** `main` (after merge `afe00b4` of consolidation wave)

## Background

The push of the merge fired the complete IC — which did not run on the consolidation worktree (only bUnit + build there). Three classes of failure appeared, all caused by the wave itself:

## 1. `prefers-reduced-motion` as `.01ms` broke state contracts

**Sintomas:**
- `ReducedMotion_DisablesComponentAnimationsAndTransitions` (chromium/firefox/ webkit): `animationName` do `.sui-progress-circular` still reported `sui-spin` instead of `none`.
- 6× `Button*` of the display (pages.yml): `hover == pressed` — the color change was never observed.

**Cause:**the centralized policy (V3) used `transition-duration/.01ms !important`. Under emulation (`EmulateMediaAsync(ReducedMotion.Reduce)`), a transition of ~0 ms still returns the** pre-change value** when read in the same frame of the new state — `getComputedStyle` sees the starting value of the active transition. The test read `hover`, pressed (`Mouse.Down`), read `pressed`... and saw the hover again.

**Correction:**`transition: none !important; animation: none !important` (no SUI script listens `transitionend`/`animationend` — checked by grep, then `none` is safe). The exception of the pending spinner came back for**shorthand** (`animation: sui-btn-pending-spin 2.4s linear infinite !important`), because the universal lock now zeros *todos* the shorthand longhands; last only `animation-duration` does not restore name/iteration. Test contracts (`DesignTokenContractTests`, `StyleContractTests`) updated to the new form.

**Local validation:** catalog on 5180 → green motion test; showcase published + http.server on 5286 → the green 6 tests `Button*`.

## 2. Pack: ApiCompat rejected deliberate breaks

`CP0001` (6 types `T`→`TValue`/`TItem`), `CP0002`/`CP0006` (`Add(string severity…)` removed, `SUITone` overload added) against `2.26.918.1935` baseline. Cracks documented in CHANGELOG and internal baseline, but the pack gate validates against the published **package**. Generated `src/CompatibilitySuppressions.xml` (`ApiCompatGenerateSuppressionFile`) with the exact 8 suppressions; Local `dotnet pack` passes.

## 3. Visual Baselines: 2 legitimate drift px

`catalog-light-desktop.png` 5466 → 5468 px height: density tokens (`calc()`) change real metrics. Recapture follows the sanctioned channel: `workflow_dispatch` with `update-baselines=true` → job `baseline-refresh` opens PR with screenshots for review.

## Lesson

UI work in worktree needs to validate **os browser tests** before merge in main — bUnit alone does not cover cascata/emulação of media. The IC of branch would have taken this; Direct merges don't have that network.

**State:** corrections committed in main; basislines recaptured via workflow and merged by PR review.

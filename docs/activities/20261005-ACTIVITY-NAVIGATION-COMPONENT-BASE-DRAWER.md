# Design consolidation — P1: SUIDrawer closes single base

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Last component off base. Postponed from the Layout lot for having code-behind + interop JS (focus trap, backdrop, responsive mode).

## Decisions

- Base swapped only in the statement: `.razor` wins `@inherits SUIComponentBase` and code-behind loses the duplicate parameters `Class`/`Style`/`AdditionalAttributes` (canonical names identical to those of the base — no aliases required, no API breaks).
- The root `aside` already applied `style="@StyleValue"` (concatenating `--sui-drawer-width` with the consumer `Style`) and splattava `AdditionalAttributes`; nothing changes in the markup beyond the origin of the parameters.
- With this commit, **All 72 components of `src/Components/` inherit from `SUIComponentBase`** (check: in `eng/PublicApiBaseline.txt` only `SUIComponentBase` — the base itself — and `SUIThemeProvider`, theme provider in `Themes/`, outside the scope of component families).

## Log Correction

The note and CHANGELOG of the Forms lot (`0392963`) prematurely claimed that the batch closed the 100%. Incorrect — Drawer was still hanging. The two files have been fixed in this commit.

## Validation

- Unit Suite 933/933; clean build; catalogue regenerated.
- Baseline de API: `SUIDrawer` migra para `SUIComponentBase`.

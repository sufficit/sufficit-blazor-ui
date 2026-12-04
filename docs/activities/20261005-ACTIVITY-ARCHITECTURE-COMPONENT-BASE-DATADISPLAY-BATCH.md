# Design consolidation — P1: DataDisplay family in SUIComponentBase

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Fourth takes the progressive migration to `SUIComponentBase` (pilots in `20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-COMPONENT-BASE.md`, Layout in `20261005-ACTIVITY-LAYOUT-COMPONENT-BASE-LAYOUT-BATCH.md`, Actions in `20261005-ACTIVITY-ARCHITECTURE-COMPONENT-BASE-ACTIONS-BATCH.md`). Fourteen components of the DataDisplay family — the largest family so far, including the two who still published `UserAttributes` legacy (`SUITd`/`SUITh`).

## Decisions

- **`SUITd`/`SUITh`:** the pair of cells in the table was the last of the family with `Dictionary<string, object?> UserAttributes` capturing unmatched. Turned `[Obsolete]` + `MergeLegacyAttributes` bridge into `OnParametersSet` (`SUILink` standard); the markup splatta `AdditionalAttributes` in the same `td`/`th`.
- **`Style` comes true:** only `SUIAvatar` published `Style` before; in the others arrived by chance by catch-all (`SUIList` was able to document this) or did not arrive (`SUIListItem`, `SUITableEmpty`, `SUITd`, `SUITh`, `SUIText` via AddMultipleAttributes overwriting). Now everyone's root applies `style="@Style"`; `SUIText` concatenates with the `ColorStyle` parameter that the `Color` parameter produces.
- **New splat points:** `SUIListItem` and `SUITableEmpty` did not capture anything (an `id=` consumer crashava in runtime). Both now splattam `AdditionalAttributes` at the root.
- **`SUITableEmpty`:** replaced manual concatenation (`$"sui-table-empty sui-width-full {Class}"`) with `EffectiveClass("sui-table-empty sui-width-full")`.
- **`SUIIcon`:** preserved the `CssClass` parameter (public, used by consumers); the `svg` class is now `CssClass + Class` of the base, and the attribute remains omitted when both empty as before.
- **Frozen List** (`NamingConventionTests`): unchanged — `[Obsolete]` aliases of `SUITd`/`SUITh` still expose `UserAttributes`.

## Validation

- Unit Suite 933/933; Building's clear.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 14 migrate from `ComponentBase` to `SUIComponentBase`.
- local chromium browser: catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

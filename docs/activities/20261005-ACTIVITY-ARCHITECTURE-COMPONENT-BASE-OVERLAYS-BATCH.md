# Design consolidation — P1: Overlays family in SUIComponentBase

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Seventh takes from progressive migration to `SUIComponentBase` (pilots in `20261004-…-component-base.md`; Layout/Actions/DataDisplay/Feedback/ Navigation in 2026-10-05 notes). Five components of the Overlays family, including the dialogue host with focus trap in JS.

## Decisions

- **`SUIDialogHost`:** root overlay (`.sui-dialog-overlay`) was a fixed `div` without any customization surface. Now uses `EffectiveClass("sui-dialog-overlay")` + `Style` + canonical splat. The dialogue panel (`.sui-dialog.sui-card`) remains untouched — it is the structure of the system, the consumer should not use it by accident.
- **`SUIConfirmDialog`/`SUIDecisionDialog`:** are fragments of content rendered within the `DynamicComponent` of the host, without own root element. They inherit the basis for the consistency of the family (surface available if they ever need it), without splashing on the markup.
- **`SUIPopover`/`SUITooltip`:** the only two in the family with `UserAttributes` legacy capturing unmatched. `[Obsolete]` + `MergeLegacyAttributes` Bridge in `OnParametersSet` (`SUILink` standard); the canonical splat goes to the same element as before (the `span` anchor).

## Validation

- Unit Suite 933/933; Building's clear.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 5 migrate from `ComponentBase` to `SUIComponentBase`.
- local chromium browser: catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

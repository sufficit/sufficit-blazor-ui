# Design consolidation — P1: family Forms complete; 100% at base

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Eighth takes from progressive migration to `SUIComponentBase` (pilots in `20261004-…-component-base.md`; Layout/Actions/DataDisplay/ Feedback/Navigation/Overlays in 2026-10-05 notes). Eight components remaining Forms. **Correction:** the first version of this note (and CHANGELOG) claimed that the lead completed 100% of the base — incorrect: the `SUIDrawer` (code-behind + interop JS, postponed since the Layout lot) was still in `ComponentBase`. It is migrated in the immediately following commit, which closes the coverage in 100% of `src/Components/`.

## Decisions

- **`SUIAutocomplete`/`SUIDateField`/`SUINumericField`:** `UserAttributes` legacy (captured unmatched) turned bridge `[Obsolete]` + `MergeLegacyAttributes` within the `OnParametersSet` that already existed (configuration of the `SUIFieldBinding`). The fate of canonical splat is the same element as before: root of autocomplete, trigger of date field, input of numeric.
- **`SUIFormGrid`:**had `IReadOnlyDictionary<string, object?>? AdditionalAttributes` own parameter (type different from base). Removed in favour of `Dictionary` from base.**This type change is a deliberate API break** (the public getter changes signature) and has been deleted in `src/CompatibilitySuppressions.xml` (CP0002, next commit) — the same mechanism used for previous deliberate breaks. Process Note: local package validation (`dotnet pack | grep`) hid the CP0002 error because ApiCompat runs AFTER creating packages; I.C. just exposed him. Local validation now checks out.

  ApiCompat green because the change is only declaration (the inherited parameter keeps the same name; the type changed from `IReadOnlyDictionary` to `Dictionary`, which the pack accepts by implicit attribution of dictionary expressions in markup Razor).
- **`SUISwitch`/`SUIChoiceCard`:** already canonical; They just removed the duplication.
- **`SUISwitchButton`:** renders an internal `SUIButton` and nothing else — `Class`/`Style`/splat are passed on to the internal button (the consumer root is the button).
- **`SUISelectItem`:** registration component in `SUISelect` (without own markup); inherits the basis for consistency of the family.

## Validation

- Unit Suite 933/933; Building's clear.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 8 migrate from `ComponentBase` to `SUIComponentBase`.
- local chromium browser: catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

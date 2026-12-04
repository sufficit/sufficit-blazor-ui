# Design Consolidation — P1: SUIComponentBase Actions family

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Third takes the progressive migration to `SUIComponentBase` (pilots in `20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-COMPONENT-BASE.md`, batch Layout in `20261005-ACTIVITY-LAYOUT-COMPONENT-BASE-LAYOUT-BATCH.md`). Four components of the Actions family: `SUIButton`, `SUIIconButton`, `SUILoadingButton` and `SUICopyToClipboard`. With this lead, `Actions` gets 100% at the base.

## Decisions

- **`UserAttributes` legacy:** the three buttons published `Dictionary<string, object?> UserAttributes` with unmatched capture. the alias `[Obsolete]` + `MergeLegacyAttributes` in `OnParametersSet` (`SUILink` standard) preserves current consumers; the markup splatta `AdditionalAttributes` in the same element as before (`<button>`/`<a>`/root).
- **`SUICopyToClipboard`:** already declared `Class`/`Style`/`AdditionalAttributes` with canonical names — migration removed only duplication (herd from base). No aliases necessary.
- **Fridged List** (`NamingConventionTests.LegacyUserAttributes…`) follows with the 17 names: the alias `[Obsolete]` still exposes `UserAttributes` publicly, so the test continues to go unedited — the list will only shrink when the aliases are removed in the break window.
- **Catalogue:** the inherited parameters now appear documented (the base has XML docs); `UserAttributes` marked `deprecated: true` on all three buttons.

## Validation

- Unit Suite 933/933; built `-warnaserror` clean.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 4 components migrate from `ComponentBase` to `SUIComponentBase`.
- Local chromium navigator (previous wave reading): catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

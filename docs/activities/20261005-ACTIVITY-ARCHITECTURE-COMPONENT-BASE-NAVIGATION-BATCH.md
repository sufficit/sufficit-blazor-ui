# Design Consolidation — P1: SUIComponentBase Navigation family

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Sixth takes the progressive migration to `SUIComponentBase` (pilots in `20261004-…-component-base.md`; Layout/Actions/DataDisplay/Feedback in 2026-10-05 notes). Eight components of the Navigation family, including the `SUINavGroup` with code-behind and rail flyout interop.

## Decisions

- **`SUINavGroup`:** base exchanged in the code-behind (`ComponentBase, IAsyncDisposable` → `SUIComponentBase, IAsyncDisposable`) and the `.razor` (`@inherits SUIComponentBase`, required for both parties to agree — CS0263 otherwise). `UserAttributes` legacy turned bridge `[Obsolete]` + `MergeLegacyAttributes` within the existing `OnParametersSet` (which already managed the local state of `Expanded`); the rail mode now applies `Style` and splat on the root (`.sui-rail-group`), the non-rail already splattava on `nav`.
- **`SUINavLink`:** beyond the `[Obsolete]` bridge of `UserAttributes`, the explicit `Attributes` parameter was PRESERVED: it has different deliberate destination — it goes to the internal interactive element (`<a>`/`<NavLink>`/`<span>`/`<button>`), not to the root wrapper. The canonical splat (`AdditionalAttributes`) remains in the wrapper.
- **`SUITabs`/`SUISlidingTabs`:** removed `Class`/`AdditionalAttributes` duplicated; win `Style` at the root (did not publish).
- **`SUITabPanel`/`SUISlidingTabPanel`:** inherit `Class` from the base — without change of behavior, as the parent component is `panel.Class` when mounting the active panel (`PanelClass`).
- **`SUIFilterScope`/`SUIFilterTree`:** logic components (cascade), without root element; inherit the base by the consistency of the family, without splat in the markup.
- **Catalogue Manager:** `partial class … : SUIComponentBase` is the third form of inheritance (in addition to `@inherits SUIComponentBase` and `SUINotificationHostBase<…>`); `generate-catalog.py` regex now covers all three, otherwise `CatalogMetadataTests` failed for `SUINavGroup`.

## Validation

- Unit Suite 933/933; Building's clear.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 8 migrate from `ComponentBase` to `SUIComponentBase`.
- local chromium browser: catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

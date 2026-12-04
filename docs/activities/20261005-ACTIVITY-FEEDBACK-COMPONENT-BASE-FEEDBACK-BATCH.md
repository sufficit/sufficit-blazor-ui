# Design Consolidation — P1: Family Feedback on SUIComponentBase

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Fifth takes the progressive migration to `SUIComponentBase` (pilots in `20261004-…-component-base.md`, Layout/Actions/DataDisplay in 2026-10-05 notes). Eleven components of the Feedback family, including the shared engine `SUINotificationHostBase` and the two hosts that use it.

## Decisions

- **`SUINotificationHostBase` inherits from `SUIComponentBase`:** hosts (`SUISnackbarHost`, `SUIToastHost`) did not declare `Class`/`Style` or capture unmatched. With the single base change, both expose the inherited surface and apply `Class`/`Style`/splat to the root element (`.sui-snackbar-host` / `.sui-toast-host`).
- **Legacy:** `SUIToast` and `SUIStatusBanner` had `Dictionary<string, object?> UserAttributes` capturing unmatched. They saw `[Obsolete]` + `MergeLegacyAttributes` (`SUILink` standard). The `SUIToast` also exchanged manual `class="sui-toast sui-toast--x @Class"` concatenation with `EffectiveClass(...)`.
- **`SUIStatusBadge`:** never accepted `Class` (`Classname` ignores the consumer); now uses `EffectiveClass` and wins `Style`/splat at the root.
- **`SUISkeletonLoader`:** manual concatenation `class="sui-skeleton-loader @Class"` replaced by `EffectiveClass`; wins `Style` and splash.
- **`SUIEmptyState`:** idem (`string.IsNullOrWhiteSpace(Class) ? …` → `EffectiveClass("sui-empty")`), now with `Style` at the root.
- **Catalogue Manager:** `scripts/generate-catalog.py` only followed `@inherits SUIComponentBase` when attaching the inherited parameters; with hosts inheriting via `SUINotificationHostBase<…>` the `CatalogMetadataTests.Catalog_DocumentsEveryPublicComponentParameter` failed (`SUISnackbarHost missing: AdditionalAttributes, Class, Style`). The regex now covers both forms of inheritance.

## Validation

- Unit Suite 933/933; Building's clear.
- `generate-catalog --check` idempotent (73 components) + `check-catalog-examples.py` compiling the 73 standalone examples.
- `check:css` within the budget (raw 59.138 B).
- Pack + `validate-package.sh` (ApiCompat contra 2.26.918.1935 + smoke consumer net10.0 em root e pathbase) verdes.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): 11 + `SUINotificationHostBase` migrate from `ComponentBase` to `SUIComponentBase`.
- local chromium browser: catalog + subpath + visual 59/59 baselines; static displaycase 110/110.

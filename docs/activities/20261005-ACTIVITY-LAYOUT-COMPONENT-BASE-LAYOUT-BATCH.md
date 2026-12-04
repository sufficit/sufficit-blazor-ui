# Design consolidation — P1: SUIComponentBase Layout batch

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Second take of progressive migration to `SUIComponentBase` (the first, of 8 pilots, is in `20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-COMPONENT-BASE.md`). Thirteen family components Layout: `SUIAppBar`, `SUICard`, `SUICardHeader`, `SUICardContent`, `SUICardActions`, `SUIContainer`, `SUIDivider`, `SUIGrid`, `SUIItem`, `SUILayout`, `SUIPageHeader`, `SUISpacer`, `SUIStack`. `SUIDrawer` is for the next batch (code-behind + interop JS, larger migration).

## Decisions

- **New splat points:** `SUIAppBar`, `SUIStack`, `SUIGrid`, `SUILayout` and `SUIDivider` did not capture unmodeled attributes (`id=` style crashava in runtime, the same accident as `SUIContainer` already documented). On the basis, all receive `@attributes="AdditionalAttributes"` at the root — new behavior, additive and aligned to the rest of the system.
- **Family Card:** the `Attributes` dictionary (did not capture unmatched, was passed explicitly) turned aliases `[Obsolete]` in the `SUILink` standard: merge via `MergeLegacyAttributes` in `OnParametersSet`, canonical wins. Tested in `AttributeForwardingTests` (legged bridge + canonical path).
- **`SUIDivider`:** previously concatenated `class="sui-divider @Class"` in hand — zero-margin reset disappeared when the consumer passed `Class`. Now uses `EffectiveClass("sui-divider")`; the contract assertion in `StyleContractTests` was updated to the canonical form.
- **Public API Baseline:** regenerated with `SUI_UPDATE_PUBLIC_API=1` (`ComponentBase → SUIComponentBase` heritage in 13); `Class/Style/AdditionalAttributes` statements leave the concrete class and remain accessible via base). Green pack against published package baseline.

## Validation

- `dotnet build` solution with 0 warnings/0 errors; Unitary suite 933/933.
- `generate-catalog.py --check` and `check-catalog-examples.py`: 73 components.
- `validate-package.sh`: ApiCompat + smoke consumer net10.0 verdes.
- Navegador (chromium, local): Catalog+Accessibility 37 ? (visual baselines compared against `docs/baselines/catalog` — without pixel drift, as expected for a migration without visual change) and static Showcase 52 ✔.

## Next steps

Migrate `SUIDrawer` and DataDisplay/Feedback/Navigation/Overlays families in batches per family, shrinking the window until the frozen aliases are removed.

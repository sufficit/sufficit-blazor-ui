# Design consolidation — v3 break window: main plan and unlock

**Data:** 2026-10-07 **Branch:** `main`

## Scope

Two jobs in a single shift: (1) the main was red since `d97e206` (`SUIExpansionPanel`) — diagnosis and correction; (2) recording of the plan of the next major break window with contract locks — the pending that closed the P1/F2/F3 wave.

## Red Main: the copy of the catalog did not compile

**Symptoma.** In `d97e206` check-runs, `Component tests` and `build` jobs (Component showcase) failed with `SUIExpansionPanelExample.razor(7,64): error CS1525: Invalid expression term ')'`. Green Firefox/webkit/pack/Lighthouse — the failure was only in the steps that compile the *copy source* from the catalog.

**Cause root.** The example used

```razor
<SUITextField T="string" Label="Base URL" Value="https://api.example.com" />
```

With explicit `T="string"`, the `Value` parameter is `TValue?` — the Razor compiler treats the value of the attribute as **raw expression**, not literal: `https:` turns label, `//` opens comment and the expression dies on `)`. The `check-catalog-examples.py` job materializes exactly this source in a temporary project (`/tmp/sui-examples-*`) with `-warnaserror`, so the Demos example page never went through that compiler — only the copied catalog. The failure did not appear in the original push because this job runs in the IC, not local.

**Correction** (`878d5bd`): literal as explicit expression — `Value=@("https://api.example.com")` — in the demo example and the regenerated `catalog.json`. `check-catalog-examples.py` reproduced and validated locally: 74 examples compile.

## Adjusted CSS Transfer Ceiling

The `SUIExpansionPanel` (insulated CSS + catalog page) led to the transfer of CSS measured in Chromium CI to 111.900 B, above the 108 KiB (`TransferredBytes_StayWithinBudget` failed only in chromium, in the first run of the `878d5bd`). High ceiling for 113 KiB by house rule (measured × 1,03 = 115.257 → 113 KiB), with date and reason in the test itself — precedent of 2026-09-13/23 settings. Revalidated locally against the published catalogue: `PerformanceBudget` 5/5.

## v3 break window plan

[The typographical review record](202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md) would inventory what comes out in the next major:

- **21 pontes de atributos** `UserAttributes`/`Attributes` → `SUIComponentBase.AdditionalAttributes` (Actions ×4, DataDisplay ×2, Feedback ×2, Forms ×5, Layout ×4 com merge, Navigation ×2, Overlays ×2);
- **2 legacy overloads** string severity (`ISuiSnackbar`, `ISuiToast`) → `SUITone`;
- **decisions within the window:** internal typographical defaults (`SUIDrawer`, `SUIPagination`, `SUIStat`, `SUITableEmpty`) — migration changes peso/tamanho, requires recapture of visual baselines through the sanctioned channel — and the future of the Material family (criteria: usage scan in consumers);
- **outside window:** family Material is not removed; `SUISelectItem.Value` follows `object?` per drawing.

Running mechanics in order (consumer sweep → unique removal → regenerate official baseline/catálogo/supressões → typographical defaults → `PackageValidationBaselineVersion` bump → CHANGELOG in *Removed (breaking)*) with explicit output gates.

## Travas

`BreakingWindowContractTests` (4 contracts in the unit suite): Every `[Obsolete]` of `src/` is a listed bridge (exact count 21+2), every component bridge points to `AdditionalAttributes`, every service bridge to `SUITone`, and the plan keeps Material and `SUISelectItem.Value` out of the window. No new bridge enters — or leaves — in silence.

## Validation

- Unit suite: 960/960 (`dotnet test`, exit 0 checked).
- `generate-catalog.py --check`: idempotente; `check-catalog-examples.py`: 74 exemplos compilam.
- `build-css.mjs --check`: raw 59.138 / gzip 10.853 / brotli 9.473, within the script budgets.
- `PerformanceBudgetBrowserTests` local (chromium, catalogue published): 5/5.
- IC of the green main after the adjustment of the ceiling.

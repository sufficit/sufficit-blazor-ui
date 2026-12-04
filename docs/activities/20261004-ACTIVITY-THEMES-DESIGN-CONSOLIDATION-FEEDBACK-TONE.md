# Design consolidation — P4: SUITone in snackbar/toast + single normalizer

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `ISUISnackbar`, `ISUIToast`, `SUISnackbarService`, `SUIToastService`, new internal `SUIToneNormalizer`, samples and tests.

## Background

**P4**of the evaluation: the two transitory feedback services accepted loose `string severity` ("info"/"success"/"warning"/"danger"), maintained the historical synonym `"error"` and**duplicated** the `"error"→"danger"` normalization in `SUISnackbarService.cs` and `SUIToastService.cs`. The rest of the library uses typed enums (`SUITone` already existed for badges, banners and alerts) — minus the two feedback services.

## Changes

1. **`SUIToneNormalizer` (new, `src/Services/SUIToneNormalizer.cs`, internal)** — single point of rule:
   - `Parse(string?)`: history bridge — `"success"`/`"warning"`/
     `"danger"`/`"error"`→`SUITone` correspondente; neutro, vazio e
     unknown → `Info` (**feedback surfaces do not define**
     CSS neutral variant: no `sui-snackbar--neutral` or
     `sui-toast--neutral`; o snackbar tem apenas info/success/warning/danger
     e o toast info/success/warning/error).
   - `Slug(SUITone)`: slug CSS (`info`/`success`/`warning`/`danger`),
     mapping `Neutral`→`info` for the same reason.

2. **Interfaces and services**— typed overload `Add(message, SUITone tone, …)` as preferred path; the `string severity` signature remains as**bridge DIM default `[Obsolete]`** (compiles and delegates to the normalizer; will be removed in a future major). The implementation of the services is now unique by service, without duplicate standardisation.

3. **Migrated consumers** — `DemoBase.Alert` (Demos) and tests (`RenderContractFeedbackTests`, `CopyToClipboardTests` — `RecordingSnackbar` now records `SUITone`). The string bridge test was maintained on purpose with `#pragma warning disable CS0618`, pinning that `"Error"` continues to normalize for `"danger"` slug.

4. **Saved contracts** — `eng/PublicApiBaseline.txt` regenerated: the two `Add` overloads (tip and bridge) appear in both services and interfaces; entry records (`SUISnackbarEntry.Severity`, `SUIToastEntry.Severity`) follow `string` slug to not break hosts or consumers who read entries.

5. **CHANGELOG** — *Changed* section of `[Unreleased]` documents the preferred overload, the behavior of `Neutral`, the obsolete bridge and the unique normalizer.

## Validation

- Library: `dotnet build` — 0 wars, 0 errors (warnings like errors).
- Unitary Suite: **926/926** (was 924; +1 new `Neutral`→slug `info`; +2 liquid includes the rename of the string bridge that won its own case).
- `Sufficit.Blazor.UI.Demos`, `Sufficit.Blazor.UI.Showcase` and `Sufficit.Blazor.UI.BrowserTests`: green builds, 0 warnings (no internal consumer uses more the string form outside the bridge test).

## Not done (next steps)

- **F5** (internal conversion of hosts into a single service + break in hover/focus, WCAG 2.2.1 requirement) stayed out of this commit — the evaluation calls for timer verification before, and the P4 already changed public surface; separate keeps the revision window small.
- P3 (generics `TValue`/`TItem`), F1/F4/L4 remain pending in the order of the evaluation.

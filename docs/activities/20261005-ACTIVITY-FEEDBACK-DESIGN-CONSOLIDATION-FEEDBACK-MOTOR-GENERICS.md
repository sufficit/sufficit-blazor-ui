# Design consolidation — F5/P3: Single feedback engine + TValue/TItem generics

**Data:**2026-10-05**Branch:**`work/design-consolidation`**Scope:** `docs/evaluations/EVALUATION-CONSUMERS-2026-10-04-GENIUS.md` assessment (F5, P3)

## F5 — Shared snackbar and toast engine

**antes:** `SUISnackbarHost` and `SUIToastHost` duplicated the same machine — roof list, `Task.Delay` up to `ExpiresAt`, dismiss, teardown with `CancellationTokenSource` — and neither paused the stopwatch under hover/foco ( WCAG 2.2.1 accessibility gap pointed out in the evaluation).

**After:** `SUINotificationHostBase<TEntry>` (public to satisfy Razor accessibility in hosts) centralizes fila/expiração/dismiss/teardown and pause requirement:

- each entry lives in a state `Slot` (`Paused`, `Remaining`, `Countdown` CTS linked to lifetime, `Wake` TCS);
- `Pause(id)` freezes the chronometer saving the remaining time; `Resume(id)` resumes **from the remaining time**, recalculating `ExpiresAt` (not from scratch);
- the `RunAsync` loop exactly a wait for iteration — delay until the deadline (stopping) or indefinite wait released only by resume/teardown — without polling;
- `SUIToast` won `OnPause`/`OnResume` (hover/foco in its own toast); Snackbar applies the handlers directly to the entrance.

Public `ISUISnackbar`/`ISUIToast` interfaces and `Add` signatures have not changed. bUnit tests (`RenderContractFeedbackTests`) cover pause per hover and focus on both hosts, proving that the message survives beyond the deadline while paused and disappears shortly after the resume.

## P3 — Generics consistentes

`SUISelect`/`SUITextField`/`SUINumericField`/`SUIAutocomplete`: `T` → `TValue` (value components); `SUITable`/`SUITableSortLabel`: `T` → `TItem` (collections). Marked in the evaluation as deliberate source break, open window on this wave: Regenerated `eng/PublicApiBaseline.txt` (`SUISelect`0:TValue`` etc.), All `T="…"` markup in samples, docs, and the README was migrated. The README example also dropped the stray `T="string"` attribute on the non-generic `SUISelectItem`.

`NamingConventionTests.GenericComponents_UseValueOrItemTypeParameterNames` prevents the next genetic component from reintroducing a loose `T`.

## Validation

- Unitary suite: **933/933** green (929 + 3 of pausa/resume + 1 of Naming).
- Full Solution `dotnet build` (`Sufficit.Blazor.UI.slnx`): 0 Errors, 0 Warnings.
- Regenerated component catalogue (73 components); `generate-catalog.py`).
- Public API Baseline revised via `SUI_UPDATE_PUBLIC_API=1`.

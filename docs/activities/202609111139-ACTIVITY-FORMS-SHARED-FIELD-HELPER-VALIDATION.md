# Shared auxiliary text — implementation and blocked publication

Request: dropdown and textbox must have exactly the same auxiliary text, with the current TextField as reference; the pattern should evolve together, allowing customization by applications.

## Implementation delivered

Commit `900f42d27844146a24c83d0e8f38133320773324`, sent to main.

The exception of `SUITextField.razor.css` was removed and taken to the global `.sui-field__helper` rule in `src/styles/sui-foundations.css`. TextField, Multiline, Select, Autocomplete, NumericField and DateField share 92% capture (11,04px in default), upper margin zero and field gap (4px in default). Color, italics, recoil and aria-describedby preserved; Error messages remain independent. Application CSS can change helpers in a single rule without competing with TextField isolation.

Documentation: `docs/DESIGN-LAYOUT-VISUAL-HIERARCHY.md`. Demo Select received helper; catalog generated updated. The capture screen was located in `sufficit-blazor/src/Features/Sales/Pages/RecurringItem.razor`: already uses Select/TextField SUI and reference to the local project, without specific CSS required for this adjustment.

## Local evidence

- Shared CSS: 54.738 B gross / 10.095 gzip / 8.828 Brotli, within existing limits; Synchronized legacy artifacts.
- `dotnet build Sufficit.Blazor.UI.slnx -c Release -warnaserror`: seven projects, zero avisos/erros.
- `FieldHelperBrowserTests`: 12 approved scenarios (Chromium/Firefox/WebKit, 1280/390px, SUIThemeProvider claro/escuro). Six types of field by scenario; source and distance equality, aria-describedby, multiline helper and joint customization for 14px + 6px margin (final distance 10px).
- Real captures inspected in `/tmp/sui-shared-helpers`.
- Local visual references recaptured after intentional rhythm change; later normal comparison approved, without changing tolerances.
- catalogue and independent examples verified; git diff --check approved.

## Confirmed publication block

Full suite: 603 approved, two size failures. They are pre-existing to the task (previous HDH 1ebc3ae):

- Aggregated JavaScript: 9.495 B Brotli > 9.216 B limit. No JS has been altered.
- Previous isolated CSS: 27.544 B > 26.624 B limit. This correction reduces to 27.372 B, still above the limit.

The previous `34522027493` pipeline already failed the component test. The new `34611340632` pipeline confirmed the same two flaws and skipped the job deploy. There was no publication of the window, NuGet release or deploy of the consumer sufficit-blazor. The budgets have not been raised, and no gate has been disabled. Helper correction is in main; the release of the window remains pending until the excess of the previous assets is resolved.

References:
- https://github.com/sufficit/sufficit-blazor-ui/commit/900f42d27844146a24c83d0e8f38133320773324
- https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34611340632

The block was later resolved and the window was published; See [conclusion record](202609111805-ACTIVITY-RELEASE-SHARED-FIELD-HELPER-PUBLISHED.md). Temporary local server closed by PID inspected.

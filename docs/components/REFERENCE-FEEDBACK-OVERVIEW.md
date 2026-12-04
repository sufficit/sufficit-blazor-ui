# Feedback

Inclui Alert, EmptyState, ProgressLinear, Skeleton, Snackbar, StatusBanner, StatusBadge, Toast e ToastHost.

**When using Alert is a hierarchy decision, not style.** A warning that only changes the color of the text is not a warning: it disappears in the scan and does not exist for those who do not distinguish the tones. Promoting is shaping — frame, icon, isolation — and promoting everything does not promote anything. The reading criteria and scale are in [DESIGN-VISUAL-HIERARCHY.md](../DESIGN-LAYOUT-VISUAL-HIERARCHY.md).

Use `ToneValue` (`SUITone`) in Alert/StatusBadge and `ColorValue` in Progress. Old string/object bridges remain obsolete until v2. Alert differentiates tone by icon, text, background, and even edge — without sideband. Progress uses `transform: scaleX()` and clamp values in 0–100. Spinner, toast, skeleton, snackbar, dialog and progress respect `prefers-reduced-motion`.

`SUIProgressCircular` reuses the spinner rules of `SUILoadingButton`, for both to spin the same. The root is `role="progressbar"`: in `Indeterminate` omits `aria-valuenow/min/max`; in the determined mode, `Value` is clamped in 0–100 and draws an SVG arc. `LoadingIcon` changes the undetermined glyph, `SpinDirection` reverses the direction, `ColorValue` and `SizeValue` follow the other components. `AriaLabel` is mandatory when spinner is the only indication of activity.

`SUISkeletonLoader` renders placeholders by `Type` (`SUISkeletonType.Text` standard, Card, Circle or Table); `Rows` (3 standard) is valid for Table and `Size` (48px standard) for Circle. They're just `div`s, without own ARIA attributes.

`SUIPendingChangesBar` is an `section` with `role="region"` and `AriaLabel` (defending changes standard); `Title` and `Description` are `role="status"` with `aria-live="polite"`. The `OnSave` (`SaveText`) button is fixed; `OnCancel` (`CancelText`) only appears when there is delegate. `Disabled` disables both.

`SUISnackbarHost` must exist once in the interactive root, with `AddSufficitUI()` registered. It signs `ISUISnackbar.OnEnqueue`: `Add`, `Info`, `Success`, `Warning` and `Error` (`danger` Severity) enter a region `aria-live="polite"`/`aria-atomic`, each entry as `role="status"` with "Close" button. Saves up to five entries, discarding the oldest, and removes each when winning `durationMs` (4000 standard).

`SUIToastHost` follows the same installation contract (one instance at the root, `AddSufficitUI()` registered), but for notifications **assertives**: each entry is an `SUIToast` with `role="alert"`/`aria-live="assertive"`, reserved for outcomes that require immediate attention — failures, above all; The rest is still in snackbar politice. It signs `ISUIToast.OnEnqueue`: `Add`, `Info`, `Success`, `Warning` and `Error` (standardized `error` Severity for `danger`; the others are put in tiny). Tone icon: `✓` success, `ⓘ` info, `⚠` for warning/danger. Toast is more intrusive than snackbar, so the stack is smaller:
maximum three entries, discarding the oldest, each removed when winning `durationMs` (6000 standard). `ActionLabel`/`OnAction` (`Add` parameters) render an action button — e.g. "Try again" — and the toast closes after calling callback.

## SUIExpansionPanel: mounted content and extra header

`KeepContentMounted="true"` keeps the body in the DOM when collected (search the page, tests, preserved state), hidden by the native attribute `hidden` and referenced by `aria-controls`. `HeaderContent` shows a status badge next to the title; stays inside the header button, so it cannot contain interactive elements.

When an `SUIPendingChangesBar` is visible, the snackbar appears at the top to keep Salvar/Cancelar accessible. Without the bar, keep the lower standard position.

`SUIProgressLinear.Indeterminate` represents work without known percentage, without `aria-valuenow`. The animation uses translation and has partial static alternative with reduced movement. Provide `AriaLabel` to name the task. `SUITable.LoadingLabel` and `SUIDataTable.LoadingText` pass that name to the indicator.

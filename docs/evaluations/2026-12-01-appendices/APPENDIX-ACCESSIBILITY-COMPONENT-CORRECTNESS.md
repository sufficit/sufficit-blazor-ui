# Sufficit.Blazor.UI — component correctness and accessibility audit

- Repository: `/mnt/sufficit/sufficit-blazor-ui`, revision `01f6953`
- Date: 2026-12-01
- Method: read-only source audit. Nothing was built, run, or executed in a browser or with assistive technology. Every finding below was traced in the code at the cited lines; where the failure additionally depends on browser or screen-reader behaviour that was not executed, the finding says **"runtime unverified"**.
- Source of truth: code only. Project documentation (README, docs/, DESIGN.md, CHANGELOG, skills, earlier evaluations) was not read. XML doc comments were treated as claims.
- All paths are relative to `src/`.

## Coverage

| Area | Depth |
|---|---|
| `Components/Forms` (all razor, code-behind, css, js) | Read fully |
| `Components/Overlays` (all) | Read fully |
| `Components/Navigation` (all) | Read fully |
| `Services`, `Utilities/SUIFieldBinding`, `SUIFormValue`, `SUIValidationScope`, `SUIComponentBase`, `ServiceCollectionExtensions`, `wwwroot/sui-style.js`, lib module | Read fully |
| `Layout/SUIDrawer` (+js), `Feedback/SUINotificationHostBase`, hosts, `SUIToast`, `SUIExpansionPanel`, `SUIAlert`, `SUIPendingChangesBar` | Read fully |
| `DataDisplay/SUITable`, `SUIDataTable`, `SUIPagination`, `SUITableSortLabel`, `SUITh`, `SUITd`, `SUIAudioPlayer`, `SUIRecordTable`, `SUIChip`, `SUIListItem`; `Actions/SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUIClickLoading`, `SUICopyToClipboard` | Read with doc comments filtered out (contract level) |
| Shared CSS: foundations, select/listbox, text-field, checkbox, switch, portals, dialog-host, autocomplete, table-responsive; partial greps of buttons, chip, navigation, toast, snackbar | Read |
| **Not audited**: `Themes/*`, `Artwork/*`, remaining `Layout/*` (AppBar, Card*, Grid, Stack, Section, PageHeader…), `SUIStat`, `SUITimeline*`, `SUIAvatar`, `SUIText`, `SUIIcon*`, `SUIList`, `SUITableEmpty`, `SUIEmptyState`, `SUIProgress*`, `SUISkeletonLoader`, `SUIStatusBadge`, `SUIStatusBanner` (first 35 lines only), `SUILink`, `SUIActionGroup`, `SUIFilterScope/Tree` (read, no findings) | — |

`src/styles/*` and `src/wwwroot/styles/*` are byte-identical (`diff -rq` clean), so CSS citations use `styles/`.

Severity scale: **Critical** = data loss/security/cross-tenant leak; **High** = a mainstream scenario is broken or silently wrong, or a WCAG A/AA failure on a default path; **Medium** = edge-case defect or AA failure with a workaround; **Low** = polish, robustness, consistency.

No Critical finding was verified.

---

## 1. Findings by component

### 1.1 SUINavGroup / SUINavLink (rail and collapsible navigation)

**N1 — High — static event shared by every circuit** — `Components/Navigation/SUINavGroup.Rail.cs:42` (declaration), `:54` (raise), `SUINavGroup.razor.cs:31` (subscribe in `OnInitialized`), `Rail.cs:85-95` (handler).
`private static event Action<SUINavGroup>? RailFlyoutOpened` is process-wide. Every `SUINavGroup` instance (root or nested, rail mode or not) subscribes; `OpenFlyout()` raises it on every `pointerenter` and `focusin`.
Failure: on InteractiveServer, user A hovering a rail icon invokes `OnAnotherRailFlyoutOpened` on every nav group of every connected user. Any other user's open flyout is closed. The handler mutates the foreign component's fields (`_flyoutOpen`, `_flyoutCloseCts.Cancel()`) on A's thread before `InvokeAsync` marshals only the render — a data race across circuits. Cost is O(all nav groups on the server) per hover.
Remedy: replace the static event with a per-layout coordinator object cascaded by the rail host (same shape as the existing `SUINavAccordionScope`, `SUINavGroup.razor.cs:281-303`), or a scoped service. Trade-off: the host layout must cascade one more value; no behavioural change within a circuit.

**N2 — High — rail flyout cannot be opened by touch; click closes a hover-opened flyout** — `Components/Navigation/SUINavGroup.razor:10-11, 18-19`; `SUINavGroup.Rail.cs:58-62, 110-120`.
`pointerenter` and `focusin` open; `click` toggles. For a touch pointer `pointerenter` fires immediately before `pointerdown`, so a tap produces open (pointerenter) → open (focusin) → **close** (click → `ToggleFlyout` sees `_flyoutOpen == true`). Every tap ends closed. A mouse user who hovers and then clicks also closes it and must leave and re-enter.
Runtime unverified (event order per Pointer Events spec, not executed).
Remedy: make click the only toggle for coarse pointers (ignore `pointerenter` when `PointerEventArgs.PointerType == "touch"`), and treat click-while-hover-open as "pin", not "close". Lands in `SUINavGroup.Rail.cs`.

**N3 — Medium — flyout has no keyboard dismissal and never closes on focus leaving** — `SUINavGroup.razor:7-30` (no `@onkeydown`, no `@onfocusout`); `Rail.cs:123-138` (close is scheduled only from `pointerleave`).
A keyboard user Tabs onto a rail trigger (flyout opens on focus), Tabs through and past it: the flyout stays open over the page until another flyout opens or navigation happens. No Escape handler exists in razor or `SUINavGroup.razor.js`. WCAG 1.4.13 (dismissible) and 2.4.11 (focus may be obscured).
Remedy: Escape closes and returns focus to the trigger; `focusout` with `relatedTarget` outside the group schedules the same close path the pointer uses.

**N4 — Medium — `role="menu"` on a container of links** — `SUINavGroup.razor:14, 24` (`aria-haspopup="menu"`, `role="menu"`); children are `NavLink` anchors and nested toggles without `menuitem` (`SUINavLink.razor:179-187`).
Screen readers announce a menu and switch to menu interaction, but no child has a menu role and no arrow-key handling exists. Remedy: disclosure navigation pattern — `aria-expanded` + `aria-controls` on the trigger, no `role="menu"`/`aria-haspopup`.

**N5 — Low — one `<nav>` landmark per group, nested** — `SUINavGroup.razor:60-64`. A sidebar with 15 groups exposes 15+ nested navigation landmarks; `aria-disabled` on `nav` is not a supported state. Remedy: `<div role="group" aria-label>`; keep a single `<nav>` in the drawer.

**N6 — Low** — toggle button without `type="button"` (`SUINavGroup.razor:65`); `SUINavLink.TabIndex` is declared and never used (`SUINavLink.razor:59`); `Ripple` is a dead parameter (documented as such, `SUINavGroup.razor.cs:181-182`); ForceLoad branch always `preventDefault`s the click, so Ctrl/Cmd+click cannot open a new tab, and sets no `aria-current` (`SUINavLink.razor:158-166`); a new `CancellationTokenSource` per hover-leave is never disposed (`Rail.cs:125-126`).

### 1.2 SUIAutocomplete

**A1 — High — displayed text and bound `Value` diverge after free typing** — `Components/Forms/SUIAutocomplete.razor.cs:224-238` (value cleared only when the text becomes empty), `:202-207` (text re-synced only when `Value` changes), hidden proxy `SUIAutocomplete.razor:37`.
Scenario: "Cliente" has *Acme* selected. The user types "Beta", does not pick an option (slow search, or tabs away), and submits. The screen shows "Beta"; `Value` and the hidden form input still carry *Acme*. Nothing reverts the text on blur and nothing clears the value on edit.
Remedy: one explicit policy in the component — on focus-out restore `_query` to the display string of `_observedValue` (strict mode, default), or clear the value on the first edit. Trade-off: strict mode needs a separate `AllowFreeText` contract for search-box use.

**A2 — Medium — Enter during IME composition selects the first result** — `SUIAutocomplete.razor.cs:297-339` (no `IsComposing` check; index 0 auto-activated at `:264`). The JS guard (`SUIAutocomplete.razor.js:6`) only skips `preventDefault`. CJK users confirming a candidate with Enter commit option 0. Remedy: ignore `Enter` when `KeyboardEventArgs.IsComposing`; consider not auto-activating index 0.

**A3 — Medium — no way to name the input without a visible label** — `SUIAutocomplete.razor:7` (`AdditionalAttributes` go to the wrapper `div`), `:23` (`aria-labelledby` only), `.razor.cs:154`. There is no `AriaLabel` parameter. A placeholder-only search box has no accessible name (WCAG 4.1.2). Every other field forwards attributes to the control; this one does not.
Remedy: forward attributes to the `<input>` (consistency with `SUITextField`), add `AriaLabel`.

**A4 — Low** — physical `right:` for the clear button and adornment while the padding is logical, wrong in RTL (`SUIAutocomplete.razor.css:3, 22`; `styles/sui-shared-autocomplete.css:10`); search exceptions are swallowed with no callback (`.razor.cs:270-276`); no `LabelContent`/`Optional`/`WarningText` parity with other fields.

### 1.3 SUIDateField

**D1 — High — the selected date is never exposed to assistive technology** — `Components/Forms/SUIDateField.razor:21-22, 31-33`; `SUIDateField.razor.cs:122-125`.
The trigger is a plain `<button>` whose `aria-labelledby` points only at the label (or `aria-label="Escolher data"`). `aria-labelledby` replaces name-from-content, so the date text inside the button is not part of the name and a button has no value. A screen-reader user hears "Data de nascimento, button, collapsed" whether the field is empty or holds a date (WCAG 4.1.2). `aria-required` (`:26`) is not a supported state on `role=button`.
Remedy: `aria-labelledby="{labelId} {valueId}"` with an id on the value span, and convey required in the label text or via a description. Trade-off: none.

**D2 — Medium — calendar stays open when focus leaves; then Escape is dead inside a dialog** — no `focusout` path in `SUIDateField.razor:42-51` or `SUIDateField.razor.js:108-128`; `Overlays/SUIDialogHost.razor.js:74`.
Tab out of the calendar footer: the top-layer popover remains open over the next fields. Escape is handled only while focus is inside the field. Inside `SUIDialogHost`, the dialog's Escape handler returns early while any `[popover]:popover-open` exists in the dialog, so Escape now does nothing at all until the user finds the date trigger again.
Remedy: close on `focusout` when `relatedTarget` is outside root and popover (the JS already knows both elements).

**D3 — Medium — "today" comes from the server clock** — `SUIDateField.razor.cs:114` (`DateTime.Today`). On InteractiveServer the highlighted day and the "Hoje" button use the server time zone. A server in UTC and a user in UTC−3 get tomorrow's date selected between 21:00 and midnight local.
Remedy: accept a `Today`/`TimeProvider` parameter or read the browser date once through the existing JS module.

**D4 — Medium — no typed entry and no month/year jump** — `SUIDateField.razor:52-64`. The only way to reach a 1980 birth date is 500+ previous-month clicks or Shift+PageUp ×46. Keyboard-operable but impractical; there is no text input alternative.
Remedy: editable text input with culture-aware parsing plus month/year selects in the header.

**D5 — Low** — weekday header row is a sibling of the `role="grid"` element, so its `role="row"`/`columnheader` have no grid context (`SUIDateField.razor:66-73`); out-of-month days are enabled buttons painted with `--sui-text-disabled` (2.57:1 on white, computed; `SUIDateField.razor.css:62`); built-in strings are pt/en only and the non-pt placeholder is always `mm/dd/yyyy` even for day-first cultures (`.razor.cs:150-161`); 42 day buttons with handlers are rendered per field while closed; `OnAfterRenderAsync` has no disposed guard (`.razor.cs:203-214`).

### 1.4 SUISlidingTabs

**S1 — High — tabs render blank on touch and narrow screens when a panel has no icon** — `Components/Navigation/SUISlidingTabs.razor.css:124-128` hides `.sui-sliding-tab__label` for `(max-width: 599.98px), (pointer: coarse)`; the icon is optional (`SUISlidingTabPanel.razor:19`, markup `SUISlidingTabs.razor:34-40`).
A text-only tab set shows empty pills on any phone, tablet, or touch-primary laptop. Sighted users cannot tell tabs apart; the `aria-label` only helps screen readers.
Remedy: hide the label only when the tab has an icon (`.sui-sliding-tab:has(.sui-sliding-tab__icon) .sui-sliding-tab__label`), or make `Icon` required when collapsing.

**S2 — Medium — arrow navigation stops at a disabled tab** — `SUISlidingTabs.razor:116-123, 125-144`. `HandleKeyDown` computes `index ± 1`, `Activate` returns for a disabled panel, and focus is requested on a disabled button. With tabs `[0, 1 (disabled), 2, 3]`, ArrowRight from 0 never reaches 2; only End then ArrowLeft does.
Remedy: skip disabled panels in a loop (same shape as `SUISelect.FindEnabledIndex`, `SUISelect.razor.cs:366-385`).

**S3 — Low** — no disposed guard and no exception handling in `OnAfterRenderAsync`, `_interop` reference never disposed (`SUISlidingTabs.razor:146-179`); arrows are not mirrored in RTL.

### 1.5 SUITabs (and shared registration pattern)

**T1 — Medium — component writes its own `ActiveIndex` parameter** — `Components/Navigation/SUITabs.razor:66, 90, 103, 112`; `SUITabs.Query.cs:40`. `<SUITabs ActiveIndex="1">` without `@bind`: any parent re-render re-supplies `1` (the `ChildContent` fragment forces `SetParameters`), snapping the user back to tab 1. Same pattern in `SUISlidingTabs.razor:85, 121`.
Remedy: keep an internal `_activeIndex`, adopt the parameter only when its supplied value changes — exactly what `SUINavGroup.OnParametersSet` already does (`SUINavGroup.razor.cs:41-52`). Extract that into a small shared "controlled/uncontrolled value" helper and use it in Tabs, SlidingTabs, SwitchButton, Popup, Drawer, FileUpload, DataTable, SUIForm.

**T2 — Medium — tab titles render one render behind** — header reads `panel.Text` during the parent's `BuildRenderTree` (`SUITabs.razor:27`), child panels receive new parameters afterwards, and `SUITabPanel` notifies the parent only in `OnInitialized` (`SUITabPanel.razor:35`). A title with a counter ("Parâmetros (2)" — the slug logic at `SUITabPanel.razor:25-33` shows this is an expected use) keeps showing the previous count until an unrelated render. Same in `SUISlidingTabs` (Text, Icon, Disabled).
Remedy: `SUITabPanel.OnParametersSet` reports a version to the parent, as `SUISelectItem` does (`SUISelectItem.razor:38-57`).

**T3 — Low** — panels are ordered by registration, not markup position, so a panel inserted conditionally in the middle appears last (`SUITabs.razor:81-95`); removing a panel before the active one silently shifts the active tab without raising `ActiveIndexChanged` (`:97-105`); `ActiveIndexChanged.InvokeAsync` is fire-and-forget (`:92, 113`); tabs are buttons, so under static SSR only the initial (or `?tab=`) panel is reachable.

### 1.6 SUISelect / SUISelectItem

**L1 — Medium — text item values are converted on select but not matched for display (doc/code mismatch)** — class doc `Components/Forms/SUISelect.razor.cs:9-10` ("item values are converted to it, with Guid parsed from text"); conversion `:387-420`; match `:159-161` (`Equals(item.Value, Value)`).
`<SUISelect TValue="int"> <SUISelectItem Value="1">` — the literal is the string `"1"`. Selecting raises `ValueChanged(1)` correctly, then `Equals("1", 1)` is false, so the trigger shows the placeholder and no option is marked selected. Same for a Guid given as text.
Remedy: normalise each item's value once through `TryConvertValue` at registration and compare typed values; or make `SUISelectItem` generic.

**L2 — Medium — inert without interactivity** — `SUISelect.razor:23-39` (button trigger), `SUISelect.Interop.cs:9-23`. Under static SSR the hidden input posts the initial value (`SUISelect.razor:109-112`) but the user cannot change it; there is no native `<select>` fallback. Same for `SUIAutocomplete`, `SUIDateField`, `SUITabs`, numeric steppers.
Remedy: render a native `<select name>` when no interactive renderer is attached (`RendererInfo.IsInteractive` in .NET 9+), upgrading to the custom listbox on hydration.

**L3 — Medium — menu does not close on outside click where buttons do not take focus on click** — closing relies on `focusout` only (`SUISelect.razor:12`, `.razor.cs:300-314`); `SUISelect.razor.js` has no outside-pointer handler and the popover is `manual`. Safari on macOS does not focus a button on click, so no `focusout` ever fires and arrow keys do not reach the trigger. Runtime unverified.
Remedy: add the outside `pointerdown` listener the date field already has (`SUIDateField.razor.js:108-115`), and focus the trigger on open.

**L4 — Medium — no typeahead** — `SUISelect.razor.cs:243-274` handles arrows, Home/End, Enter/Space, Escape only. A 200-option list requires 200 key presses; the native control it replaces has typeahead.

**L5 — Low** — options ordered by registration (`.razor.cs:181-198`), same issue as T3; `ChildContent` changes do not bump the item version (`SUISelectItem.razor:40-45`); `aria-controls` references a listbox that is not rendered while there are no items (`SUISelect.razor:30, 71`); no `Required`/`ReadOnly`; `OnAfterRenderAsync` has no disposed guard (`SUISelect.Interop.cs:9-56`).

### 1.7 SUISwitch / SUISwitchButton / SUICheckbox

**W1 — High (static SSR) — the switch never moves without a re-render** — visual state is the `sui-switch--on` class (`styles/sui-shared-switch.css:34-36`), set from `Value` (`Components/Forms/SUISwitch.razor:117`); there is no `:checked` rule. In a statically rendered form the native checkbox toggles and posts, the track does not move. `SUICheckbox` documents and fixed exactly this (`SUICheckbox.razor:20-24`, `styles/sui-checkbox.css:49-58`); the switch was left behind. The same mismatch appears interactively when the parent does not write the value back.
Remedy: drive the track from `.sui-switch__input:checked + .sui-switch__track`, keep the class as a consumer hook.

**W2 — Medium — forced-colors rules target selectors the markup never produces** — `styles/sui-foundations.css:386-387` use `.sui-switch__thumb` and `.sui-switch[aria-checked="true"]`; the thumb is `.sui-switch__track::after` and no `aria-checked` is rendered (`SUISwitch.razor:30-42`). On/off is likely indistinguishable in Windows High Contrast. Rendering outcome runtime unverified; the selector mismatch is verified.

**W3 — Low** — disabled switch has no visual state (no class in `SUISwitch.razor:114-119`, no `:has(:disabled)` rule); native checkbox without `role="switch"`; `AdditionalAttributes` land on the `<label>`, and with no `Label` there is no parameter to name the input (`SUISwitch.razor:30, 35`); `SUISwitchButton` writes its own `Checked` parameter (`SUISwitchButton.razor:46`) and its error span has no id/association (`:11`); `SUICheckbox` helper text is inside the `<label>` and also referenced by `aria-describedby`, so it is announced as name and description (`SUICheckbox.razor:28-34`); checkbox forced-colors checked state depends on the class only (`styles/sui-checkbox.css:96-98`).

### 1.8 SUITextField / SUINumericField

**F1 — Medium — decimal number inputs default to `step=1`** — `Components/Forms/SUINumericField.razor:28, 156-157` (`Step` null → attribute omitted); `SUITextField` with `InputType="number"` likewise. `EditForm` renders a `<form>` without `novalidate`, so the browser's constraint validation blocks submit for `1.5` ("nearest valid values are 1 and 2") before Blazor sees the event. `InputNumber` avoids this by emitting `step="any"` for fractional types. Runtime unverified.
Remedy: default `step="any"` when `TValue` is `decimal/double/float` and no `Step` is given.

**F2 — Medium — a nullable numeric `SUITextField` cannot be cleared** — `SUITextField.razor.cs:319-323` (`TryParseNumeric` returns false for empty text) reached from `:293-299`. With `TValue="int?"` and `InputType="number"`, deleting the text shows "Informe um valor válido." and the model keeps the old number while the box is empty. `SUINumericField` handles this correctly through `BindConverter` (`SUINumericField.razor:227-230`).
Remedy: treat empty as `default` when `default(TValue) is null`, as `TryParseTemporal` already does (`SUITextField.Temporal.cs:32`). Longer term: one shared `SUIValueParser<T>` for TextField and NumericField.

**F3 — Medium — `datetime-local`, `month`, `week`, and `date` with `DateTimeOffset` render blank** — `SUITextField.Temporal.cs:8-12` recognises only `date` (DateOnly/DateTime) and `time`; everything else falls to `Value?.ToString()` (`SUITextField.razor.cs:215`), a culture string the browser rejects.

**F4 — Low** — no `Required`/`ReadOnly` parameters and no `aria-required` (only through attribute splat); `Name` is never derived from `ValueExpression`, unlike `InputBase`, so SSR model binding needs a hand-written name (`SUITextField.razor.cs:98-100`); reveal toggle changes both its label and `aria-pressed` (`SUITextField.razor:57-59`); text-field error text has no live region while checkbox/switch use `role="alert"` (inconsistent); `Min`/`Max` are HTML hints only (`SUINumericField.razor:26-27`); custom stepper buttons hide the native spinner (`SUINumericField.razor.css:2-4`) and are dead without JS (`SUINumericField.razor:38-50, 84-91`); `WheelStep` with `ChangeOnWheel=false` calls `preventDefault` and so blocks page scroll over the focused field (`SUINumericField.razor.js:53-56`); `configure` is called through JS on every render (`SUINumericField.razor:91`).

### 1.9 SUIForm / SUIValidatedField / SUIFieldBinding

**V1 — Low — `SUIForm` writes its own `IsValid`/`IsTouched` parameters** — `Components/Forms/SUIForm.razor:59-60, 115-116`; the reset at `:59-60` does not raise the `*Changed` callbacks, so a bound parent keeps the stale value until the next publish.
No other defect verified: validator generations, cancellation and disposal are correct (see strengths).

### 1.10 SUIChoiceCard

**C1 — Medium — one validation message per card** — `Components/Forms/SUIChoiceCard.razor:42-45, 50`. Each card binds the same expression and renders its own `role="alert"` span: four options show and announce the error four times. No `aria-invalid`/`aria-describedby` on the radios.
Remedy: a `SUIChoiceGroup` (fieldset/legend, `role="radiogroup"`) that owns `Name`, the field binding and the single error; cards cascade from it.

**C2 — Medium — focus indicator below 3:1** — `SUIChoiceCard.razor.css:60-63, 192-195`: `outline: 3px solid color-mix(accent 30%, transparent)`. With the default primary `#2563eb` on white this is `#bed0f9`, 1.55:1 (computed). WCAG 1.4.11/2.4.7. Remedy: use `--sui-focus-ring` like every other control.

**C3 — Low** — `Name` is optional (`:93-95`); without it the radios are not a native group and arrow keys do not move between cards; success tile uses literal colours `#15745f`/`#dff3ee` (`.css:98-101`), not theme tokens.

### 1.11 SUIFileUpload

**U1 — Medium — single mode throws on an empty selection** — `Components/Forms/SUIFileUpload.razor.cs:95` reads `args.File`, which throws `InvalidOperationException` when the change event carries zero files. `InputFile` forwards every native `change`, including one that empties the list. An unhandled exception in an event handler terminates a Blazor Server circuit. Whether a given browser fires `change` on dialog cancel was not verified; the missing guard is.
Remedy: `if (args.FileCount == 0) { clear; return; }`.

**U2 — Low** — rejecting a file remounts the input via `@key` (`.razor.cs:83, 91, 99`; `SUIFileUpload.razor:8`), dropping keyboard focus to `<body>`; no `name` and no EditContext integration; writes its own `Value`/`Files` parameters (`.razor.cs:83, 88, 97`).

### 1.12 SUIDialogHost / SUIDialogService

**G1 — Medium — text-selection drag dismisses the dialog** — `Components/Overlays/SUIDialogHost.razor:11, 20`; `SUIDialogHost.razor.cs:37`. Dismissal listens to `click` on the overlay. Mouse-down inside the dialog and mouse-up on the backdrop dispatches `click` on the common ancestor (the overlay), bypassing the inner `stopPropagation`. A user selecting text in a field and overshooting loses the form.
Remedy: record `pointerdown` target and dismiss only when both down and up hit the overlay.

**G2 — Medium — focus trap uses a loose focusable query** — `SUIDialogHost.razor.js:26-30`: `button:not([disabled])` matches `tabindex="-1"` buttons (select options, calendar days) and elements inside closed popovers; only the element's own `hidden`/`aria-hidden` is checked. When the last match is not tabbable, Tab from the real last control is not intercepted and focus leaves the modal. Shift+Tab from the dialog container itself also escapes (`:98`, `dialog.contains(dialog)` is true). The drawer already has the correct filter (`Layout/SUIDrawer.razor.js:21-23`).
Remedy: one shared `sui-focus.js` exporting `tabbables(root)` used by dialog and drawer; better, a native `<dialog>.showModal()` which gives inert background, top layer and Escape for free.

**G3 — Medium — a second dialog destroys the first** — documented at `SUIDialogHost.razor.cs:12`, implemented `:83-87`. `ConfirmAsync` called from inside an edit dialog completes that dialog with `null` and unmounts its component, losing its state. Nested confirm-over-form is the common case.
Remedy: a stack in the host (render all, trap the top), which also removes race G4.

**G4 — Low — orphaned request under concurrent `ShowAsync`** — `SUIDialogHost.razor.cs:83-89`. With a dialog open, two requests arriving while `CloseInteropAsync` is awaited both capture the same `previous`; the first sets `_current = r1`, the second overwrites with `r2` without completing `r1`, whose `Result` never completes. Verified by trace; narrow trigger.

**G5 — Low** — no scroll lock and no `inert` on the background (`styles/sui-shared-dialog-host.css:5-15`; no body manipulation anywhere in JS); initial focus goes to the header Close button (`SUIDialogHost.razor.js:118-119`), so Enter on a fresh confirm dismisses; no `aria-describedby`/`alertdialog` for confirmations (`SUIDialogHost.razor:16-19`); `SUIConfirmDialog` hard-codes "Cancelar"/"Confirmar" and the error colour (`SUIConfirmDialog.razor:10-11`); Escape handler ignores IME composition (`.js:72`); a request with no interactive host (static SSR) waits forever (`Services/SUIDialogService.cs:72-73`).

### 1.13 SUITooltip / SUIPopover / SUIPopup / SUIMenu / SUIContextMenu

**O1 — Medium — tooltip is neither dismissible nor hoverable** — no key handler in `Components/Overlays/SUITooltip.razor.js:213-284`; surface has `pointer-events: none` (`styles/sui-portals.css:32`). WCAG 1.4.13 requires Escape dismissal and that the pointer can move onto the content. `SUIPopover` does both (`SUIPopover.razor.js:160-162, 191-192`).

**O2 — Medium — default tooltip text reaches screen readers too late** — `SUITooltip.razor.js:186-188` adds `aria-describedby` after the focus event, in a timer. Screen readers read the description at focus time, so icon-button tooltips are effectively silent unless `PersistentDescription` is set (`SUITooltip.razor:60-67` admits the limitation). Runtime unverified. Remedy: make the persistent description the default for focusable anchors.

**O3 — Medium — `SUIPopover` connects once and never again** — `SUIPopover.razor:112-117` returns unless `firstRender`. Rendered first with `Disabled=true` or `Content=null`, it never connects; toggling `Disabled` true→false creates a new panel element JS never sees; option changes after first render are ignored. Remedy: connect on state transitions, as `SUIPopup` does every render (`SUIPopup.razor:58-65`).

**O4 — Low** — `SUIPopover` puts `aria-describedby` on a wrapper `span`, not the focusable child (`SUIPopover.razor:10`), and hover-only rich content (links) is unreachable by keyboard; each popover adds document-level `keydown` (and `pointerdown`) listeners (`SUIPopover.razor.js:181, 193`), each `SUIMenu` a document scroll and window resize listener even while closed (`SUIMenu.razor.js:18-19`) — linear cost in row-action tables; `SUIMenu` assigns `role="menuitem"` only from JS on open (`SUIMenu.razor.js:10`) and aligns to the physical right edge; `SUIPopup` writes its own `Open` (`SUIPopup.razor:72`); `SUIContextMenu.FocusAsync` has no disconnect guard (`SUIContextMenu.razor:77-80`); `SUITooltip.OnAfterRenderAsync` has no disposed guard (`SUITooltip.razor:180-192`).

### 1.14 SUIChip

**H1 — High — actionable chip's accessible name is "Selecionar"** — `Components/DataDisplay/SUIChip.razor:7-11, 64`. The action button carries `aria-label="@ActionLabel"` (default "Selecionar"), which replaces the visible chip text. Every clickable chip is announced identically and the visible label is not in the name (WCAG 2.5.3, 4.1.2).
Remedy: drop the `aria-label`; if a verb is wanted, put it in a visually hidden prefix inside the button.

**H2 — Low** — remove button is 20px/18px with no coarse-pointer enlargement (`styles/sui-chip.css:9, 26`), below the 24px of WCAG 2.5.8; its name is a bare "Remover" (`SUIChip.razor:33-36, 72`).

### 1.15 SUIDataTable / SUIPagination / SUITable

**P1 — Medium — out-of-range page is displayed, not corrected** — `SUIDataTable.razor.cs:79-80, 99-104`; `SUIPagination.razor:111, 122-126`. After a delete or a filter change (`QueryKey` resets `TotalItems`, not `PageIndex`), `PageIndex` may exceed the page count. The table shows "no records"; the pager clamps only its *display* ("Página 3 de 3"), and Previous goes to `clamped − 1`, skipping the real last page.
Remedy: after a load (and in client mode in `OnParametersSet`), if `PageIndex > lastPage` raise `PageIndexChanged(lastPage)` and reload.

**P2 — Medium (static SSR) — `LoadPage` runs only in `OnAfterRenderAsync`** — `SUIDataTable.razor.cs:108-113`. A statically rendered table shows the skeleton and `aria-busy="true"` forever.

**P3 — Low** — every row gets `@onclick` and `@onfocus` handlers even when `OnRowClick` is unset, so any click re-renders the table (`SUITable.razor:21-22`); the virtualized path allocates one record per row on every render, and each row focus triggers a render (`SUITable.razor:64, 22`); Home/End in a virtualized grid reach only rendered rows and there is no `aria-rowcount` (`SUITable.razor.js:6-10`); `SUIDataTable` throws `ArgumentOutOfRangeException(nameof(PageSize))` for a negative `PageIndex` (`.razor.cs:85`) and writes its own `PageIndex`/`PageSize` (`:153, 160`); default empty text is "Nenhum itens" (`SUIPagination.razor:117`); sort-state labels default to English in an otherwise Portuguese library (`SUITableSortLabel.razor:57-65`); `SUIRecordTable` renders the action fragments twice (desktop and mobile trees, `SUIRecordTable.razor:6-25`), hard-codes "Situação"/"Ações"/"ativo"/"desativado", and puts `aria-label` on a role-less `div` (`:15`). Stacked mobile mode changes `display` of table elements (`styles/sui-table-responsive.css:4-31`); effect on table semantics runtime unverified.

### 1.16 Notifications (Snackbar / Toast / Alert)

**M1 — Medium — actionable, timed toasts with no persistent option** — `Components/Feedback/SUINotificationHostBase.cs:125-126` (non-positive remaining → dismiss); `Services/ISuiToast.cs:15`. A toast with an action ("Tentar de novo") disappears after 6 s unless hovered or focused; there is no way to request "until dismissed", and nothing moves focus or offers a shortcut to reach it (WCAG 2.2.1).
Remedy: `durationMs <= 0` or `TimeSpan?` null means sticky; entries with an action default to sticky.

**M2 — Low** — snackbar host is `aria-live="polite" aria-atomic="true"` wrapping `role="status"` children (`SUISnackbarHost.razor:6, 10`): any add or dismiss re-announces the whole stack; every toast is `role="alert" aria-live="assertive"` regardless of tone (`SUIToast.razor:5`); `SUIAlert` is always `role="alert"`, including static informational alerts (`SUIAlert.razor:4`); "Fechar" is hard-coded in snackbar and alert (`SUISnackbarHost.razor:14`, `SUIAlert.razor:16`); `_slots.TryGetValue` runs outside `_gate` after the await (`SUINotificationHostBase.cs:95`) — a race if `Add` is called off the renderer thread; messages raised before a host subscribes are dropped (`Services/SUIToastService.cs:25`), unlike the dialog service which queues.

### 1.17 Shared tokens and cross-cutting

**X1 — Medium — control boundary contrast 1.48:1 in the light theme** — `--sui-border-strong: #cbd5e1` on `--sui-surface: #ffffff` (`styles/sui-foundations.css:55, 62`), used for input, select and checkbox borders (`:300`; `styles/sui-shared-select-listbox.css:16`; `styles/sui-checkbox.css:36`). WCAG 1.4.11 asks 3:1 for the boundary that identifies a control. The dark theme passes (3.75:1). The switch track was already corrected for this reason (`styles/sui-shared-switch.css:16-19`).

**X2 — Low — eight components write their own `[Parameter]`** — `SUITabs`, `SUISlidingTabs`, `SUISwitchButton`, `SUIPopup`, `SUIDrawer` (`SUIDrawer.razor.cs:132`), `SUIFileUpload`, `SUIDataTable`, `SUIForm`. See T1 for the shared remedy.

**X3 — Low — `AdditionalAttributes` target is inconsistent** — input/trigger in TextField, NumericField, Select, DateField; wrapper `div`/`label` in Autocomplete, Checkbox, Switch, ChoiceCard. Consumers cannot predict where `aria-label`, `required`, `autofocus` land.

**X4 — Low — parent/child registration pattern is implemented three times** (Select items, Tabs panels, SlidingTabs panels) with different capabilities (only Select tracks child changes; none preserves markup order). One `SUIChildRegistry<T>` with version tracking would remove T2, T3, L5.

**X5 — Low** — loading buttons set the native `disabled` attribute while busy (`Actions/SUIButton.razor:18, 32`), which can drop keyboard focus in some browsers (runtime unverified); `SUIIconButton` name is `aria-label="@Title"` with nothing visible in this audit enforcing `Title` (`Actions/SUIIconButton.razor:35`).

---

## 2. What is solid (verified)

- **No `async void`, no timers, no `ShouldRender` overrides, and exactly one static mutable member** in components/services (grep over `Components`, `Services`, `Utilities`, `Themes`); the one static is finding N1.
- **Prerender-safe interop**: every `import` happens in `OnAfterRenderAsync` (e.g. `Forms/SUISelect.Interop.cs:9-18`, `Overlays/SUIDialogHost.razor.cs:46-56`, `Forms/SUIDateField.razor.cs:203-207`); none in `OnInitialized`.
- **Off-context work is marshalled**: validation refresh `Forms/SUITextField.razor.cs:252`; notification enqueue/expiry `Feedback/SUINotificationHostBase.cs:79, 151`; JS callbacks `Forms/SUIDateField.razor.cs:364-375`, `Overlays/SUIContextMenu.razor:82-84`, `Layout/SUIDrawer.razor.cs:99-116`; dialog service handler `Overlays/SUIDialogHost.razor.cs:72-73`.
- **Stale-response protection is done properly in all three async paths**: autocomplete search (`Forms/SUIAutocomplete.razor.cs:247-285`, token re-checked after a non-cancellable `SearchFunc`), data table (`DataDisplay/SUIDataTable.razor.cs:119-148`, generation + CTS), async validators (`Forms/SUIValidatedField.razor:56-83`).
- **Culture handling for machine values is correct**: invariant render and parse for number/range (`Forms/SUITextField.razor.cs:217-226, 319-344`), ISO civil dates without UTC round-trip (`Forms/SUITextField.Temporal.cs:16-46`), invariant form tokens (`Utilities/SUIFormValue.cs:14-23`), invariant `min`/`max` (`Forms/SUINumericField.razor:26-27`).
- **Plain form posts are considered**: `name` on native inputs, hidden proxies for custom controls (`Forms/SUISelect.razor:109-112`, `SUIAutocomplete.razor:35-38`, `SUIDateField.razor:37-40`), `FormValue` for checkbox/switch/radio, and the checkbox driven by `:checked` (`styles/sui-checkbox.css:49-58`).
- **Field wiring is consistent**: `label for`, `aria-describedby` assembled from helper/warning/error, `aria-invalid`, `aria-errormessage` (`Forms/SUITextField.razor:29-31, 49-51`; `.razor.cs:228-236`); EditContext integration without inheriting `InputBase` (`Utilities/SUIFieldBinding.cs:18-43`), with parse errors stored in a separate message store so they block submit.
- **`SUIForm` submit path**: re-entrancy guard, disposed checks, annotations plus scoped validators (`Forms/SUIForm.razor:69-89`); per-form validator scope with lifetime cancellation (`Utilities/SUIValidationScope.cs`).
- **Dialog**: focus restore with a DOM-path fallback when the opener was re-rendered (`Overlays/SUIDialogHost.razor.js:32-56, 131-148`); Escape defers to an open nested popover (`:74`); close/open race guard (`SUIDialogHost.razor.cs:110-116`); pre-subscription requests are queued and replayed (`Services/SUIDialogService.cs:23-49`); idempotent completion (`Services/ISuiDialogService.cs:60-68`).
- **Drawer**: `inert` while closed, correct tabbable filter, Escape deference to dialogs and popovers, focus return (`Layout/SUIDrawer.razor:23`; `SUIDrawer.razor.js:9-30, 36-45`).
- **Context menu**: arrows/Home/End, Tab closes, Escape with opt-out, focus return, outside pointer, keyboard-anchored opening (`Overlays/SUIContextMenu.razor.js:45-104`; `SUIContextMenuRequest.cs:9-16`); generation-checked dismissal (`SUIContextMenu.razor:82-84`).
- **`SUIMenu` works without JS** through `popovertarget` (`Overlays/SUIMenu.razor:18, 26`) and has the most careful init/dispose race handling in the library (`:44-74`).
- **`SUITabs`** follows the APG: roving tabindex, arrows by orientation, Home/End, labelled focusable panel, scroll-key suppression in JS, deep-link by query (`Navigation/SUITabs.razor:17-39, 118-139`; `SUITabs.razor.js:3-12`), with a complete disposal path (`SUITabs.razor:141-213`).
- **Select/Autocomplete/DateField** use the top layer with an inline fallback and viewport-aware placement (`Forms/SUISelect.razor.js:13-46, 109-120`; `styles/sui-shared-select-listbox.css:98-112`); active option exposed via `aria-activedescendant`; autocomplete has a polite status region for loading/count/empty (`Forms/SUIAutocomplete.razor:68`).
- **Date grid keyboard**: arrows, Home/End, PageUp/PageDown, Shift for years, RTL-aware, clamped to Min/Max, roving tabindex, long-date labels (`Forms/SUIDateField.razor.cs:279-312`; `SUIDateField.razor:80-90`).
- **Notification timing**: countdown pauses on hover and focus and resumes from the remaining time (`Feedback/SUINotificationHostBase.cs:157-189`).
- **Collapsed nav content is really hidden** (`visibility: hidden`, `styles/sui-shared-navigation-…-1.css:189-194`) and nested toggles leave the tab order (`Navigation/SUINavGroup.razor.cs:155-156`); `SUINavGroup` adopts `Expanded` only when the supplied value changes (`:41-52`) — the model the other components should copy.
- **Sorting semantics**: sort control is a real button with a text state and `aria-sort` reported to the header (`DataDisplay/SUITableSortLabel.razor:9-18`; `SUITh.razor:34-51`); interactive rows use `role="grid"` with row focus instead of `tr[role=button]` (`DataDisplay/SUITable.razor:35-38`); pagination offers real links via `PageHref` (`DataDisplay/SUIPagination.razor:36-52`).
- **Central reduced-motion policy** (`styles/sui-foundations.css:354-369`), baseline forced-colors rules (`:373-384`; `styles/sui-checkbox.css:85-98`), 44px targets under coarse pointers (`:337-341`; `styles/sui-shared-dialog-host.css:42-60`), visible `:focus-visible` rings on buttons, tabs, steppers, nav.
- **CSP-safe computed styles** via `data-sui-style` and an allow-listed CSSOM writer (`wwwroot/sui-style.js:23-55`).
- **Text contrast of the shipped palettes (computed from tokens)**: light — primary 5.18, secondary text 7.57, error 6.47, warning 7.1, success 7.1, info 5.94, all on white; dark — primary 9.9, disabled text 6.96, strong border 3.75 on `#0f172a`.

---

## 3. Component matrix

Legend: OK = no defect verified; P = partial (see finding); X = broken on a default path; n/a.

| Component | Keyboard | ARIA / name / state | Forms / SSR | Notes |
|---|---|---|---|---|
| SUITextField | OK | OK | P | F2 nullable number, F3 datetime-local, no Required/ReadOnly |
| SUINumericField | OK | OK | P | F1 step default; steppers dead without JS |
| SUISelect | P | OK | P | L1 text values, L3 outside click, L4 no typeahead, inert in SSR |
| SUIAutocomplete | P | P | P | A1 text/value divergence, A2 IME, A3 no name without label |
| SUIDateField | P | X | P | D1 value not exposed, D2 stays open, D3 server "today", D4 no typing |
| SUICheckbox | OK | OK | OK | helper doubles as name and description |
| SUISwitch | OK | P | X (SSR) | W1 no `:checked` styling, W2 forced-colors, no disabled style |
| SUISwitchButton | OK | OK | n/a | writes own parameter |
| SUIChoiceCard | P | P | OK | C1 repeated error, C2 focus ring 1.55:1, Name optional |
| SUIFileUpload | OK | OK | P | U1 throws on empty selection; focus lost on reject |
| SUIForm / SUIValidatedField | n/a | n/a | OK | writes own IsValid/IsTouched |
| SUIDialogHost | P | P | n/a | G1 drag-dismiss, G2 trap leak, G3 no stacking, no scroll lock |
| SUIPopup | OK | OK | n/a | caller owns `aria-expanded` |
| SUIPopover | P | P | n/a | O3 connects once; describedby on wrapper |
| SUITooltip | X | P | n/a | O1 no Escape/hover, O2 late description |
| SUIMenu | OK | P | OK | menuitem role set by JS; per-instance global listeners |
| SUIContextMenu | OK | OK | n/a | solid |
| SUIDrawer | OK | OK | P | writes own Open; solid trap |
| SUITabs | OK | OK | P | T1 parameter overwrite, T2 stale titles |
| SUISlidingTabs | P | OK | P | S1 blank tabs on touch, S2 disabled tab blocks arrows |
| SUINavGroup (rail) | X | X | n/a | N1 static event, N2 touch, N3 no dismiss, N4 role=menu |
| SUINavGroup (collapse) | OK | P | OK | nav landmark per group |
| SUINavLink | OK | P | OK | ForceLoad blocks Ctrl+click; dead TabIndex |
| SUIProgressSteps | OK | OK | P | read-only use renders disabled buttons |
| SUITable | OK | OK | OK | handlers on every row; virtual Home/End partial |
| SUIDataTable / SUIPagination | OK | OK | P | P1 out-of-range page, P2 no load in SSR |
| SUITableSortLabel / SUITh | OK | OK | n/a | English default state text |
| SUIChip | OK | X | n/a | H1 name "Selecionar"; 20px remove target |
| SUISnackbarHost / SUIToastHost | P | P | n/a | M1 timed action, no sticky; re-announce whole stack |
| SUIAlert | OK | P | OK | always `role="alert"` |
| SUIExpansionPanel | OK | OK | P | no heading wrapper; needs interactivity |
| SUIAudioPlayer | OK (native) | OK | OK | native controls |
| SUIButton / SUIIconButton | OK | OK | OK | native `disabled` while loading |

---

## 4. Design-level remedies, in order of leverage

1. **Circuit-scoped coordination only** — remove the static event (N1); adopt a rule "no static mutable state" enforced by an architecture test next to the existing file-size tests.
2. **Controlled/uncontrolled value helper** — one small struct used by every component that currently assigns a `[Parameter]` (X2, T1). Model: `SUINavGroup.OnParametersSet`.
3. **Child registry with ordering and versioning** — one implementation for Select items, Tabs and SlidingTabs panels (X4, T2, T3, L5).
4. **Shared overlay runtime** — one JS module for tabbable discovery, focus trap, outside-pointer and focus-out dismissal, Escape ordering; used by dialog, drawer, date field, select, rail flyout, popover, tooltip (G2, D2, L3, N3, O1). Prefer native `<dialog>` for the modal host and add stacking (G3, G4, G5).
5. **Value-in-name rule for trigger-style fields** — any field whose control is a button must include its value in the accessible name (D1); add a bUnit assertion per field.
6. **State from the DOM, not from the class** — `:checked`-driven visuals for every native-input-backed control (W1), and forced-colors selectors written against real markup (W2).
7. **Non-interactive fallbacks** — native `<select>`/`<input type=date>` when no interactive renderer is attached (L2, D4), and an explicit "requires interactivity" contract for the rest (P2).
8. **Field parsing in one place** — a shared typed parser for TextField and NumericField covering nullable empties, `step`, and all temporal input types (F1–F3).

## 5. Unverified

- Anything requiring a browser or assistive technology: touch event ordering (N2), Safari button focus (L3), native step validation blocking submit (F1), `change` on file-dialog cancel (U1), forced-colors rendering (W2), screen-reader timing of late `aria-describedby` (O2), table semantics in stacked mode (P3), focus retention on `disabled` (X5).
- Components listed as "Not audited" in Coverage.
- Test suite coverage of any of the above (tests were not read).

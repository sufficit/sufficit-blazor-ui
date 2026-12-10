# Changelog

All relevant changes to this package will be registered in this file.

The project follows the `1.yy.MMdd.HHmm` Sufficit calendar in UTC, derived from Git `v1.yy.MMdd.HHmm` tags. Previous WithoutVer entries are historical; do not define the numbering of the next publications.

## [Unreleased]

### Added
- `SUIDrawer.FullScreenOnPhone`: a compact (modal) drawer fills the screen only on phones (below 600px) and locks the page there; tablets keep the `Width`-wide sheet with its backdrop. `FullScreenOnCompact` is unchanged and wins when both are set.
- Application shell (sufficit-blazor release C, G1/G2): `SUIDrawer` `Rail`/`RailChanged`/`RailWidth` (a 64px icon rail on wide viewports whose top-level `SUINavGroup` items open flyouts on hover, focus or click and whose `SUINavLink` items show tooltips; `RailModeCascadeName` for hosts without a drawer), `StateKey` (opt-in `localStorage` memory of the wide open/rail choice), `CloseOnBack` (device Back closes an open compact drawer without leaving the page), `LockScroll` (no page scroll behind an open compact drawer), `IsCompact` and `ToggleAsync()` (menu button: open/close when compact, rail/full when wide). Rail flyouts: Escape closes and returns focus to the trigger, ArrowDown enters the flyout, arrows/Home/End move between entries, focus leaving closes it; the flyout is now a labelled `role="group"` controlled by the trigger (`aria-controls`) instead of a `role="menu"` without menu items. `SUIAppBar.HideOnScroll` (slides up while scrolling down, back on scroll up or focus; no motion under reduced motion). `SUIBreadcrumbs` (`Items` of `SUIBreadcrumb`, `AriaLabel`, `CollapseOnMobile`) and `SUIBreadcrumbItem` (`Text`, `Href`, `Icon`, `Current`, `Disabled`): a nav landmark with an ordered list, `aria-current="page"` and only the first and current entries on phones.
- Helpers (G7): `SUISlider<TValue>` (native range input for any numeric type: `Min`/`Max`/`Step`, `@bind-Value`, `Immediate`, `ValueFormat` for the visible value and `aria-valuetext`, label, helper and validation); `SUIScrollArea` (`MaxHeight`, `Label`, `Live`, `FollowBottom` with a "Novas mensagens" jump button and `ScrollToBottomAsync()`); `ISUIClipboard` (`CopyAsync`/`TryCopyAsync`) and `ISUIFileDownload` (`DownloadAsync` for streams and bytes, `DownloadTextAsync`), both registered by `AddSufficitUI`; `SUIIconButton` `Pressed` (`aria-pressed` and the selected tint) and `StopPropagation`; `SUIChoiceCard` `Multiple`/`SelectedValues`/`SelectedValuesChanged` (check-box cards) and `Current` (selected look and `aria-current` in action mode); `SUIFact.Hint` (secondary line under the value); `SUIExpansionPanel.TitleContent` (rich header; `Title` is no longer required); `SUITable.WrapperElement`; `SUIMenu.FullWidthOnMobile`.
- sufficit-blazor adoption gaps: `SUIStat` `Dense` (compact inline tile), `Href`/`Target`/`OnClick`/`Disabled` (the card itself is the link or button, with focus ring); `SUIButton` `Plain` (inline link look for table cells), `FullWidthOnMobile` and `Description` (secondary line, also for `SUIMenu` items); `SUIMenu.PanelWidth`; `SUIIconButton.IconSizeValue`; `SUITabs.PanelInset` and `--sui-tabs-panel-padding`; `SUIAlert.Quiet` (muted guide surface with a tone stripe) and a styled `SUITone.Neutral` alert; `SUITable` `StackOnNarrowContainer`/`StackContainerWidth` (stacks by its own container width, `--sui-table-stack-below`) and `HorizontalScroll` (false clips instead of scrolling, so sticky page headers work); `SUISection.Dense`; `SUIText` `Truncate` and `NoWrap`.
- `SUIProgressSteps` `Icons` and `Captions` per step, `ReadOnly` milestone mode (static items, no buttons), `Disabled` (e.g. while saving) and `MarkCompleted` (set false for editors visited in any order).
- `SUIPageHeader` `OnBack` (page-handled back, takes precedence over `BackHref`) and `BackDisabled`; `SUIDialogBody` `Gap` and `Element`; `ISUIDialogService.ConfirmAsync(title, message, description, confirmText, confirmColor, cancelText)`.
- Wrapper-retirement pieces: `SUIConfirmDialog` `Description`, `ConfirmText`, `CancelText`, `ConfirmColor`; `SUIDialogBody`/`SUIDialogActions` for custom dialog content; `SUIPageHeader` `Status` (next to the title) and `BackHref`/`BackText`; `SUISection` `AvatarContent`/`HeaderContent`; `SUIProgressCircular.Caption` (visible status text); `SUIPendingChangesBar` `ChildContent` (e.g. a reason field), `Saving`/`SavingText` and `SaveDisabled`.
- `SUIToastStack` groups application-owned `SUIToast` components in a scrollable viewport stack while their producers retain control of content and dismissal.
- Consumer-migration pieces: `SUIChip.Selected` (filter toggle with `aria-pressed`) and `SUIChip.Accent` (any CSS colour, CSP-safe); `SUIFactList`/`SUIFact` for key/value facts; `SUIExpansionPanel.Dense` for inline "Ver detalhes" toggles; `SUITimelineItem.Appearance` (`Code`, `Note`, `Highlight`) and `SUITimeline` `Dense`, `FollowLatest` (own scroll area that stays on the newest entry unless the reader scrolled up, as a polite `role=log`), `MaxHeight`, `ScrollLabel` and `ScrollToLatestAsync()`.
- `SUIReasonConfirmDialog` and `ISUIDialogService.ConfirmWithReasonAsync`: a confirmation that needs a written reason (audited or destructive writes), with an optional consequence alert next to the actions. It completes with the trimmed reason, or null when cancelled or dismissed.
- Default spacing for stacked form controls: inside a vertical flow container (`section`, `fieldset`, card content, expansion panel, dialog body), a field or checkbox followed by another field, a button, an action group or an alert gets `--sui-field-stack-gap` (space-3) above it. Grids and rows of fields (filter bars, `SUIFormGrid`, `SUIStack`) are untouched. Zero specificity, so any class or the variable overrides it.
- `SUISkeletonLoader.Label`: names what is loading ("Carregando canais…"). With it the loader is a busy `role="status"` region whose text is visually hidden, so it can replace a visible "Carregando…" paragraph without going silent for screen readers. Without it the loader stays decorative.
- `SUIEmptyState.Dense`: the inline variant for an empty list inside a card or section, one start-aligned line with an 18px icon and no block padding, instead of the centred illustration.
- `SUIPresence` (Feedback): shows its content after an optional `ShowDelay` and fades it out on exit (`SUIPresenceExit`: `None`, `Fast`, `Normal`, `Slow`) before removing it, raising `OnExited`. For progress statuses that should not flash when quick and should leave smoothly when done.
- Compact screens (up to 599.98px) open `SUIDialogHost` dialogs (the modal screens that open in the centre) full screen. Products give them a soft themed background through `--sui-overlay-compact-background` (default: surface). Context menus and other popovers stay anchored popovers (`SUIContextMenu.CloseLabel`, which 2.26.1204.1554 added for a full-screen menu, is removed again; no consumer used it).
- `SUIDataTable.Source` binds immutable applied filters to paging, sorting, refreshes and retries. Replace the source on Apply to return to the first page.
- `SUICheckbox.ErrorText`, matching the other fields.
- `SUITexts`: the texts the library writes with no parameter in between (close buttons of alert and snackbar, confirmation dialog actions, clipboard messages). Portuguese by default; register another language with `AddSufficitUI(options => options.Texts = SUITexts.English)` or a modified copy.
- Agent-facing documentation published with the showcase: `llms.txt` (setup, rules and index), `llms-full.txt` (every parameter and a compiled example per component) and `components.json`, generated from the demo catalog.
- `SUIContextMenu`: pointer- or trigger-anchored actions in the native top layer, with viewport clamping, keyboard navigation and focus restoration.
- `SUIArtwork` (namespace `Sufficit.Blazor.UI.Artwork`, folder `src/Artwork`): a decorative layer drawn from math, not a control. `SignalWaves` draws a field of signal waves as inline SVG (no image file, no generated `style`, safe under strict CSP), calm on one side and rising into a peak, with one lead line in `--sui-primary`. Parameters: `Pattern`, `Calm` (Start/Top/Adaptive), `Peak`, `Seed`, `Lines`, `Motion`. The containing element becomes the positioning and clipping box; drift on hover is off under reduced motion and the art hides under forced colours. Usage rules in README and `DESIGN-VISUAL-HIERARCHY.md`.
- `SUIVariant.Glass` and `SUICard.VariantValue`: a translucent, blurred card surface for cards placed over `SUIArtwork`.

### Fixed
- A component removed while its first render was still loading its browser module no longer ends the Blazor Server circuit. A rail `SUINavGroup` removed then (a drawer restoring its rail state from `StateKey`, a menu filtered on load) called `updateRailFlyout` on the module its own `DisposeAsync` had just released and threw `ObjectDisposedException` from `OnAfterRenderAsync`. Every component that imports a module (`SUINavGroup`, `SUIDrawer`, `SUITooltip`, `SUIPopover`, `SUIPopup`, `SUIMenu`, `SUIContextMenu`, `SUIDialogHost`, `SUIDateField`, `SUISelect`, `SUIAutocomplete`, `SUINumericField`, `SUIScrollArea`, `SUIAppBar`, `SUITable`, `SUITimeline`, `SUITabs`, `SUISlidingTabs`, `SUILoadingButton`, `SUICopyToClipboard`) now checks a disposed flag after each await, swallows only teardown failures (circuit gone, disposed object, cancelled call, or a script error once disposed), and releases a module that finished loading after disposal instead of leaking it. `ISUIClipboard` and `ISUIFileDownload` no longer cache an import cancelled by the first caller's token.
- A `SUIDrawer` in `Rail` was 256px wide until the style script applied `--sui-drawer-width`; the rail class now supplies the 64px fallback (no inline style, strict-CSP safe).
- `SUIStat` Soft value text reaches at least 5.2:1 on its tint in light and dark themes (Secondary was 4.0:1, Primary 4.25:1); the Dark tone stays readable in the dark theme.
- `SUITable` hover is a translucent layer on the cells (`--sui-table-row-hover`), so rows tinted through `RowClassFunc`/`RowStyleFunc` keep their colour and still show the hover.
- `SUIPendingChangesBar` with `ChildContent` no longer squeezes its text into one character per line on phones, and the `SUIProgressCircular` caption centres itself in the space it is given.
- `SUIProgressSteps` on narrow screens: one row of markers where only the current step keeps its visible label (the others stay in the accessible name), instead of wrapping into a tall two-column grid.
- Toasts inside `SUIToastHost` fill the stack width on desktop and mobile and fade in without moving into adjacent rows.
- `SUIDrawer Variant="responsive"`: before its script reports the viewport (prerender, slow or dropped circuit) the open drawer was a fixed overlay with no backdrop, covering the page. It now follows the default 900px breakpoint in CSS until the script is ready: beside the content on wide screens, hidden on narrow ones.
- `SUIIcons.DataUsage` drew a filled circle over its slice, so it showed as a solid dot. It is now an outlined pie chart in the same stroke style as the other line icons.
- `SUIDrawer Variant="responsive"`: beside the content (wider than the breakpoint) it now stays in view while the page scrolls, full viewport height, and its links scroll inside it, as the permanent drawer already did. It used to scroll away with the page, and a long menu could not be reached on short screens.
- Snackbar and toast expiration stays paused until both pointer hover and keyboard focus leave.
- Snackbar close buttons and toast actions retain keyboard focus when an earlier notification expires.
- Rail flyouts no longer coordinate through a process-wide static event. On Blazor Server one user opening a rail group closed the flyout of every other user and touched their components outside their dispatcher. Coordination is now scoped to the session.
- `SUIChip` with `OnClick` is announced by its visible text. The default `ActionLabel` ("Selecionar") replaced that text for assistive technology; the parameter is now optional and empty by default.
- Icon markup: `url()` outside the fragment is rejected in every attribute (it was only checked in `style`), and character references are rejected so they cannot rebuild a blocked token.
- `SUILoadingButton` rendered as a link: `Rel` parameter with `noopener noreferrer` by default for another browsing context, no `href` while disabled, and `aria-disabled="true"` instead of an empty attribute.
- `SUIArtwork` lead line read the undeclared `--sui-primary`; it now reads `--sui-color-primary`.

- `SUIDateField`: the selected date is part of the trigger's accessible name (it was named by the label alone).
- `SUISlidingTabs`: on touch and narrow screens only tabs that have an icon collapse to the icon; a tab without icon keeps its text instead of rendering blank.
- `SUISwitch` follows the native `:checked` state, so the thumb moves without a re-render (static server rendering).
- `SUITooltip` can be dismissed with Escape and stays while the pointer rests on it (WCAG 1.4.13). `HideDelay` default is now 120 ms (was 70).
- `SUIChoiceCard` focus ring uses the full accent (the 30% tint was 1.55:1).
- Lifecycle browser calls in `SUITooltip`, `SUIDialogHost`, `SUIDrawer`, `SUISlidingTabs` and `SUITable` tolerate a disconnected circuit, and the sliding tabs, table, drawer and numeric modules ignore a null element instead of raising a script error that ended the circuit.

- `SUISelect` shows the item whose text value (`Value="2"`) matches a typed model value instead of falling back to the placeholder.
- `SUITextField` bound to a nullable number is cleared by an emptied box instead of reporting an invalid value.
- `SUIDataTable` with local items clamps an out-of-range `PageIndex` to the last page, as its pager already did.
- Snackbars and toasts raised while no host is rendered are kept (up to 8) and shown when a host appears, instead of being dropped. A warning names the missing host. A dialog still waiting for a host after 5 s is logged as an error, and an unknown `SUIIcon` name is logged once.

- `SUIAutocomplete`: text typed and abandoned goes back to the bound value's text on focus-out. The box used to keep the new text while the value (and the submitted form field) stayed on the previous selection.

- `SUITabs` and `SUISlidingTabs` keep the tab the user chose when the parent re-renders with the same one-way `ActiveIndex`; the parent still moves the selection by supplying a different value.
- `SUITextField<DateTime>` with `InputType="datetime-local"` shows and parses its value (it rendered blank).
- `SUIDateField` marks and selects "today" by the browser's calendar day, not the server's.
- `SUIDialogHost`: selecting text inside a dialog and releasing the pointer on the backdrop no longer dismisses it.

- `SUIDataTable` keeps the page and page size the user chose when the parent re-renders with the same one-way `PageIndex`/`PageSize`.

- Validation messages of `SUITextField`, `SUINumericField`, `SUISelect`, `SUIAutocomplete` and `SUIDateField` are announced (`role="alert"`), as the checkbox and switch already did.

### Removed
- The obsolete attribute aliases: `UserAttributes` on seventeen components and `Attributes` on the four card components. Use `AdditionalAttributes` (or plain unmatched attributes), which is what they forwarded to. No consumer in the Sufficit workspace used them.
- The obsolete string-severity overloads `ISUISnackbar.Add(message, "warning")` and `ISUIToast.Add(message, "warning", ...)`. Pass a `SUITone` (`"error"` and `"danger"` were both `SUITone.Danger`). The only consumer that used them was migrated first.
- `SUIComponentBase.MergeLegacyAttributes`, which only served those aliases.
- `SUINavLink.TabIndex` and `SUIButton.IconClass` (with `GetIconClass`): they were declared and never applied to the markup.

### Fixed
- Browser modules are imported with the library version in the address (`...razor.js?v=2.26.1202.611`). The address used to be fixed, so a browser that kept an old copy after an upgrade ran the new component against the old script; a call to a function that copy did not export ended the circuit. Three modules carried a hand-kept `?v=N`; all seventeen are versioned now, and modules that share another one load it from the same versioned address. `SUIDateField` also tolerates a module without `localToday`.

### Changed
- `SUIDialogHost` stacks dialogs. A dialog requested while another is open goes on top; the one underneath keeps its state, is `inert`, and stays open until it is closed. Before, the open dialog was completed with no result and replaced, so a confirmation asked from inside a dialog destroyed the dialog that asked. Code that opened a second dialog and relied on the first one disappearing has to close the first explicitly.
- The page behind an open dialog no longer scrolls.
- Every public component parameter has an XML summary (234 were missing); IntelliSense, the showcase and the generated agent reference show them.
- Form controls (text field, select, checkbox, choice card) draw their edge with the new `--sui-control-border`, derived from the theme's `border-strong` and `text-primary` so it reaches 3:1 against the surface in every palette (WCAG 1.4.11; the light default was 1.48:1). Dividers keep `border-strong`. Set `--sui-control-border` in consumer CSS to override.
- `.sui-field__helper` is no longer italic. Helper text reads as secondary copy through size and colour only; italic was the one place the library used slant for emphasis. Spacing, size and `aria-describedby` are unchanged.
- Showcase home: headline names the library ("Componentes Blazor que trabalham juntos", no trailing period), sidebar and labels drop to weights 400-600, and the secondary hero links use the primary text colour so the brand accent stays on the main call to action.
- Heading weights drop from 700 to 600: `sui-text--h1`/`h2`, display, headline, title, dialog title and status banner title/action. Size and colour carry the hierarchy; `DESIGN-VISUAL-HIERARCHY.md` row 1 updated.
- Rail flyout title is sentence case at 600 without tracking (was uppercase 700 with .04em). Card section titles and the `overline` variant keep their uppercase as documented species markers.

### Added
- `SUITextField.Revealable`: a `password` field gains an eye toggle at the inline end that switches the input to `text` and back (`aria-pressed`, `aria-controls`, labels from `RevealText`/`HideText`, pt-BR defaults "Mostrar valor"/"Ocultar valor"). Opt-in, because a statically rendered form cannot run the toggle. With `Clearable` the clear button steps inward; with an adornment as well the input reserves three slots (`sui-text-field__input--pad-triple`).
- `SUISection.ToneValue` (`SUITone?`): `Danger` (loss: delete, revoke) and `Warning` (interruption) tint only the section border and title; copy stays neutral, nothing grows or lifts. Null and the other tones keep the markup byte-identical. Classes only (`sui-section--tone sui-section--danger|warning`), CSP-safe. Replaces hand-made "danger zone" blocks in consumers: Title + Description + Actions in the header, the confirmation form as ChildContent.

### Changed
- A section header with Actions is a decision row: the copy fills the line, the actions sit at its end and wrap under the copy once it would shrink below 16rem (mobile), instead of squeezing the text into a narrow column.

### Fixed
- `SUICopyToClipboard` tries the legacy copy path when the Clipboard API rejects a write (including Permissions-Policy), restores focus/selection afterwards and reports a manual-copy hint if both paths fail.
- `SUIIcon` now renders its fallback circle when `Name` is explicitly null, instead of throwing `NullReferenceException` during markup detection.
- `SUIChip` semantic tints: success, warning, error and info text now mixes 80% of the tone with the theme's text colour. Text in the tone's pure colour reached only 4:1 on its own tint with a consumer palette (warning `#b45309`), and 4.49:1 for the default info on `surface-2`. Outlined and text chips are unchanged.
- The CSSOM style initializer now also ships as `_content/Sufficit.Blazor.UI/sui-style.js` (stable name; `startSuiStyle()`), for hosts that load Blazor without the static-assets manifest and therefore never run the fingerprinted `lib.module.js` initializer.

### Corrigido
- Strict CSP (`style-src-attr 'none'`, as in identity): SUI no longer renders `style` attributes with its own values — the browser ignored them and, for example, `SUIFormGrid.ColumnTemplate` fell into equal columns in production. Limited values have turned classes (`SUISection.Gap` → `sui-section--gap-*`, `SUIText.Color` → `sui-color-*`/`sui-text--secondary`, `SUIFilterTree` uses `hidden`, `SUILoadingButton` uses the existing `--loading` rule). Free values go in `data-sui-style` and are applied via CSSOM by a package JS booter (`Sufficit.Blazor.UI.lib.module.js`, automatically loaded by
  Blazor; pre-render copper, static SSR, enhanced navigation and interactive renderings: `SUIFormGrid.ColumnTemplate`/`MinColumnWidth`, `SUIDrawer.Width`, `SUIProgressLinear.Value`, `SUIStat.BackgroundImage`, `SUISkeletonLoader.Size`, `SUIPopover.MaxWidth`, `SUINavGroup.MaxHeight`. Before the JS, the template grid divides its tracks into equal columns (before: a single column).
- `ColumnTemplate`, `MinColumnWidth` and `SUISelect.MenuWidth`/`MenuMaxWidth` go through a list of characters and functions; values outside of it are ignored (before only `;{}` were rejected).

### Adicionado
- `SUIStyleBuilder` (public) mounts `data-sui-style` only with custom properties `--sui-*` validated; consumers can use it for tokens per element under strict CSP. `Style` and `SUITable.RowStyleFunc` remain passed on, but are ignored under strict CSP — documented; use `Class`.
- `StrictCspBrowserTests` test: `style-src-attr 'none'` (`?csp=strict`) catalog measures grid, select menu, progress, drawer, section, text, skeleton, stat, popover and nav group, and fails in any `securitypolicyviolation`.
- Second round of Identity migration gaps (additives; standard markup unchanged:
  - `SUIEmptyState.ToneValue` (`SUITone`): color the icon (`Danger` failure, `Warning` alert, `Neutral`/null
    keeps the neutral icon attenuated) — without reselling `.sui-empty__icon`.
  - `SUISwitch.AlignWithFields`: reserves the label space that `SUIFormGrid` gives the fields and centralizes the
    switch at input time, aligning it to neighboring text fields.
  - `SUIIcons`: `Key`, `Lock`, `Unlock`, `User`, `Users`, `Check`, `Info`, `Download`, `Upload`, `Eye`,
    `EyeOff`, `Calendar`, `Bell` (even `SUIIcon` name drawing).
  - `SUILoadingButton.StartIcon`/`EndIcon`, `SUINavLink.Icon`, `SUINavGroup.Icon`/`ExpandIcon` e
    `SUITableEmpty.Icon` accept `SUIIcon` names (e.g. `"key"`), such as `SUIButton`.

### Corrigido
- `Optional` marker from the fields: a real space separates the label from "(optional)" on the screen and in the accessible name.
- `SUILoadingButton`: the `--pending` immediate state disappears as soon as the click is answered without `IsLoading` (fast server response) instead of waiting for the 8 s timeout. Submit without `OnClick` releases when the form replies.
- `SUIChoiceCard` with `TrailingContent`: the text column has priority; the final content occupies only what remains and descends below the text when the card (not the viewport) becomes narrow. No `style` inline.
- `SUISelect MenuWidth`/`MenuMaxWidth`: applied via CSSOM in the JS module when opening the menu, no longer in `style` attribute — run under strict CSP (`style-src-attr 'none'`). Values with `;`, `{` or `}` are ignored.

- `SUIButton`/`SUIIconButton`: `AutoLoading` (`true` standard); `false` shuts down the automatic spinner for handlers waiting for an interaction (e.g. dialog result).

### Corrigido
- Loading buttons (`SUIButton`, `SUILoadingButton` and the immediate `--pending` state): the spinner is centered in place of the label, which still occupies the accessible width and name but is not drawn — the spinner no longer overlaps the last letters.
- `SUITable StackOnMobile`: cell with `DataLabel` and several children (value + secondary line, badge + text) no longer spills the second child into the label column; the content goes in an `sui-td__value` (`display: contents`) box on the desktop without visual change.

- Identity to SUI migration lacunas (all additives; default markup does not change:
  - `SUICheckbox`: `HelperText`/`HelperContent` (description with helper style, connected by `aria-describedby`)
    and `ChildContent` for markup label.
  - Fields (`SUITextField`, `SUINumericField`, `SUISelect`): `WarningText` (warning tone, announced, without
    `aria-invalid`, `LabelContent` and `HelperContent` (markup); `Optional`/`OptionalText` also in
    `SUIDateField`. `SUITextField`: `Monospace` (fonte `--sui-font-mono`, sem spellcheck) e `Suggestions`
    (`datalist` nativo, texto livre). `SUINumericField`: `Suffix` (unidade dentro do campo, anunciada).
  - `SUIButton`/`SUIIconButton`: The automatic spinner only appears if `OnClick` is still pending after
    `LoadingDelay` (300 ms; negative off); `Loading` forces the state. Icons accept `SUIIcon` name
    além de SVG. `SUIIconButton.FocusAsync(preventScroll)` e `SUIButton.FocusAsync(bool)`.
  - `SUIIcon`: `eye`, `user`, `unlock`, `download`, `upload`, `more-vertical` e aliases `close`, `delete`,
    `external-link`.
  - `SUIPagination`: `PreviousLabel`, `NextLabel`, `PageSizeLabel`, `PageLabel`, `RangeFormatter`,
    `EmptyText`, `Disabled` and `PageHref` (link navigation, e.g. `?page=`).
  - `SUIProgressSteps.StepPositionLabel`; `SUITableSortLabel`: `AscendingLabel`, `DescendingLabel`,
    `UnsortedLabel`.
  - `SUIFormGrid.ColumnTemplate` (unmatched columns, keeps stacking mobile).
  - `SUITooltip`: `Title`, `Content` (markup) and `PersistentDescription` (text always in the DOM, hidden
    visually, connected by `aria-describedby`).
  - `SUIExpansionPanel`: `KeepContentMounted` (hidden content with `hidden`) and `HeaderContent`.
  - `SUISwitchButton`: `aria-pressed` and `FullWidth` (`true` standard).
  - `SUIChoiceCard`: action mode with `Href` or `OnClick` (card turns link/botão, no radio).
- `SUISection` won `Flat`: section without card, title on topline and stack content, for configuration lists and narrow panels. Between two flat sections there is a splitter with the same space (`Gap`, standard 16px) above and below, so it never touches the controls. Additive change.
- `SUIStat` has gained appearances (`Appearance`: `Plain`, `Soft`, `Gradient`, `Image`), watermark icon, `Unit`, `Caption`, variation (`Delta` + `Trend`, with `HigherIsBetter` for metrics where smaller is better), `Sparkline` (area without footer axles), `BackgroundImage` (validated URL; built-in wave pattern) and `ChildContent`. New enums `SUIStatAppearance` and `SUITrend`. Additive change: the default look remains the same.
- Combinable variations of `SUIAnimation`: `EnterFade`, `EnterRise`, `EnterZoom`, `LoadingPulse`, `ValueFlash` and `ValueGlow`. `Enter` alone continues fade + ascent; the brightness of the number came out of the standard `ValueChange` and turned `ValueGlow`.
- `SUIAnimation` (`[Flags]`: `None`, `Enter`, `Loading`, `ValueChange`, `CountUp`, `Hover`, `Default`) standardizes animations; `SUIThemeOptions.Animations` application pattern (registered as `SUIAnimationPolicy`), with override per component. `SUIStat` won `Loading` (skeleton with brightness), highlight and count when the value changes, input, hover elevation only by option (`Hover` outside `Default`), and icon block dyed in the color of the card. Documentation in `docs/USAGE-MOTION-ANIMATIONS.md` and `docs/components/REFERENCE-DATA-DISPLAY-STAT.md` (with references searched).

### Fixed

- `SUIFormGrid`: Columns, spacing and label lines come out in classes (`sui-form-grid--columns-N`, `--gap-N`, `--label-lines-N`), no longer in the `style` attribute. A page with CSP without `style-src-attr 'unsafe-inline'` lost the entire layout of the grid. `style` only appears with `MinColumnWidth` other than `14rem` or `Style` from the consumer.

- `SUIDialogHost`: an open dialogue while the previous one was still closing (called JS in progress) was deleted from the screen and his `Result` never completed. The host now rechecks the current dialogue after `await` and only forgets the dialogue that it closed itself.

- `SUILoadingButton`: Instant feedback (`sui-btn--pending`) is undone when the native validation of the form blocks the shipment (`invalid` event). Before, an empty mandatory field submission left the spinner spinning by 8 s without anything happening.

- `SUIPageHeader` headers break actions to another line before compressing título/descrição; dialogues respect the dynamic height available for keyboard scrolling. Android consumers must use `interactive-widget=resizes-content` in meta viewport.

- `SUIExpansionPanel`: expanded header with distinct background and minimum height of 44px; body with separator, uniform padding and own typography. External margins of the content do not duplicate the spacing of the panel. `aria-expanded` explicitly publishes `true`/`false` for assistive technologies.

- `SUIStack.Spacing` now uses CSS classes of the spacing scale (0–6), including the 3 standard, to work in applications with CSP that blocks inline styles. `Style` remains reserved for the explicit style of the consumer.

### Added

- `SUIDialogHost.CloseLabel`: accessible closing button name (default "Close"); hosts in another language pass the text itself.

- `SUIDialogOptions.Icon` and `ISUIDialogService.ShowAsync` overload: optional icon in the dialog title. Current calls remain valid; Ancient providers receive fallback without options. `SUIIcons.Cancel` represents cancellation with circle and diagonal.

- `SUITable.Virtualize` (opt-in, `false` standard): the body passes through `Virtualize` and only the visible line window exists in the DOM — for operational listings of thousands of records on continuous scrolling. `ItemSize` parameters (estimated height, 44 px) and `OverscanCount` (5). Preserve `RowKey`, `RowTemplate`, `RowClassFunc`/`RowStyleFunc`, roving tabindex and grid contract; the original index travels with each item (double values do not misalign classes or `tabindex`). Spacers are `tr` (the standard `div` is expelled from the table by HTML parser). The wrapper becomes the scroll container (`max-height` + `overflow-y`) and, in read-only table, focusable region
  named `ScrollLabel` (WCAG 2.1.1, `scrollable-region-focusable` Axe rule). The pagination by composition (`SUIPagination`) remains the recommended path for discrete listings. `SUITable` earned code-behind (`SUITable.razor.cs`) to respect 250's budget `.razor` lines.
- Systemic cascade density: token `--sui-density-scale` (1 = comfortable, ~0,85 = compact) published by the theme (`SUILayout.DensityScale`) and in `:root`; control heights and paddings (`--sui-control-h-*`/`--sui-control-px-*`) begin to drift via `calc()` both in the CSS and the model defaults. an entire app (or any subtree) tightens consistently without component parameters; navigation touch areas follow literal (48/40px) as they are accessibility floor.
- `SUILayout.ZDropdown/ZSticky/ZDrawer/ZBackdrop/ZModal/ZToast/ZTooltip` and `SUITypography.FsField`: tokens that existed only in the authorial CSS are now part of the theme model and are published by `SUIThemeCssWriter` — consumers with their own typography or order of stacking themselves are able to theme them.
- `.editorconfig` at the root (conventions that the code already follows, now explicit) and `scripts/README.md` (paper of each runtime: Node for CSS pipeline, Python for catalog and release).
- WCAG 2.2.1 in snackbar/toast: the expiration timer pauses while the input is under hover or focus and resumes the remaining time (not from zero) on exit. The two hosts (`SUISnackbarHost`/`SUIToastHost`) have inherited from a single engine, `SUINotificationHostBase<TEntry>` (ceiling line, auto dismiss, teardown); `SUIToast` won `OnPause`/`OnResume`. Public interfaces `ISUISnackbar`/`ISUIToast` have not changed.

- `ThemeSwitch` (navigator tests): helper waiting for the catalog to be under the interactive circuit before acting. The display is pre-rendered static HTML that the `InteractiveServer` circuit replaces when connecting; a click dispatched before this exchange falls into the pre-rendered toggle without handler and gets lost, and the page remains in the clear theme — so failed the `Axe_MobileDark` only on WebKit (run 36931168454), with the same code passing on Chromium/Firefox and the rerun. Gallery now publishes `data-interactive` mirroring `RendererInfo.IsInteractive` (also present in pre-rendered HTML, such as `"false"`), and tests of
  accessibility, theme, baselines and keyboard actions await in it. No cost in runtime: is an attribute calculated from the renderer itself.
- `SUIDateTime` component (DataDisplay): `<span>` formatting `DateTime?` with `Format` (`dd/MM/yyyy` standard, accepts any .NET format string), renders empty when `null` and applies the `sui-datetime` class by default. Each token of the formatted text (the date, the time, a literal word) is wrapped in `.sui-datetime__token` with `white-space: nowrap` without `!important`: a date or an hour is never broken in half, but the space between date and time remains a valid breakpoint (`07/09/2026` above, `14:30` below), even within tables with `word-break: break-all`. Overwrite via `Class` or extra attributes.

- `ISUIToast`/`SUIToastService` + `SUIToastHost`: Transient assertive notifications (`role="alert"`) stacked in the lower right corner with tone variants (info/sucesso/aviso/erro), configurable duration, optional action button (`Add(message, severity, durationMs, actionLabel, onAction)`) and visible 3 limit. Complements `ISUISnackbar` (polite, centralized): attention-requiring errors use toast; Common confirmations are still in the snackbar. Registered in `AddSufficitUI`; render `<SUIToastHost />` into the shell app next to the other hosts.
- Participation in simple HTML form: `Name` in `SUITextField`, `SUINumericField` and `SUISwitch` (this also with `FormValue`, such as `SUICheckbox`). `SUISelect` and `SUIAutocomplete` win `Name` and `ToFormValueFunc`: with `Name`, they render an `<input type="hidden">` with the value chosen invariant format (`1.5`, ISO dates), since the select trigger is a button and the autocomplete box holds display text.
- `SUITh.SortDirection` and `aria-sort` automatic: an `SUITableSortLabel` inside an `SUITh` tells the header direction without the consumer repeating the value.
- `SUITable.RowAriaLabelFunc`: optional accessible name per clickable line.
- `SUISection` gains its own vertical rhythm: stacked sections now separate by `--sui-space-4` (16px) without the page asking for margin. `Gap` (0–6) adjusts the value per section — `Gap="0"` removes the breath — and `Style` allows additional statements. Within an `SUIStack` the margin is suppressed, since the `gap` of the stack is the one that controls, avoiding folding spacing.
- `SUISection.Attached`: Sticks the section to the previous one forming a continuous block with internal divisions — without breathing and with the straight seam (uncurved corners and a single shared edge). They remain distinct sections for assistive technology, each with its own header.

### Removed (breaking)

- 26 bridges `object`/`string` marked `[Obsolete]` were removed: `Color`, `IconColor`, `Variant`, `Size`, `IconSize`, `ButtonType`, `Edge` in `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUIChip`, `SUITimelineItem`, `SUIProgressLinear`, `SUISwitch`, `SUICheckbox`; `SUIAlert.Severity` and `SUIStatusBadge.Tone`. Use the typed parameters (`ColorValue`, `VariantValue`, `SizeValue`, `ButtonTypeValue`, `EdgeValue`, `IconColorValue`, `IconSizeValue`, `ToneValue`). Visual patterns unchanged. Last version with the bridges: `2.26.911.2323`. Guide to `docs/components/REFERENCE-MIGRATION-TYPED-API.md`.
- `SUIItem`: `xs`, `sm`, `md`, `lg`, `xl` renamed to `Xs`, `Sm`, `Md`, `Lg`, `Xl` (blazor parameters are PascalCase). Hard rename, no transition period: Razor home component attributes without distinguishing capitals, so the old name cannot coexist as obsolete. Mechanical exchange: `rg -l '<SUIItem\b' --glob '*.razor' | xargs sed -i -E 's/(<SUIItem\b[^>]*\s)(xs|sm|md|lg|xl)=/\1\u\2=/g'` (repeat until no occurrence).
- `NavAccordionScope` renamed to `SUINavAccordionScope` (internal `SUINavGroup` type); no known consumer referred to it).

### Changed

- Next major break window: inventory registered in [type registration](docs/activities/202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md) and contract-locked (`BreakingWindowContractTests`) — 21 `UserAttributes`/`Attributes` `SUIComponentBase` migration bridges and 2 string-legged overloads exit together only in this window; the `SUITypo` Material family follows supported and internal typographic defaults (`SUIDrawer`, `SUIPagination`, `SUIStat`, `SUITableEmpty`) only migrate there, with visual baselines recapture. No new bridge enters or leaves in silence.
- Typographic branch (F3): decision registered in `docs/DESIGN-TYPOGRAPHY-RAMP.md`. The six semantic roles of `SUITypo` (`display`, `headline`, `title`, `body`, `label`, `mono`) are the direction for new operating screens — thematizable by `SUITypography` — and the Material family (`h1`–`h6`, `body1/2`, ...) follows supported, without `[Obsolete]`, until the break window of the next major. Only documentation and test contract (`TypographyRampContractTests`): no member, size or behavior has changed.
- Final migration: `SUIDrawer` to `SUIComponentBase` (code-behind + interop JS focus trap) — with it, **All 72 `src/Components/` components inherit from single base**; `SUIThemeProvider` (in `Themes/`, outside the scope of component families) remains in `ComponentBase`.
- Migration of the family Forms for `SUIComponentBase` (8 components: `SUIAutocomplete<TValue>`, `SUIChoiceCard<TValue>`, `SUIDateField`, `SUIFormGrid`, `SUINumericField<TValue>`, `SUISelectItem`, `SUISwitch`, `SUISwitchButton`): only the `SUIDrawer`, completed at the entry above, was missing. `SUIAutocomplete`, `SUIDateField` and `SUINumericField` maintain legacy `UserAttributes` dictionary as alias `[Obsolete]` with canonical merge in existing `OnParametersSet` (the destination of the splat does not change: raiz/trigger/input, as before); `SUIFormGrid` loses the `IReadOnlyDictionary` itself in favor of the base dictionary; `SUISwitch`
  and `SUIChoiceCard` were already canonical and only lose the duplication; `SUISwitchButton` transfers `Class`/`Style`/splat to the internal `SUIButton`; `SUISelectItem` (logical) inherits by consistency.

- Migration from the Overlays family to `SUIComponentBase` (5 components: `SUIConfirmDialog`, `SUIDecisionDialog`, `SUIDialogHost`, `SUIPopover`, `SUITooltip`): `SUIDialogHost` wins `Class`/`Style`/splat in root overlay (`.sui-dialog-overlay`) that previously did not have; `SUIConfirmDialog` and `SUIDecisionDialog` are rendered content within the host (without its own root) and inherit the base by the consistency of the family. `SUIPopover` and `SUITooltip` maintain the legacy `UserAttributes` dictionary as alias `[Obsolete]` with canonical merge (canonic wins in collisions).

- Migration from the Navigation family to `SUIComponentBase` (8 components: `SUIFilterScope`, `SUIFilterTree`, `SUINavGroup`, `SUINavLink`, `SUISlidingTabPanel`, `SUISlidingTabs`, `SUITabPanel`, `SUITabs`): `SUITabs`/`SUISlidingTabs` apply `Style` to the root (not published) and the panels (`SUITabPanel`/`SUISlidingTabPanel`) inherit `Class` from the base — the value continues to be read by the parent component when mounting the active panel. `SUINavGroup` (code-behind) and `SUINavLink` maintain legacy `UserAttributes` dictionary as alias `[Obsolete]` with canonical merge; the rail mode group wins `Style`/splat at the root (`.sui-rail-group`).
  `scripts/generate-catalog.py` also passed the inheritance declared in code-behind (`partial class … : SUIComponentBase`).

- Migration of the family Feedback to `SUIComponentBase` (11 components: `SUIAlert`, `SUIEmptyState`, `SUIPendingChangesBar`, `SUIProgressCircular`, `SUIProgressLinear`, `SUISkeletonLoader`, `SUISnackbarHost`, `SUIStatusBadge`, `SUIStatusBanner`, `SUIToast`, `SUIToastHost`): In addition to the pattern of previous leads, `SUINotificationHostBase` (host single engine) starts to inherit from `SUIComponentBase`, so the two hosts win `Class`/`Style`/splat at the root they didn't have before. `SUIToast` and `SUIStatusBanner` maintain legacy `UserAttributes` dictionary as alias `[Obsolete]` with canonical merge; `SUISkeletonLoader` wins `Style`/splat and
  `SUIStatusBadge` accepts `Class` (via `EffectiveClass`). `scripts/generate-catalog.py` now follows the `@inherits SUINotificationHostBase<...>` inheritance when collecting inherited parameters.

- Migration from the DataDisplay family to `SUIComponentBase` (14 components: `SUIAvatar`, `SUIChip`, `SUIDateTime`, `SUIIcon`, `SUIList`, `SUIListItem`, `SUITable`, `SUITableEmpty`, `SUITableSortLabel`, `SUITd`, `SUIText`, `SUITh`, `SUITimeline`, `SUITimelineItem`): `Class`/`Style`/`AdditionalAttributes` come from the base and `Style` now applies to the root element of all (before `SUIAvatar` published `Style`; the rest arrived by catch-all or not enough). `SUIListItem` and `SUITableEmpty` start splatting unmodeled attributes at the root (before a `id=` crashava in runtime); `SUITableEmpty` adopts `EffectiveClass` instead of manual concatenation; `SUIIcon` combines
  the `CssClass` legacy with the new `Class` base on `svg`. `SUITd`/`SUITh` maintains the legacy `UserAttributes` dictionary as `[Obsolete]` aliases with merge in canonical form (canonic wins in collisions).

- Migration of the family Actions to `SUIComponentBase` (4 components: `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUICopyToClipboard`): `Class`/`Style`/`AdditionalAttributes` come from the base and the canonical splat replaces the legacy `UserAttributes`. `SUIButton`, `SUIIconButton` and `SUILoadingButton` publish `UserAttributes` as alias `[Obsolete]` with merge in canonical form (canonic wins in collisions) during the migration window; `SUICopyToClipboard` already used the canonical names and only lost the duplication of parameters.

- Layout batch migration to `SUIComponentBase` (13 components: `SUIAppBar`, `SUICard` + Header/Content/Actions, `SUIContainer`, `SUIDivider`, `SUIGrid`, `SUIItem`, `SUILayout`, `SUIPageHeader`, `SUISpacer`, `SUIStack`): `Class`, `Style` and `AdditionalAttributes` come from the base and all now splattat attributes in the root element (before `SUIAppBar`, `SUIStack`, `SUIGrid`, `SUILayout` and `SUIDivider` discarded unmodeled attributes). The Card family maintains the legacy `Attributes` dictionary as alias `[Obsolete]` with merge in canonical form during the migration window (canonic wins in collisions).

- `ISUISnackbar`/`ISUIToast`: typed overload `Add(message, SUITone tone, …)` as preferred path; `Neutral` is rendered as `info` ( feedback surfaces do not define CSS neutral variant). The `string severity` version continues to compile as `[Obsolete]` bridge (normalizes `"error"`→`"danger"`, desconhecidos/vazios→`"info"`) and will be removed in a future major. Standardization now lives only once in internal `SUIToneNormalizer`, shared by both services — previously duplicated in `SUISnackbarService.cs` and `SUIToastService.cs`.
- `SUIAlert`: `OnClose` replaces `CloseIconClicked`. The old name was published as an obsolete forwarder in `2.26.911.2356` and removed in the next release after all known consumers migrated.
- `SUITable` with `OnRowClick`: lines cease to be `tr[role=button]` and the table turns `role="grid"` with focus per line. Only one line is in Tab's order; Arrow keys, Home and End move between lines; Enter/Espaço activate. Keys pressed into a control inside the line no longer activate the line, and Space does not scroll the page. Tests looking for `tr[role=button]` need to look for `table[role=grid] tbody tr`.
- `SUILink`: `rel="noopener noreferrer"` by default when `Target` opens another tab and `Rel` was not informed, as `SUIButton` and `SUIIconButton` already did.
- `SUICopyToClipboard`: on HTTP page without `document.execCommand`, the error now says that copy requires HTTPS instead of an opaque message.
- `SUIIconButton.Title`: accessible name contract documented in parameter (required button only with icon, via `Title`, `aria-label`/`aria-labelledby` or visible text).

### Packaging

- CSS Transfer Ceiling from the Catalogue (`PerformanceBudgetBrowserTests`) high to 113 KiB: measured 111.900 B in the Chromium of the IC after the `SUIExpansionPanel` (CSS isolated + catalogue page) — measured × 1,03 rounded up, same rule as the other ceilings; date and reason in the test itself.
- `src/CompatibilitySuppressions.xml`: Deliberate deletion from CP0002 to `SUIFormGrid.AdditionalAttributes` (getter changed from `IReadOnlyDictionary<string, object?>?` to `Dictionary` from the base on family migration) — migration window, same practice as previous breaks recorded in the file.


- Package includes `Sufficit.Blazor.UI.xml` (IntelliSense), publishes `.snupkg` symbols with Source Link (`PublishRepositoryUrl`, `EmbedUntrackedSources`) and ceases to use obsolete `PackageIconUrl`. All the missing 320 public members received `<summary>` (themed tokens with `--sui-*` that feed, enums with real effect, parameters with patterns and ARIA); `CS1591` goes through with warnings as an error. `SUIDateField.Calendar.cs` and `SUINavGroup.Rail.cs` are born from mechanical divisions to respect the 450 line roof.
- `[Obsolete]` messages from the bridges no longer promise "v2.0.0": they point to `docs/PLAN-API-CLEANUP.md` (formerly `PLAN-SUI-V2.md`).
- Asset budgets follow the rule "measured × 1,03, rounded to 256 B": JS Brotli 9,75 KiB, CSS isolation 27,75 KiB, gzip of the bundle 10,25 KiB, CSS transfer in the 98 KiB catalogue; measured values recorded next to each ceiling.
- ASP.NET Core Components `10.0.12`; `Microsoft.NET.Test.Sdk` unificado em `17.14.1`.

- Version line moved to Major 2: Debug `2.99.0.0`, Release/Packing `2.yy.MMdd.HHmm` UTC. SemVer `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1` and `2.2.1` have been published by mistake, NuGet.org does not delete them and `dotnet restore` resolves unlisted versions in floating ranges; `1.yy` would never win. Consumers must refer to `Version="2.*"`. Git tags of the legacy versions removed.
- Restored Sufficit.Identity.Core version pattern: Debug `1.99.0.0`, Release/Packing `1.yy.MMdd.HHmm` UTC; package, assembly and file use the same version.
- IC rejects NoSee legacy and invalid dates; NuGet cleaning limited to five versions with incorrect numbering, preserving rests by exact version.

### Added

- `SUISlidingTabs` + `SUISlidingTabPanel`: tab navigation with pil track and slider indicator (overshoot bezier), icons per tab with "pop" in active state, fade/slide input panel, `ColorValue`, `FullWidth`, `Center`, `IconOnly`, `Disabled` tab, and the same teclado/acessibilidade contract as `SUITabs`. Icons collapse on estreitas/toque screens; `prefers-reduced-motion` turns off the animations. Asset ceilings adjusted with justification (CSS isolated and JS module).
- `SUIThemeProvider.Nonce`: copied to `<style>` inline publishing tokens for hosts with strict `Content-Security-Policy: style-src`. Without the parameter nothing changes.
- Render contract tests (bUnit) for the 22 components that had none, and `ReadmeCatalogTests`, which keeps the README family table equal to `src/Components`.
- `docs/components` now lists the 16 previously missing components (CopyToClipboard, Avatar, TableSortLabel, TableEmpty, Td, ProgressCircular, SkeletonLoader, PendingChangesBar, ProgressSteps, CardActions, ConfirmDialog, DecisionDialog, SnackbarHost, FilterTree, FilterScope, TabPanel).

- Buttons: `Soft` variant with tonal surface, lighter weight and theme radius; available in SUIButton, SUILoadingButton and SUIIconButton. Filled/Outlined/Text maintains its values and standards.

### Fixed

- `prefers-reduced-motion`: Centralised policy now applies `transition: none`/`animation: none` (not `duration: .01ms`). A transition of ~0 ms still returns the pre-change value within the same frame under emulation, which equalled hover and pressed on the buttons (glass `Button*` contract) and kept the spinner `animation-name` visible to the motion test; no SUI script listens to `transitionend`/`animationend`, so `none` is safe. The exception of the pending spinner returned by shorthand (`animation: sui-btn-pending-spin 2.4s linear infinite !important`), equal specificity and source after the universal blockade.
- `CompatibilitySuppressions.xml` (pack): records the deliberate breaks of this wave against the published package (`T`→`TValue`/`TItem`, typed overload `Add(message, SUITone, …)`), allowing the `dotnet pack` gate to reclose green without hiding accidental breaks.

- Interactive `SUITable` registered the keyboard module twice when the first interactive rendering of the circuit arrived while the `import` of the module was still in progress: the old guard (`_module is not null`) only closed after the first `await`, then two competing `initialize` hung two `keydown` listeners and a single Enter activated the line twice — two identical snacks and `strict mode violation` on `Table_UsesScopedHeadersFullEmptyColspanAndGridRows` (WebKit). The guard is now a `bool` flag turned before the first `await`, so Enter activates the line exactly once. bark from the first day of the component; only
  became deterministic when the `data-interactive` signal made the tests stop losing the first interaction.
- Published window locked in the previous version: `ShowcaseBrowserTests` expected a fixed number of components (68) and blocked Pages' deploy by adding 69o/70o. The suite now derives the expected pages from `catalog.json` itself (copied next to the suite), so adding component never requires editing count; the window runbook documents the rule that every new component needs to be on the generated page.
- SUINavGroup and SUINavLink: `aria-disabled` was connected to an `bool` and exited as `aria-disabled=""`; now emits `"true"` when disabled and omits the attribute otherwise (watch technology ignores the empty token).

- SUIAutocomplete: the adornment (busca/loading icon) uses `display: flex`, for the box displaced by `translateY(-50%)` to have the height of the glyph and not the line of text; the icon is centered in the field.

- Select and Autocomplete record the state sent to JavaScript before waiting for the return, preventing competing calls from suppressing the scrolling of the selection by keyboard or reopening the list (regression played on WebKit).

- IconButton playground no longer offers a misleading “Show icon” toggle; its Add icon, accessible title and copied configuration stay consistent. The toggle remains available for text buttons.

- SUISwitch: the off rail uses `--sui-color-secondary` instead of `--sui-surface-3`, ensuring minimal 3:1 contrast against the surface on both themes (WCAG 1.4.11); before the control almost disappeared in clear backgrounds. (#20)

- SUITextField helper text is slightly smaller and sits closer to its input, using component-scoped CSS and the existing caption/spacing tokens.

- Button showcase restores the Sufficit orange and automatically spaces action groups with nested stacks. Filled buttons retain the brand color with a subtle gradient; contrast is checked at both endpoints.

- Large on the buttons keeps the medium typography; SUIButton uses compact icon by default, regardless of target, respecting explicit IconSizeValue. IconButton limits its glyph to 1,5em.
- Filled keeps the solid background with smaller weight, balanced corners, short shadow and more discrete state transitions. The amber of action of the window became less saturated; Soft continues as an alternative.

- Alignment: Removed the artificial vertical displacement of the iniciais/finais icons from the buttons. The display allows you to compare Smooth and Filled and copy the configuration.
- SUIButton respects the alignment of content defined by Style and allows long text break without relying on internal consumer selectors.

- Keyboard cleaning returns focus on TextField/Autocomplete; checkbox errors refer to input and invalid fields do not point to missing messages.
- Select and Autocomplete reveal the active option without scrolling the page; Tab's off the menu. Autocomplete uses the popover layer, preserves Enter from the form during selection and cancels search when disabled.
- LoadingButton conserves width with icons, informs `aria-busy` and respects Href. Buttons accommodate long text; icons inherit the contrast of text by default.
- Semantic buttons use the contrast tokens of each color, including on their own themes.

- Button and icon sizes now recognize the `small`/`medium`/`large` classes issued by the components; icon buttons preserve the chosen height and square format.
- `SUIChip` implements the large size offered in the playground; measurements are checked in navigator, with minimal touch targets preserved.


### Added

- `SUIFormGrid.MinColumnWidth` (14rem): adaptation to panel width when `StackOnMobile=true`; `false` preserves fixed columns. Examples of copyable interaction in the display cover narrow panel, long lists and loading actions.

- `SUISwitch.HelperText`, `Id`, `ErrorText` and `Invalid`: help and errors associated with checkbox, preserving accessible name, binding and appearance without help.

- `SUITabs.Vertical` with keyboard by orientation and horizontal selection always visible.
- `SUIColorContrast` to check pairs of opaque colors.
- Four-component playground, complete operational composition, advanced editor with isolated theme comparison and playable WASM charging measurement.

- Static display Blazor WebAssembly with 68 real components, search, copyable examples checked by compilation, API by component, composite patterns and GitHub Pages publication by Actions.
- claro/escuro/sistema themes, presets, density, persistence and C# export in the display; public presets `SUITheme.Light`/`Dark` and semantic contrasts.
- Optional integration of the fields with `EditContext` via value expression, validation and parsing and notification of changes, preserving the current inheritance.
- `SUIAutocomplete.SearchFuncAsync` com `CancellationToken` e `SUITable.RowKey`.

### Changed

- Compact closed drawer inert, visible focus on switches and dark secondary contrast.
- Copied exports reflect the code displayed; validation and pending changes of the display accompany the real state. Documentation shows the compiled version.

- Examples extracted for RCL shared by Server and WebAssembly hosts.
- Shared CSS divided by responsibility; build also synchronizes compatibility files. Existing budgets preserved.
- Updated API baseline without removing existing signatures; updated visual references for the corrected layout composition in the Server catalog.

- `SUIIcons.Shield`, `SUIIcons.Bolt` and `SUIIcons.Devices` icons, in the same light stroke of the action icons, with sample in the catalog navigation group.

### Fixed

- Theme selectors, palette and display density use `SUISelect`, with stylized menu and keyboard navigation; selected option keeps contrast in the dark.
- `SUISelect` ignores ancient blur closure when the focus is back in control, preserving the menu when reopening quickly.

- CodeQL init/analyze aligned with 4.37.9 version and grouped into Dependabot to avoid incompatible partial updates.

- `SUIStack` applies `Style` and zero spacing; the layout example positions appbar, drawer and content in its correct axes.
- `SUINumericField` omits limits not provided and reports invalid parsing to the form. Text callback has no masked exceptions as parsing error.
- Snackbar uses Blazor's dispatcher, limits visible messages and cancels expirations on disposal; semantic colors preserve contrast in the dark.
- Table materializes the sequence once per parameter update; autocomplete cancels the previous search and ignores obsolete results.

- `SUIThemeProvider` also publishes tokens in `.sui-root[data-sui-theme]`. Before, in dark mode, the fallback of the foundations in `[data-sui-theme="dark"]` won the consumer palette inside the wrapper and every dark theme wore the standard amber; the `:root` copy continues to serve the portals in the body.

## [2.2.1] — 2026-08-30

### Changed

- The catalog's CSS transfer budget passes to 92 KiB after 89,3 KiB Chromium measurement, accommodating the responsive states of the drawer and choice cards with less than 3 KiB of explicit margin.

## [2.2.0] — 2026-08-30

### Added

- Responsive `SUIDrawer` with configurable breakpoint, compact full screen mode, closing button, backdrop, closing after navigation, safe areas, focus control and ARIA attributes dialog.
- Unitary and browser tests for responsive drawer and textual content in the final `SUIChoiceCard` slot.

### Fixed

- `SUIChoiceCard` differentiates the circular indicator from textual summaries: on the desktop the summary receives a track sized by the content and, on the mobile, occupies a line of its own without compressing title or description.
- `SUINavLink` preserves navigation when it also has callback, triggers callback before browsing and renders disabled links without interactive destination.
- The shared bundle includes the responsive states of the drawer, scroll blocking, backdrop and reduced motion treatment.

## [2.0.0] — 2026-08-27

First release of the `net10.0`-only line (the package requires v2+ tag). Includes all accumulated in main: global policy of text breaking, financial icons and refined header, acessibilidade/visual/performance suites based on IC, and sample catalog build correction.

### Fixed

- Global text breaking policy: `overflow-wrap: anywhere` in `:root` in Foundations — indivisible tokens (ids, URLs, JSON) never overflow cards nor force grid/flex tracks beyond the container; inherits to all consumer surface. High bundle brotli budget 8000→8100 to accommodate the rule.
- Sample catalog back to compile under `-warnaserror` (main build was red since 25e5424): `SUITableSortLabel` requires explicit `T` when no typed parameter is passed.

### Added

- Plan for the next stage of SUI engineering.
- Primitive responsive `SUIFormGrid` and alignment contracts.
- Visual regression light/dark, matriz de browsers e forced-colors.
- Executable Smoke of package under root and `PathBase`.
- versionamento/TFMs policy and explicit v2 plan.
- Automated guard against third-party visual library dependency (package, assembly, code, CSS classes and custom properties).
- Convention tests (`SUI` prefix, namespaces, parameters, placed files), file size with frozen debit and style contract (`!important`, z-index tokenized, visible focus, OKLCH).
- Payload budgets in crude bytes, gzip and Brotli for CSS bundle and JS modules.
- Accessibility suite in viewport mobile, dark, reduced-motion, text spacing (WCAG 1.4.12), tab order, visible focus, landmarks and header hierarchy.
- Runtime budgets in the browser (requests, DOM, bytes transferred, LCP, CLS, stability when opening overlays) and Lighthouse gateway in the IC with `eng/lighthouse-budget.json` and `scripts/check-lighthouse.mjs`.

### Changed

- The development line starts to support only `net10.0`; the next package should be posted as v2 by removing the `lib/net9.0` asset.
- Stylesheet stops reading custom third-party visual library properties: the components solve exclusively `--sui-*` tokens. Consumers who depended on fallback need to provide the theme via `SUIThemeProvider`.

- Local builds use the unpublished version `0.0.0-local`.
- The release pipeline starts to publish only SemVer tags after all mandatory gates.
- O entrypoint CSS passa a ser um bundle único e minificado, sem `@import` em runtime.
- `SUIChoiceCard` starts to reserve columns only for optional content actually rendered, keeps título/descrição readable and aligns the selection indicator to the beginning of the detailed content.
- The catalog adopts consistent vertical rhythm between headers, descriptions, and desktop and mobile content groups.
- the palette separates the primary accent from the optional surface of filled actions; existing themes maintain fallback behavior, while the amber catalog uses deep ember and hot white text on buttons.

## Previous History

The `1.26.*` versions prior to the adoption of this changelog used time versioning. Evidence of the latest validated local version remains in `docs/RUNBOOK-CONSUMERS-ROLLOUT.md`.

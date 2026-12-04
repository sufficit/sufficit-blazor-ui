# Sufficit.Blazor.UI — architecture, build/delivery and test-strategy review

- Repository: `/mnt/sufficit/sufficit-blazor-ui`, revision `01f6953` (2026-11-27), reviewed 2026-12-01.
- Method: static reading of `src/`, `samples/`, `tests/`, `scripts/`, `eng/`, `.github/workflows/`, `package.json`, `Directory.*.props`, `.editorconfig`. Project documentation (README, docs/, DESIGN.md, CHANGELOG, AGENTS.md, skills/) was not used as evidence. XML doc comments were treated as claims.
- Not done: no build, no test run, no package inspection (another process owns that). Every number below is a static count. Test counts are attribute counts (`[Fact]`, `[Theory]`, `[Test]`, `[TestCase]`), not executed cases. The "undocumented member" count is a regex heuristic and may be off by a few.
- Paths are relative to the repository root unless absolute.

---

## 0. Key metrics

| Metric | Value | Source |
|---|---|---|
| Public components (`.razor`) | 86 (84 in `Components/`, `SUIArtwork`, `SUIThemeProvider`) | `src/**/*.razor` |
| Exported types / properties | 141 types, 927 properties, 171 methods | `eng/PublicApiBaseline.txt` (2,134 lines) |
| Source size | 87 `.razor`, 58 `.cs`, 19 `.js`, ~15.6k lines | `src/` |
| Target framework | `net10.0` only | `src/Sufficit.Blazor.UI.csproj:4` |
| Runtime dependencies | `Microsoft.AspNetCore.Components` + `.Web` 10.0.14, nothing else | `src/Sufficit.Blazor.UI.csproj:87-88` |
| Global CSS bundle | 64,849 B raw, ~11.8 KB gzip, ~10.3 KB brotli; budget 66,816 / 12,288 / 10,752 | `src/wwwroot/sufficit-ui.css`, `scripts/build-css.mjs:76-78` |
| Scoped (isolated) CSS | 32 files, 53,242 B raw, shipped unminified; budget 53,504 B | `src/Components/**/*.razor.css`, `tests/.../AssetBudgetTests.cs` |
| Authored shared CSS | 39 modules, 2,767 lines, 98,595 B | `src/styles/` |
| JS | 17 colocated modules (1,668 lines) + `sui-style.js` (97) + initializer (12) | `src/Components/**/*.razor.js`, `src/wwwroot/` |
| Theme tokens emitted by C# | 87 custom properties (27 color, 30 typography, 30 layout) + `color-scheme` | `src/Themes/SUIThemeCssWriter.cs:119-209` |
| Tokens declared in CSS `:root` | 103 distinct `--sui-*`; 112 defined anywhere in CSS; 150 distinct names referenced | `src/styles/sui-foundations.css:14-161` |
| bUnit/xUnit tests | 80 files, 349 `[Fact]` + 43 `[Theory]` (138 `[InlineData]`) | `tests/Sufficit.Blazor.UI.Tests` |
| Browser tests | 32 files, 76 `[Test]` + 74 `[TestCase]`; Playwright + axe | `tests/Sufficit.Blazor.UI.BrowserTests` |
| Visual baselines | 4 full-page PNGs (light/dark x desktop/mobile), Chromium only, 0.5% tolerance | `docs/baselines/catalog`, `CatalogBrowserTests.Baselines.cs:34-76` |
| `[Obsolete]` bridges | 23 (21 attribute-bag aliases, 2 string-severity overloads) | see section 1.6 |
| Release tags | 33; latest stable `v2.26.1123.1457`, latest pre-release `v2.26.1127.2159-rc.3` | `git tag` |

---

## 1. Component architecture

### 1.1 Taxonomy

| Family (folder) | Count | Components |
|---|---|---|
| Actions | 6 | ActionGroup, Button, CopyToClipboard, IconButton, Link, LoadingButton |
| DataDisplay | 19 | AudioPlayer, Avatar, Chip, DataTable, DateTime, Icon, List, ListItem, Pagination, RecordTable, Stat, Table, TableEmpty, TableSortLabel, Td, Text, Th, Timeline, TimelineItem |
| Feedback | 12 | Alert, EmptyState, ExpansionPanel, PendingChangesBar, ProgressCircular, ProgressLinear, SkeletonLoader, SnackbarHost, StatusBadge, StatusBanner, Toast, ToastHost |
| Forms | 14 | Autocomplete, Checkbox, ChoiceCard, DateField, FileUpload, Form, FormGrid, NumericField, Select, SelectItem, Switch, SwitchButton, TextField, ValidatedField |
| Layout | 16 | AppBar, Card, CardActions, CardContent, CardHeader, Container, Divider, Drawer, Grid, Item, Layout, PageHeader, Responsive, Section, Spacer, Stack |
| Navigation | 9 | FilterScope, FilterTree, NavGroup, NavLink, ProgressSteps, SlidingTabPanel, SlidingTabs, TabPanel, Tabs |
| Overlays | 8 | ConfirmDialog, ContextMenu, DecisionDialog, DialogHost, Menu, Popover, Popup, Tooltip |
| Artwork | 1 | Artwork |
| Themes | 1 | ThemeProvider |

Classification oddities (naming only, not behavior): `SUIExpansionPanel` lives in Feedback, `SUIPagination` in DataDisplay, `SUIFilterScope`/`SUIFilterTree` in Navigation although they implement text filtering of content, `SUIProgressSteps` in Navigation although it is a step indicator.

### 1.2 Base classes

`SUIComponentBase` (`src/Components/SUIComponentBase.cs:13`) carries `Class`, `Style`, `AdditionalAttributes`, `EffectiveClass()` and `MergeLegacyAttributes()`.

- 82 components inherit it directly (`@inherits SUIComponentBase`).
- 2 inherit it through `SUINotificationHostBase<TEntry>` (`src/Components/Feedback/SUINotificationHostBase.cs`): `SUISnackbarHost`, `SUIToastHost`.
- Exact outliers (derive from `ComponentBase`):
  1. `SUIValidatedField<TValue>` — `src/Components/Forms/SUIValidatedField.razor` (no `@inherits`; no Class/Style/attribute splat).
  2. `SUIThemeProvider` — `src/Themes/SUIThemeProvider.razor`; it redeclares its own `Class` at line 21 and has no `Style`/`AdditionalAttributes`.

The base is thin by design: it does not attach anything to the root. Consequences found in the code:

- Nine components inherit the surface but never splat `AdditionalAttributes` (the parameter is accepted and silently dropped): `SUISelectItem`, `SUIPagination`, `SUIConfirmDialog`, `SUIDecisionDialog`, `SUIFilterTree`, `SUIFilterScope`, `SUISlidingTabPanel`, `SUITabPanel` (plus the outlier `SUIValidatedField`). The same set, plus `SUISpacer`, ignores `Style`. A consumer writing `<SUIPagination data-testid="x" />` gets no error and no attribute.
- `EffectiveClass()` exists but only 15 files use it; 59 files compose classes directly with `SUIClassBuilder`. Two idioms for the same job.

### 1.3 Shared parameter conventions

Enum vs string is mixed, and the enum-typed names are inconsistent:

| Concept | Names in use | Evidence |
|---|---|---|
| Color | `ColorValue` (Button, IconButton, LoadingButton, Chip, Avatar, Checkbox, Switch, ProgressLinear, ProgressCircular, TimelineItem, Menu, SlidingTabs, Stat); `Color` enum (Text, Toast); `Color` **string** (AppBar); `IconColor` (NavLink, NavGroup) vs `IconColorValue` (Button, Select, SelectItem); `PrimaryColor`/`SecondaryColor` (DecisionDialog) | `SUIButton.razor:48`, `SUIText.razor`, `SUIAppBar.razor:17`, `SUINavLink.razor`, `SUISelect.razor.cs:34` |
| Tone | `ToneValue` (Alert, EmptyState, Section, StatusBadge) vs `Tone` (StatusBanner) vs `LeadingTone` (ChoiceCard) | `SUISection.razor:90`, `SUIStatusBanner.razor` |
| Variant | `VariantValue` enum (Button family, Chip, Card, Menu, TimelineItem) vs `Variant` **string** `"permanent"` (Drawer) | `SUIDrawer.razor.cs:33`, normalised by a `switch` at `:170-171` |
| Size | `SizeValue` enum (Button family, Chip, Avatar, ProgressCircular, Menu) vs `Size` **int** (Icon, `SUIIcon.razor:134`) vs `Size` **string** `"48px"` (SkeletonLoader, `SUISkeletonLoader.razor:35`) |
| Other strings that are closed sets | `SUIContainer.MaxWidth = "lg"` (`:11`), `SUIStack.Justify` (`:19`), `SUITimeline.TimelinePosition = "start"` (`:9`), `SUITextField.InputType = "text"` (`SUITextField.razor.cs:104`) |
| Spacing | `SUIStack.Spacing` int (`:23`), `SUIFormGrid.Spacing` int (`:34`), `SUIGrid.Spacing` **bool** (`:10`) plus `SUIGrid.Gap` int?, `SUISection.Gap` int? |
| Density | `Dense` bool on AppBar, Table, DataTable, List; global `--sui-density-scale` token; no enum, no cascade |
| Untyped | `SUITableSortLabel.InitialDirection` is `object?` (`SUITableSortLabel.razor:46`); `SUISelectItem.Value` is `object?` (deliberate, `SUISelectItem.razor:12`) |

The `*Value` suffix is a leftover of a removed object/string bridge, and a test now forbids the natural names from returning (`tests/Sufficit.Blazor.UI.Tests/PublicApiCompatibilityTests.cs:11-52`: `Assert.Null(component.GetProperty("Color"))`). The debt is therefore frozen in place by a gate.

### 1.4 Cascading values

| Provider | Value | Fixed | Consumers |
|---|---|---|---|
| `SUIThemeProvider.razor:5` | `ISUITheme` | no | **none inside the library** (no `[CascadingParameter] ISUITheme` anywhere in `src/`) |
| `SUIForm.razor:6` | `SUIValidationScope` | yes | `SUIValidatedField` |
| `SUISelect.razor:11` | `ISUISelectRegistry` | yes | `SUISelectItem` |
| `SUITh.razor:4` | `SUITh` | yes | `SUITableSortLabel` |
| `SUITabs.razor:7`, `SUISlidingTabs.razor:11` | the tabs instance | no | tab panels |
| `SUINavGroup.razor:45-47,98-99` | navigation context, rail flyout flag (named), accordion scope | mixed | `SUINavLink`, `SUINavGroup` |
| `SUIFilterScope.razor:6`, `SUIFilterTree.razor:9` | filter context / parent tree | mixed | `SUIFilterTree` |
| `SUIDialogHost.razor:36` | `SUIDialogReference` | no | `SUIConfirmDialog`, `SUIDecisionDialog`, consumer dialogs |

Nine form controls take the framework `EditContext` cascade (`SUITextField.razor.cs:18` and siblings). There is no cascade for defaults (size, density, disabled/read-only for a whole form, animation); `SUIStat` instead resolves `SUIAnimationPolicy` from `IServiceProvider` on every access (`SUIStat.razor`, `Animations` property).

### 1.5 Generics and slots

Generic components (9): `SUITable<TItem>`, `SUIDataTable<TItem>`, `SUIRecordTable<TItem>`, `SUITableSortLabel<TItem>`, `SUISelect<TValue>`, `SUIAutocomplete<TValue>`, `SUITextField<TValue>`, `SUINumericField<TValue>`, `SUIChoiceCard<TValue>`, plus `SUIValidatedField<TValue>`. Type-parameter names are enforced (`NamingConventionTests.cs:226`).

`RenderFragment` slot names in use: `ChildContent` (55), `HelperContent` (4), `Actions` (4), `MetaContent` (3), `LabelContent` (3), `HeaderContent` (3), `Content` (3), `TrailingContent`, `IconContent`, `FooterContent`, `ActionContent`, `NoRecordsContent` (2 each), then single uses: `ValueContent`, `TitleContent`, `LoadingContent`, `LeadingContent`, `FullWidthContent`, `RowTemplate`, `ItemTemplate`, `NoItemsTemplate`, `StatusTemplate`, `Trigger`, `Meta`, `Desktop`, `Mobile`, `CardHeaderContent`, `CardHeaderAvatar`, `CardHeaderActions`.

Three suffix conventions coexist: `XxxContent`, `XxxTemplate` (typed fragments, reasonable), and bare nouns (`Actions`, `Meta`, `Trigger`, `Desktop`, `Mobile`). `Meta` and `MetaContent` both exist; `Actions` and `ActionContent` both exist; empty-state slots are `NoRecordsContent` (tables) vs `NoItemsTemplate` (autocomplete).

### 1.6 `[Obsolete]` bridges still present (23)

- `UserAttributes` alias on 17 components: `SUIButton.razor:104`, `SUIIconButton.razor:89`, `SUILoadingButton.razor:145`, `SUILink.razor:23`, `SUITextField.razor.cs:156`, `SUINumericField.razor:188`, `SUISelect.razor.cs:111`, `SUIAutocomplete.razor.cs:132`, `SUIDateField.razor.cs:92`, `SUITh.razor:22`, `SUITd.razor:27`, `SUIPopover.razor:74`, `SUITooltip.razor:140`, `SUINavLink.razor:80`, `SUINavGroup.razor.cs:196`, `SUIStatusBanner.razor:84`, `SUIToast.razor:36`.
- `Attributes` alias on 4 card parts: `SUICard.razor:21`, `SUICardHeader.razor:98`, `SUICardContent.razor:13`, `SUICardActions.razor:17`.
- String-severity overloads: `src/Services/ISuiSnackbar.cs:21`, `src/Services/ISuiToast.cs:23`.

Each alias costs an `OnParametersSet` merge that allocates a dictionary per render when used (`SUIComponentBase.cs:52-61`), and a `#pragma warning disable CS0618` block. The set is frozen by `NamingConventionTests.cs:89` and `BreakingWindowContractTests.cs:43`, which is good governance; the removal is simply still pending.

### 1.7 Duplicated logic that should be shared

**Field shell.** Seven controls each hand-write the label / helper / warning / error markup and their own id derivation (`SUITextField.razor:9-110`, `SUINumericField.razor:12-66`, `SUISelect.razor:15-130`, `SUIAutocomplete.razor:10-65`, `SUIDateField.razor:10-111`, `SUIFileUpload.razor:5-19`, `SUISwitch.razor:11-64`), and nine repeat the `EditContext` + `SUIFieldBinding<T>` wiring. Parameters common to the nine field-like controls: `Disabled`, `Id`, `Value` (9/9); `Label`, `HelperText`, `Name`, `ValueChanged` (8/9); `ErrorText`, `ValueExpression` (7/9); `Invalid` (6/9). The copies have already diverged:

- Error element has `role="alert"` in Checkbox, Switch, FileUpload, ChoiceCard, SwitchButton, but not in TextField, NumericField, Select, Autocomplete, DateField (`SUICheckbox.razor:43` vs `SUITextField.razor:110`).
- The optional marker is rendered by TextField, NumericField and DateField only (`SUIFieldParts.OptionalMarker`); Select, Autocomplete and FileUpload have no `Optional`.
- `WarningText` exists on TextField, NumericField, Select only.
- `sui-field__error--reserve` (stable footprint) is applied by TextField and NumericField only.
- `HelperContent` exists on 4 of 8; `LabelContent` on 3.
- FileUpload builds helper/error ids by string concatenation in markup (`SUIFileUpload.razor:15,19`), the others through properties.

**Overlay behavior.** Eight JS modules each implement their own anchor measurement and placement: `placeMenu` (`SUISelect.razor.js:13`), `placePopover` (`SUIDateField.razor.js:27`), `placeTooltip` (`SUITooltip.razor.js:38`), `place` (`SUIPopover.razor.js:82`), `placeFlyout` (`SUINavGroup.razor.js:7`), `position` (`SUIContextMenu.razor.js:30`), plus `SUIMenu.razor.js` and `SUIPopup.razor.js`. Escape handling is implemented seven times (Drawer, DateField, Popover, Select, Popup, DialogHost, ContextMenu). `SUIPopover.razor.js` already exports pure helpers (`sidesFor`, `coordinates`, `overflow`) that nothing else imports. The only cross-module reuse is `SUIAutocomplete.razor.js:1` re-exporting from `SUISelect.razor.js?v=3`.

Layering is also split: Select, Autocomplete, DateField, Menu, ContextMenu, Popup and Popover use the native Popover API (top layer); `SUIDialogHost` is a `div role="dialog"` with z-index and a hand-written focus loop (`SUIDialogHost.razor:11-20`, `SUIDialogHost.razor.js`); the drawer is a third mechanism (`inert` + document keydown). The host keeps one `_current` request (`SUIDialogHost.razor.cs:89,118`), so dialogs do not stack.

**Id generation.** 23 call sites each build `"sui-<name>-" + Guid.NewGuid()` (for example `SUITextField.razor.cs:160`, `SUISelect.razor.cs:116`, `SUIMenu.razor:40`, `SUIPopover.razor:85`). No shared helper; three spellings (`$"…{Guid:N}"`, `"…" + Guid.ToString("N")`, raw `Guid` in `SUIValidatedField.razor:8`).

**Class building.** `SUIClassBuilder` is used consistently (strength), but the `sui-btn--{variant} sui-btn--color-{color} sui-btn--{size}` triple is rebuilt in `SUIButton.razor:10-17`, `SUIIconButton`, `SUILoadingButton` and `SUIMenu.razor:9-14`. `SUIClassBuilder.Slug(object?)` (`SUIClassBuilder.cs:59`) calls `ToString().ToLowerInvariant()` on an enum on every render; its doc comment still describes "parameters typed `object` to accept both enum families", which the code no longer has (comment/code mismatch).

**Icons.** Two vocabularies: 66 names resolved by a `switch` in `SUIIcon.razor:35-116`, and 110 SVG-markup string constants in `SUIIcons.cs` / `SUIIcons.Navigation.cs`. Every `Icon` parameter is a `string`. An unknown name silently draws a circle (`SUIIcon.razor:115`), so a typo is invisible at compile time and at run time.

---

## 2. Theming end to end

### 2.1 Model

- Contract `ISUITheme` (`src/Themes/ISUITheme.cs:16`): `Palette`, `Typography`, `Layout`, `IsDark`.
- `SUIPalette` (27 init properties), `SUITypography` (30), `SUILayout` (30): immutable records whose values are **CSS strings** (`"#2563eb"`, `"calc(28px * var(--sui-density-scale))"`, `"0 0 0 3px var(--sui-color-primary-soft)"`).
- Presets: `SUITheme.Light`, `Dark`, `LinearInspiredLight`, `LinearInspiredDark` (`src/Themes/SUITheme.cs:17-75`); `DefaultSUITheme` singleton.
- Registration: `AddSufficitUI(opts => opts.Theme = …)` captures one instance and registers it as scoped (`src/ServiceCollectionExtensions.cs:32`).

### 2.2 Provider and token publication

`SUIThemeProvider.razor:5-9` renders a wrapper `<div class="sui-root" data-sui-theme="light|dark">` and an inline `<style nonce>` whose content is `SUIThemeCssWriter.Write(theme)`. The writer emits 87 declarations under the selector `:root,.sui-root[data-sui-theme]` (`SUIThemeCssWriter.cs:44`) plus `color-scheme`.

Every value passes a structural validator (`IsSafeValue`, `:70-92`): rejected characters, balanced quotes/parentheses, function allow-list (`:55-61`), 400-character cap; a failing value falls back to the default token instead of breaking the block (`:214-221`). This is a real defence against tenant-supplied brand colors and is well tested (`ThemeInjectionTests.cs`).

The static stylesheet repeats the defaults: `:root { … }` at `sui-foundations.css:14-161` and a dark block at `:163-187` on `[data-sui-theme="dark"], :root.theme-dark, .theme-dark`.

### 2.3 Light/dark, overrides, density

- Dark is a boolean on the theme. There is no `prefers-color-scheme` rule and no `light-dark()` use anywhere in `src/styles` or the scoped CSS (0 matches each), so "follow the system" must be implemented by each host (the Showcase does it with its own `wwwroot/theme.js`).
- Per-consumer override paths: (a) supply an `ISUITheme` (C#), (b) pass `Theme` to the provider, (c) override custom properties in CSS. Path (c) is fragile: the provider's inline `<style>` targets `:root` and appears after the host stylesheets, so a host rule `:root { --sui-color-primary: … }` loses on source order.
- Nested or scoped themes do not work. Because every provider writes to `:root` **and** to every `.sui-root[data-sui-theme]`, a second provider (a dark sidebar, a per-tenant preview pane) overwrites the tokens of the whole document; the last block in document order wins. There is no test for nested providers.
- Density: one cascading token `--sui-density-scale` (`sui-foundations.css:146-152`, `SUILayout.DensityScale`) drives control heights and paddings through `calc()`. Good design; a subtree can be tightened with plain CSS. In parallel, four components keep an ad-hoc `Dense` bool.

### 2.4 Token layers and counts

| Layer | Where | Count | Notes |
|---|---|---|---|
| Emitted by the C# model | `SUIThemeCssWriter.cs:119-207` | 87 | themeable from C# |
| Declared in CSS `:root` | `sui-foundations.css` | 103 | 85 overlap with the writer |
| CSS-only (not in the C# model) | same | 18 | `--sui-state-hover/selected/pressed/soft`, `--sui-dur*`, `--sui-ease*`, `--sui-focus-ring/offset*`, `--sui-radius-control`, `--sui-field-height`, `--sui-field-padding-inline`, `--sui-nav-item-h*`, `--sui-transition-duration` |
| Writer-only (no CSS default) | writer | 2 | `--sui-focus-color`, `--sui-focus-shadow` (used with `var(…, fallback)`) |
| Component hooks set at run time through `data-sui-style` | `sui-style.js`, 8 components | 24 | `--sui-tooltip-*`, `--sui-drawer-width`, `--sui-form-grid-*`, … |
| Referenced but never defined or set anywhere | CSS | 10 | see below |
| Defined but never referenced in CSS | CSS | 3 | `--sui-color-light`, `--sui-state-pressed`, `--sui-state-soft` |

Structurally there are two layers, not three: a **semantic** layer (`--sui-color-primary`, `--sui-surface-2`, `--sui-text-secondary`) and a partial, CSS-only **component** layer (`--sui-tooltip-*`, `--sui-nav-*`, `--sui-field-*`, private `--_btn-*`/`--_chip-*`/`--_stat` locals). There is no **primitive** layer (no color ramp such as `blue-600`); semantic tokens hold literals directly, and the dark preset is a second set of literals.

Token defects found by cross-referencing definitions and uses:

- `src/styles/sui-artwork.css:29` — `.sui-artwork__lead { stop-color: var(--sui-primary); }`. No token named `--sui-primary` exists in CSS, the writer or any component code, and there is no fallback, so the declaration is invalid at computed-value time. Probably meant `--sui-color-primary`. Needs a visual check.
- `src/Components/Overlays/SUIPopup.razor.css:15` — `var(--sui-shadow, …)`; the real tokens are `--sui-shadow-1/2/3`, so the fallback literal is always used and themes cannot restyle the popup shadow.
- `src/Components/Forms/SUIFileUpload.razor.css:7` — `--sui-opacity-disabled` is never defined (fallback `.55` always applies).
- `--sui-popover-background`, `--sui-popover-color`, `--sui-status-banner-*` (5) are undocumented consumer hooks with literal fallbacks; `SUIPopover.razor.css:12-14` hard-codes `rgba(17,24,39,.95)` instead of deriving from the palette, so the popover does not follow the theme.
- 27 hard-coded color literals outside the foundations (for example `SUIChoiceCard.razor.css:99-100` `#15745f`/`#dff3ee`, `SUIStat.razor.css:1-7` gradient partners, `sui-shared-overlay-spinner.css:14-15`).

### 2.5 Comparison with a W3C Design Tokens (DTCG) pipeline

| DTCG-style pipeline | This repository |
|---|---|
| One source of truth (token JSON with `$value`/`$type`) | Four hand-maintained copies of the default palette: `SUIPalette.cs` defaults, `SUITheme.Dark` (`SUITheme.cs:19-32`), CSS `:root` block, CSS dark block. `ThemeParityTests.cs:19` compares literal colors token by token, which contains the drift but does not remove the duplication |
| Typed tokens (color, dimension, duration, shadow, fontFamily) | Every token is a `string`; type errors surface only as a silently substituted default (`SUIThemeCssWriter.cs:216`) |
| Alias graph in the model (`{color.primary}`) | Aliases are CSS `var()` text inside C# strings (`SUIPalette.PrimarySoft`, `SUILayout.FocusShadow`); the model cannot resolve or validate them |
| Primitive → semantic → component tiers | Semantic + ad-hoc component tier; no primitives |
| Build step generates CSS, platform code, docs | No generation; the mapping name ↔ property is 87 hand-written `Append` lines |
| Modes (light/dark/high-contrast/density) as token sets | `IsDark` bool plus preset objects; density is a scalar; no high-contrast set (only `forced-colors` rules) |
| Export to design tools | None |

Strong points relative to typical in-house systems: the output is plain custom properties (no runtime CSS-in-JS), the injection surface is validated, contrast can be computed in C# (`SUIColorContrast.cs`), and a contract test suite pins token usage (`DesignTokenContractTests.cs`, `TypographyRampContractTests.cs`, `ChipContrastTests.cs`).

---

## 3. CSS

### 3.1 Authoring, build, shipping

- **Shared layer**: 39 modules in `src/styles/`, entry `sui-entry.css` with 37 `@import`s (`sui-foundations.css:1` itself imports `sui-buttons.css`). Classes are BEM-like with the `sui-` prefix (`.sui-btn`, `.sui-btn--filled`, `.sui-btn__label`).
- **Build**: `scripts/build-css.mjs` bundles and minifies with `lightningcss` 1.33.0 into `src/wwwroot/sufficit-ui.css`, checks raw/gzip/brotli budgets (`:76-78`, `:97-101`), and in `--check` mode fails when the committed bundle is stale (`:103-107`). The bundle is **committed**; Node is a contributor/CI dependency, not a consumer or `dotnet build` dependency.
- **Legacy copies**: the same script copies all 39 source modules to `src/wwwroot/styles/` (`:112-125`), so the package ships the unminified sources a second time (98,595 B of static web assets) "to preserve legacy asset URLs".
- **Scoped layer**: 32 `.razor.css` files (53,242 B) compiled by the Razor SDK into `Sufficit.Blazor.UI.<hash>.bundle.scp.css`, imported through the host's `{App}.styles.css`. Not minified, not processed by lightningcss, not covered by the gzip/brotli budget (only a raw-size cap in `AssetBudgetTests.cs`).
- A consumer therefore loads ~118 KB raw of CSS (bundle + scoped) for any page, regardless of which components it uses.

### 3.2 Cascade and scoping

- `@layer`: **not used** (0 matches). Override strength relies on single-class specificity and import order (`sui-entry.css` comment: "in cascade order"). A consumer cannot place its overrides above or below SUI deterministically, and SUI's `:root { overflow-wrap: anywhere; }` (`sui-foundations.css:215`) and reduced-motion `!important` rule (`:354-360`) apply to the host document.
- Two scoping strategies coexist without a visible rule: global `sui-` classes for most components, CSS isolation for 32. Isolation needs `::deep` 64 times in 14 files (29 in `SUITimeline.razor.css` alone) because children are other components. Some scoped files are hand-minified one-liners (`SUIStat.razor.css`), others are formatted.
- The split matters operationally: a host that forgets `{App}.styles.css` gets the global look but silently loses 32 components' scoped rules (tooltip, dialog host, tabs, date field, stat, timeline…). `scripts/validate-package.sh` checks the import exists in a generated app, which is the right gate for the package, but nothing warns a real consumer.
- `!important`: 4 real uses, all justified (reduced motion `:358-365`, rail `display:none`).

### 3.3 Budgets

Present and enforced three times: `scripts/build-css.mjs:76-78`, `tests/.../AssetBudgetTests.cs` (bundle, per-module JS 12 KiB, total JS brotli 17,920 B, scoped CSS 53,504 B), `tests/.../FileSizeBudgetTests.cs:90`. The same numbers are maintained by hand in three files. The budget comment block in `build-css.mjs:14-75` records at least twelve upward ratchets since September (56.2 KB → 64.8 KB raw, +15%), each "measured × 1.03". The gate documents growth; it has not constrained it.

### 3.4 Modern CSS usage

| Feature | Use | Evidence |
|---|---|---|
| Custom properties | pervasive | 150 distinct `--sui-*` |
| `color-mix()` | yes (72 occurrences) | state tint scale `sui-foundations.css:39-42` |
| Logical properties | mostly (120 occurrences) | 19 physical leftovers: `.sui-mr-2`/`.sui-ml-2` (`:234-235`), `.sui-field__helper` `padding-left` (`:314,316`), `SUIAutocomplete.razor.css:3,22`, `SUIPopover.razor.css:40-62`, `sui-shared-switch.css:27`, `SUISlidingTabs.razor.css:42`, `SUIStat.razor.css:17` |
| `:dir(rtl)` | 6 rules (progress bar, drawer) | `sui-shared-progress-linear.css:23,34`, app-shell `:78-81` |
| `:has()` | 16 | |
| `:is()` / `:where()` | 24 | |
| `:focus-visible` | 24, shared ring tokens | `--sui-focus-ring` |
| Popover API (`[popover]`, `:popover-open`) | yes | Select, Menu, Popup, Popover, ContextMenu, DateField |
| Anchor positioning | one place, behind `@supports` | rail flyout, `…flyouts-2.css:85,125-127` |
| `prefers-reduced-motion` | centralised, one rule + spinner exception | `sui-foundations.css:354-366` |
| `forced-colors` | yes | `sui-foundations.css:373`, `sui-checkbox.css:85`, `sui-artwork.css:56` |
| `prefers-contrast` | 1 | scoped |
| Dynamic viewport units, safe-area insets | yes | 7 + 8 |
| Pointer/hover media | 10 | |
| `@layer` | no | |
| Container queries | no (17+20 `@media` width queries instead) | components respond to the viewport, not to their container |
| `light-dark()`, `prefers-color-scheme` | no | |
| `@starting-style` | no (entry animations use keyframes) | |
| CSS nesting, `@property`, subgrid, `text-wrap`, `content-visibility`, view transitions | no | |

### 3.5 Dead or duplicated rules

- Legacy size aliases kept in parallel: `.sui-icon--sm/md/lg` beside `--small/--medium/--large` (`sui-foundations.css:263-265`), flagged for removal in the comment.
- Legacy dark selectors `:root.theme-dark, .theme-dark` (`:164-165`).
- `sui-components.css` and three files named `sui-shared-navigation-…-1/2/3.css` look like a mechanical split by line budget rather than by concern (the names are sentence-length and numbered).
- No tool detects unused selectors; nothing in CI lints CSS (no stylelint).

---

## 4. JavaScript

### 4.1 Inventory

| Module | Lines | Exports | Purpose |
|---|---|---|---|
| `wwwroot/Sufficit.Blazor.UI.lib.module.js` | 12 | `beforeWebStart`, `afterWebStarted`, `beforeStart`, `afterStarted` | Blazor JS initializer; starts `sui-style.js` |
| `wwwroot/sui-style.js` | 97 | `startSuiStyle`, `applySuiStyle` | One document-level `MutationObserver` that applies `data-sui-style="--sui-x:…"` through CSSOM so computed values work under `style-src-attr 'none'` |
| `Actions/SUICopyToClipboard.razor.js` | 49 | `copyText` | Clipboard with fallback |
| `Actions/SUILoadingButton.razor.js` | 58 | `register`, `release` | Instant pressed feedback before the round trip |
| `DataDisplay/SUITable.razor.js` | 16 | `initialize` | Row keyboard activation |
| `Forms/SUIAutocomplete.razor.js` | 19 | `connect`, `disconnect` (+ re-export from Select) | Key prevention |
| `Forms/SUIDateField.razor.js` | 178 | 5 | Popover placement, focus, keyboard |
| `Forms/SUINumericField.razor.js` | 66 | `configure`, `disconnect` | Wheel/keyboard policy |
| `Forms/SUISelect.razor.js` | 177 | 5 | Listbox placement and keyboard |
| `Layout/SUIDrawer.razor.js` | 51 | `initialize` | Breakpoint, Escape, inert |
| `Navigation/SUINavGroup.razor.js` | 116 | 4 | Rail flyout placement |
| `Navigation/SUISlidingTabs.razor.js` | 41 | `initialize`, `update` | Indicator geometry |
| `Navigation/SUITabs.razor.js` | 23 | `initialize`, `reveal` | Scroll into view, key prevention |
| `Overlays/SUIContextMenu.razor.js` | 105 | `open`, `close`, `focus` | Positioning and focus |
| `Overlays/SUIDialogHost.razor.js` | 150 | 4 | Focus trap, Escape, scroll lock |
| `Overlays/SUIMenu.razor.js` | 25 | `connect`, `disconnect` | Toggle/key wiring (hand-minified) |
| `Overlays/SUIPopover.razor.js` | 209 | 6 | Hover/focus popover placement |
| `Overlays/SUIPopup.razor.js` | 70 | `sync`, `disconnect` | Popover sync |
| `Overlays/SUITooltip.razor.js` | 315 | 2 | Tooltip placement (5 lines under the 320-line budget) |

### 4.2 Loading pattern

- Per-component lazy `import()` on first interactive use, cached in a field (`SUISelect.Interop.cs:16-18`, `SUIDialogHost.razor.cs:53-55`, 17 call sites). No global script tag is required; `NamingConventionTests.cs:245` enforces "colocated and never loaded globally", and `StandardsDefaultsTests.cs:64` proves a table without row click loads no script.
- The one global behavior is the initializer, with a documented manual fallback for hosts without the static-assets manifest (`sui-style.js:1-11`).
- Module URLs are string literals with the `_content/Sufficit.Blazor.UI/` prefix repeated 17 times; three carry a hand-maintained cache-buster (`?v=3` at `SUISelect.Interop.cs:18` and `SUITabs.razor:153`, `?v=1` at `SUISlidingTabs.razor:151`), the other fourteen have none. Colocated `.razor.js` files are not fingerprinted by the SDK, so after a package update a browser may keep an old module against a new assembly unless the host sets cache headers. The inconsistency shows the problem was noticed and patched per module.
- Disposal is handled per component with a repeated `catch (JSException or JSDisconnectedException or InvalidOperationException)` block (8 sites).
- No JS unit tests run in CI: `scripts/tests/tabs-interop.test.mjs` exists but nothing references it (not in `package.json` scripts, not in any workflow). No ESLint, no type checking (`// @ts-check`/JSDoc types absent).

---

## 5. Public API surface and guards

| Guard | Present | Evidence / limits |
|---|---|---|
| Reviewed API baseline | yes | `eng/PublicApiBaseline.txt` (2,134 signatures) compared in both directions by `PublicApiCompatibilityTests.cs:73-125`; update requires `SUI_UPDATE_PUBLIC_API=1` |
| Package validation (ApiCompat) | yes, with a stale baseline | `EnablePackageValidation` (`csproj:53`), `PackageValidationBaselineVersion` = `2.26.918.1935` (`csproj:62`); latest stable tag is `v2.26.1123.1457`. The comparison window is ten weeks wide, and `src/CompatibilitySuppressions.xml` already suppresses six removed generic types (`CP0001`) and several members, so breaks inside the window are invisible |
| Nullable | yes | `csproj:6` |
| Warnings as errors | yes, locally and in CI | `Directory.Build.props:19`, `build.yml` `-warnaserror` |
| .NET analyzers | SDK default level only | `Directory.Build.props:20`; the comment explains why `latest-recommended` was deferred (CA1716, CA1822, CA1816) |
| XML docs | partially enforced | `GenerateDocumentationFile` + CS1591 as error covers `.cs` files. Razor-generated classes suppress CS1591, so members declared in `@code` are not checked: roughly 256 public members in `.razor` files have no summary (`SUINavLink.razor` ~30, `SUINumericField.razor` ~16, `SUIButton.razor` ~15, `SUIIconButton.razor` ~13, `SUIRecordTable.razor` ~11). The csproj comment "Every public member carries a summary; with warnings as errors, CS1591 keeps it that way" (`csproj:64-65`) is false for most of the component surface, including the core `ColorValue`/`VariantValue`/`SizeValue` parameters of `SUIButton` (`SUIButton.razor:48-53`) |
| File-size budgets | yes | `FileSizeBudgetTests.cs`: razor 250, C# 450, CSS module 200, JS 320, tests 400 lines; a frozen debt list of two files. Note the C# ceiling (450) is looser than the workspace rule of 400: `SUISelect.razor.cs` (422) and `SUIAutocomplete.razor.cs` (413) pass the test and break the rule |
| One type per file | not enforced | 7 files hold several types: `Components/SUIEnums.cs` (15 enums), `Services/ISuiDialogService.cs` (4), `ISuiToast.cs` (2), `ISuiSnackbar.cs` (2), `DataDisplay/SUITableQuery.cs` (2), `Artwork/SUIArtworkEnums.cs` (2), `Navigation/SUINavGroup.razor.cs` (2) |
| Architecture / naming tests | yes, broad | `NamingConventionTests.cs` (11 tests: prefix, namespaces, parameter casing, `OnXxx`/`XxxChanged`, colocated assets, JS loading), `NoThirdPartyUiFrameworkTests.cs` (4), `BreakingWindowContractTests.cs` (4), `DesignTokenContractTests.cs` (7), `StyleContractTests.cs` (13), `SUIComponentBaseTests.cs` |
| Formatting / lint | no | `.editorconfig` rules are `suggestion` only; no `dotnet format --verify-no-changes`, stylelint or ESLint in CI. Visible effect: compressed style in `SUIMenu.razor`, `SUIRecordTable.razor:35-38`, `SUIMenu.razor.js` beside conventionally formatted files |
| Static security analysis | yes | CodeQL for C# and JS, weekly (`.github/workflows/codeql.yml`) |
| File-name casing | inconsistent | `ISuiDialogService.cs`, `ISuiSnackbar.cs`, `ISuiToast.cs`, `DefaultSuiTheme.cs` contain `ISUI…`/`DefaultSUI…` types |

Other API-shape observations:

- Components expose implementation members as `protected` on unsealed public classes (`SUIButton.IsLoading`, `GetRel()`, `GetIconClass()`, `OnClickHandler`, `SUIButton.razor:41,113,123,128`), which makes them part of the supported surface. `SUIButton` also implements `IDisposable` with an empty `Dispose()` (`:186`).
- `ISUIDialogService.ShowAsync<T>(string title, IDictionary<string, object?>? parameters)` (`ISuiDialogService.cs`) is stringly typed on both ends: parameter names are strings and the result is `Task<object?>`. A renamed dialog parameter fails at run time inside `DynamicComponent`.
- The interface has a default-implemented overload that throws `NotSupportedException` for non-default options (`ISuiDialogService.cs:24`), a compatibility shim baked into the contract.

---

## 6. Packaging, versioning, release

### 6.1 Package properties

- `Microsoft.NET.Sdk.Razor`, `net10.0` only, `SupportedPlatform browser` (`csproj:1-4,91`). The validation script explicitly rejects a `net9.0` asset (`validate-package.sh`).
- Symbols and source: `IncludeSymbols`, `snupkg`, `PublishRepositoryUrl`, `EmbedUntrackedSources`, `ContinuousIntegrationBuild` on GitHub Actions, `Deterministic` (`csproj:35,66-71`). SourceLink is implicit in the .NET 8+ SDK. Good.
- README, icon and third-party notices are packed (`csproj:75-81`); MIT license expression.
- Dependencies: exact floor `10.0.14` for both ASP.NET packages (`csproj:87-88`). For a library this floor is the latest servicing patch, so a consumer pinned to an earlier 10.0.x gets a forced upgrade or NU1605. A library normally declares the lowest patch it needs. (The Showcase sample itself mixes `WebAssembly` 10.0.15 with `DevServer` 10.0.14.)
- Static web assets shipped: `sufficit-ui.css`, 39 legacy CSS copies, the scoped bundle, 17 `.razor.js`, `sui-style.js`, the initializer.
- Trimming / AOT: **no annotations at all** — no `IsTrimmable`, `IsAotCompatible`, `EnableTrimAnalyzer`, `DynamicallyAccessedMembers` or `RequiresUnreferencedCode` anywhere in `src/`. Reflection-shaped code exists: `DynamicComponent` with a parameter dictionary (`SUIDialogHost.razor:37`), `Convert.ChangeType` to `TValue` (`SUISelect.razor.cs:406`), `BindConverter.TryConvertTo<TValue>` (`SUITextField.razor.cs:305,343`). The published WASM Showcase exercises the trimmed path in practice, but the library gives consumers no analyzer-backed guarantee.
- No `global.json`: CI uses `10.0.x`, so the SDK feature band floats.

### 6.2 Versioning

- Scheme `2.yy.MMdd.HHmm[-label.N]` generated from the UTC clock or parsed from the tag (`scripts/release_version.py`, `csproj:21-33`); assembly version strips the label. The major is pinned at 2 because five legacy SemVer versions on NuGet.org cannot be deleted. Unit tests cover the script (`scripts/test_release_version.py`).
- Consequences for consumers floating on `2.*`:
  - Every stable tag is delivered on the next restore; the publish workflow says so itself (`publish.yml`, step summary: "Every consumer pinned to `2.*` receives this on their next restore").
  - The version carries no compatibility signal. A breaking removal and a typo fix look the same; the only protection is the API baseline review and package validation, and the latter compares against a ten-week-old baseline with suppressions.
  - The major can never be used to signal a break without abandoning the calendar scheme, so "breaking windows" are a process convention (`BreakingWindowContractTests.cs`), invisible to NuGet.
  - `AssemblyVersion` changes on every release (`csproj:30`). Irrelevant for modern .NET binding, but any strong-name-sensitive tooling sees a new identity each time.
  - Restores are non-reproducible for floating consumers by construction; a lock file is the consumer's only defence.
- Pre-release channel: present and correct (`-rc.N` tags, `--channel` detection, floating `2.*` excludes pre-releases). Three RCs of `2.26.1127.2159` are the newest tags.

### 6.3 Publish workflow gates (`.github/workflows/publish.yml`)

Tag `v*` → `gates` job reuses `build.yml` (CSS check, build with warnings as errors, pack + package validation + generated-consumer smoke test, bUnit, Playwright on three browsers, Lighthouse) → `publish` job in the `production` environment → re-pack with the tag version → `validate-package.sh` again → NuGet Trusted Publishing through GitHub OIDC (no stored API key) → `dotnet nuget push`.

Strengths: actions pinned by commit SHA, least-privilege `permissions`, OIDC, environment protection, concurrency control without cancel on publish, tag-format validation before packing.

Weaknesses:

1. **Half of the browser suite does not gate a release.** `ShowcaseBrowserTests` (15 partial files, 76 of the 150 browser test attributes, including `MigrationContracts`, `MoneyWheel`, `TableVirtualization`, `DrawerLayers`, `Workspace`) call `Assert.Ignore` unless `SUI_SHOWCASE_URL` is set (`ShowcaseBrowserTests.cs:15-16`). `build.yml` never sets it; only `pages.yml` does, on Chromium, and `pages.yml` is not part of the publish gates. In the release pipeline these tests report as ignored on all three browsers.
2. The published artifact is rebuilt after the gates rather than promoted from them. Determinism makes this low risk, but the tested `.nupkg` and the pushed `.nupkg` are different files.
3. All tests run against a `ProjectReference`; only the generated smoke app in `validate-package.sh` consumes the real package (one page, HTTP-level greps, no browser).
4. `PackageValidationBaselineVersion` is bumped by hand (`csproj:57-62` says "Bump it when a release goes out").
5. The `gates` job is granted `contents: write` and `pull-requests: write` because the reused workflow contains the baseline-refresh job, which can never run on a tag.
6. No code-coverage collection (`coverlet.collector` is referenced by both test projects and never invoked), so there is no measured floor.

---

## 7. Samples

| Project | What it is | Evidence |
|---|---|---|
| `samples/Sufficit.Blazor.UI.Demos` | Razor class library with the shared content: 86 `Examples/SUI*Example.razor` (one per component), `Gallery.razor` (363 lines), two `Compositions`, `DemoBase.cs`, generated `catalog.json` (334 KB, embedded) and `DemoCatalog.Generated.cs` | `Demos.csproj` |
| `samples/Sufficit.Blazor.UI.Catalog` | ASP.NET host, **Interactive Server** globally (`App.razor:19,23`), used by Playwright/axe/Lighthouse; has fixtures for strict CSP (`Program.cs:29-35`, `?csp=strict`), sub-path hosting (`PathBase`), and consumer-specific pages (`IdentityUsersFilter`, `FieldActions`, `FieldHelpers`, `InteractionReview`, `CspProbe`, `Interop`) | `Catalog/Program.cs` |
| `samples/Sufficit.Blazor.UI.Showcase` | **Standalone WebAssembly** site published to GitHub Pages: home, all components, per-component document + playground, patterns, theme editor/preview | `Showcase/Program.cs`, `Components/*.razor` |

Generation and verification:

- `scripts/generate-catalog.py` walks `src/**/*.razor`, fails if a component has no example (`Missing executable example`), extracts parameters and `<summary>` text by regex, inlines the used `DemoBase` members into a standalone snippet, and writes `catalog.json` + the type registry. `--check` fails CI when stale.
- `scripts/check-catalog-examples.py` writes every catalog snippet into a temporary Razor project and compiles it with warnings as errors, so the text behind the "copy" button is proven to compile.
- `CatalogMetadataTests`, `ReadmeCatalogTests`, `CatalogImprovementTests` pin catalog metadata.
- `pages.yml`: CSS check → catalog checks → bUnit → `dotnet publish` Showcase → `prepare-pages.py` (base href, 404 copy, `.nojekyll`, asset presence) → serve locally → `ShowcaseBrowserTests` on Chromium → deploy on `main`.

Limits: parameter extraction is a regex over source text (`generate-catalog.py`, `re.finditer(...)`), not Roslyn or reflection, so unusual declarations are skipped silently (the one-line `{get;set;}="…";` style in `SUIRecordTable.razor:28-38` and `SUIMenu.razor:29-31` is exactly the shape a regex tends to miss — worth verifying in `catalog.json`). The catalog UI and family labels are Portuguese only (`families` map, line 6). One example per component means variants are not individually addressable or testable.

---

## 8. Tests

### 8.1 Inventory by kind

| Kind | Where | Size | Notes |
|---|---|---|---|
| bUnit rendering / behavior | `tests/Sufficit.Blazor.UI.Tests` (xUnit 2.9, bUnit 2.11) | ~64 of 80 files use a bUnit context; 392 test methods | `RenderContract*Tests` per family (64 methods), plus focused files per defect/feature |
| Contract / architecture (source-text and reflection) | same project | ~16 files | Naming, public API, file size, asset budgets, design tokens, style contracts, no-third-party, breaking window, theme parity/injection, typography ramp |
| Browser functional | `tests/Sufficit.Blazor.UI.BrowserTests` (NUnit 5, Playwright 1.64) | 150 test attributes | 74 against the Catalog (run in `build.yml`), 76 against the Showcase (run only in `pages.yml`) |
| Accessibility (axe) | `AccessibilityBrowserTests.cs` (10) + catalog tests | axe across viewports and themes, reduced motion + dark scheme, focus visibility, tab order, text-spacing override, landmarks/heading order, live regions, labelled images | whole-page scans of the catalog |
| Visual regression | `CatalogBrowserTests.Baselines.cs` | 4 full-page screenshots, 0.5% pixel tolerance, Chromium only, refresh through a reviewed PR job | page-level, not component-level |
| Performance | `PerformanceBudgetBrowserTests.cs` (5), Lighthouse job | transfer size, LCP, CLS (Chromium only); Lighthouse performance ≥ 0.95, accessibility/best-practices/SEO = 1.0, payload budgets (`eng/lighthouse-budget.json`) | |
| Security posture | `StrictCspBrowserTests.cs`, `ThemeInjectionTests.cs` | strict `style-src-attr 'none'`, token injection | |
| Package smoke | `scripts/validate-package.sh` | generated RCL + generated Blazor app, root and `/app` path base | HTTP greps, no browser |
| Script tests | `scripts/test_*.py` | version and NuGet cleanup scripts | run in `build.yml` |
| JS unit | `scripts/tests/tabs-interop.test.mjs` | 1 file | **not executed anywhere** |

Browsers: Chromium, Firefox, WebKit matrix for the Catalog suite (`build.yml`, `fail-fast: false`); nine `Assert.Ignore` branches restrict clipboard, visual baselines, forced-colors, transfer-size and layout-shift checks to Chromium.

### 8.2 Tests per component (bUnit references; R = times rendered in a test)

No bUnit test at all: **`SUIActionGroup`, `SUICardActions`, `SUICardContent`, `SUIItem`, `SUIResponsive`**.

Never rendered in bUnit (name appears only in a source-text assertion or comment): **`SUIContextMenu`, `SUILayout`, `SUIPageHeader`**. `SUIContextMenu` has one browser test file; the other two are covered only incidentally by catalog pages.

Thin (rendered once or twice): `SUIAudioPlayer`, `SUIDivider`, `SUIList`, `SUIRecordTable`, `SUISpacer`, `SUIStack`, `SUISlidingTabs`, `SUIStatusBadge`, `SUITimeline`, `SUIValidatedField`, `SUIAvatar`, `SUIAppBar`, `SUIGrid`, `SUIListItem`, `SUIMenu`, `SUIPopup`, `SUIProgressCircular`, `SUIExpansionPanel`, `SUIStatusBanner`, `SUIToast`, `SUIPendingChangesBar`.

Best covered: `SUITextField` (12 files, R30), `SUIButton` (9, R18), `SUINumericField` (9, R17), `SUILoadingButton` (6, R15), `SUIStat` (4, R14), `SUITable` (7, R13), `SUISelect` (8, R12), `SUISection` (5, R12), `SUIIconButton` (5, R12), `SUIConfirmDialog` (4, R12), `SUICheckbox` (6, R10).

Every component has exactly one example in the Demos project, so each is at least rendered by the catalog axe and screenshot runs.

### 8.3 Flakiness mitigations

- Web-first assertions dominate: 303 `Expect(...)` calls against 13 `WaitForTimeoutAsync` and 1 `Task.Delay`.
- Dedicated helpers `LayoutProbe.cs` and `ThemeSwitch.cs` document and remove layout/theme races.
- Screenshots disable animations and hide the caret, wait for `document.fonts.ready` and a `[data-catalog-ready]` marker (`CatalogBrowserTests.Baselines.cs:43-58`).
- Reduced-motion emulation is used in 9 places.
- CI surfaces failing assertions as annotations and uploads diagnostics per browser.
- No retries are configured (0 `[Retry]`), which keeps real flakes visible. Parallelism is per fixture (`ParallelScope.Self`).

### 8.4 What is not covered

- **Render modes.** The Catalog is Interactive Server with prerendering; the Showcase is standalone WASM. There is no static-SSR page (no interactivity), no `InteractiveAuto`, no per-page/per-component render mode, and no enhanced-navigation scenario — yet the code has branches written for them (`SUIDialogService.cs:38-41` comment about the server-to-WASM transition; `sui-style.js` comments about static SSR and enhanced navigation). `PlainFormSubmissionTests.cs` covers form posts at the bUnit level only.
- **RTL.** No test sets `dir="rtl"` on a component. The only RTL content is two Arabic paragraphs in `Gallery.razor:144,278`. The `:dir(rtl)` drawer and progress rules and the DateField arrow-key inversion (`SUIDateField.razor.cs:288-291`) are untested.
- **Localization / culture.** A few numeric culture tests exist (`NumericFieldCultureTests`, `TextFieldNumberCultureTests`); nothing verifies that built-in strings can be replaced as a set.
- **Component-level visual regression.** Four full-page images at 0.5% tolerance: on a 1440-wide full-page screenshot a changed 40×40 px icon is far below the threshold.
- **Firefox/WebKit for half the suite** and **release gating of the Showcase suite** (section 6.3).
- **Keyboard**: reasonably covered (Escape, Tab, Shift+Tab, arrows, Home/End, Enter, Space appear ~120 times across both projects), concentrated on Select, DateField, Tabs, Menu, Dialog.
- **Trimmed/AOT build correctness**: only implicitly, through the Showcase publish in `pages.yml`.
- **Coverage measurement, mutation testing, JS unit tests**: none.
- **Nested theme providers, host without `AddSufficitUI`, host without the scoped stylesheet**: none.

---

## 9. Feature completeness

### 9.1 Present components

See the table in section 1.1 (86 components). Notable capabilities read from the parameters:

- `SUITable<TItem>`: row template, optional virtualization (`Virtualize`, `ItemSize`, `OverscanCount`), row click with keyboard, row class/style functions, mobile stacking, loading state.
- `SUIDataTable<TItem>`: server paging through `LoadPage(SUITableQuery, CancellationToken)`, `SortKey`/`SortDirection`, stale-data and retry states, pagination.
- `SUITextField<TValue>`: text, number, temporal native inputs (`SUITextField.Temporal.cs`), multiline, clearable, password reveal, datalist suggestions, monospace.
- `SUIAutocomplete<TValue>`: async search with cancellation, debounce, min characters, item template.
- `SUIDateField`: own calendar popover, culture-aware, min/max.
- `SUIDrawer`: permanent/temporary/responsive, backdrop, close on navigate.
- Services: dialogs (`ISUIDialogService`), snackbar, toast with actions.

### 9.2 Gap list versus a typical line-of-business Blazor suite

| Feature | State | Evidence |
|---|---|---|
| Data grid — sorting | Partial | `SUITableSortLabel`, `SUIDataTable.SortKey`; consumer wires columns by hand in `HeaderContent` |
| Data grid — paging | Present | `SUIDataTable`, `SUIPagination` |
| Data grid — virtualization | Present | `SUITable.Virtualize` |
| Data grid — filtering | Absent | no filter row/menu; `SUIFilterScope` filters arbitrary content by text, unrelated to table data |
| Data grid — grouping | Absent | no match for grouping in `src/Components` |
| Data grid — column model, resize, reorder, pinning, visibility | Absent | rows are free templates; there is no column definition component, so none of these can be added without a new abstraction |
| Data grid — row selection (single/multi) | Absent | no `Selected*` parameter anywhere |
| Data grid — export | Absent | none |
| Data grid — inline edit | Absent | none |
| Tree view | Absent | no `role="tree"`; `SUIFilterTree` is a visibility filter, `SUINavGroup` is nested navigation |
| Charts | Absent | only `SUIStat.Sparkline` (inline SVG polyline) |
| Scheduler / calendar | Absent | a month grid exists only inside `SUIDateField` |
| Rich text editor | Absent | |
| Date picker | Present | `SUIDateField` |
| Date range picker | Absent | |
| Time picker | Partial | native `<input type="time">` through `SUITextField.InputType`; no dedicated control |
| Date-time picker | Partial | native `datetime-local` only |
| Stepper / wizard | Partial | `SUIProgressSteps` is an indicator with `ActiveIndex`; no step content container, validation gate or navigation buttons |
| Carousel | Absent | |
| Color picker | Absent | theme editor in the Showcase is sample code |
| Slider / range | Absent | no `type="range"` / `role="slider"` |
| Rating | Absent | |
| Switch | Present | `SUISwitch`, `SUISwitchButton` (native checkbox input; no explicit `role="switch"`) |
| Checkbox | Present | `SUICheckbox` (no indeterminate state found) |
| Radio group | Partial | `SUIChoiceCard` renders `type="radio"` cards; no plain radio, no group component with `role="radiogroup"` |
| Select (single) | Present | `SUISelect` + `SUISelectItem` |
| Multi-select / chips input | Absent | `SUISelect` has no `Multiple`; `SUIChip` is display + remove only |
| Autocomplete / combobox | Present | `SUIAutocomplete` |
| File upload | Present | `SUIFileUpload` (single/multiple, size and count limits); no drag-and-drop zone |
| Numeric input | Present | `SUINumericField` |
| Masked input | Absent | |
| Breadcrumbs | Absent | `SUIPageHeader` has an eyebrow label only (`SUIPageHeader.razor:34`) |
| Tabs | Present | `SUITabs`, `SUISlidingTabs` (query-string sync) |
| Accordion | Partial | single `SUIExpansionPanel`; no group with exclusive expansion (the nav accordion scope is internal to `SUINavGroup`) |
| Menu / context menu | Present / partial | `SUIMenu`, `SUIContextMenu`; no `SUIMenuItem` component (no `role="menuitem"` markup in the library), items are consumer markup |
| Dialog / drawer / tooltip / popover | Present | section 1; dialogs do not stack |
| Snackbar / toast / alert / banner | Present | |
| Skeleton | Present | `SUISkeletonLoader` (Card, Text, Circle, Table) |
| Avatar | Present | `SUIAvatar`; no avatar group |
| Badge | Partial | `SUIStatusBadge` is a tone pill; no counter/dot badge anchored to another element |
| Timeline | Present | `SUITimeline`, `SUITimelineItem` |
| Progress | Present | linear, circular, steps |
| Splitter | Absent | |
| Virtual list | Partial | only inside `SUITable`; no general virtual list wrapper |
| Drag and drop / sortable | Absent | no drag handlers (a `DragHandle` icon exists, nothing uses it) |
| Form generator | Absent | `SUIForm` + `SUIFormGrid` + `SUIValidatedField` are manual composition |
| Validation integration | Present | `EditContext` on 9 controls, `SUIForm.IsValid/IsTouched` |
| Localization of built-in strings | Absent as a system; partial per instance | section 10.4 |
| RTL | Partial | section 3.4 and 8.4 |
| Theming / dark mode | Present | section 2 |
| Icons | Present (small set) | 66 names + 110 constants; no icon-font or external set adapter |
| Layout primitives | Present | Stack, Grid/Item, Container, Section, Card, AppBar, Drawer, PageHeader |

Summary: the library is a solid **operational-screen kit** (forms, feedback, navigation shell, simple tables) and is thin exactly where LOB suites are heavy: a real data grid, multi-select, date range/time, tree, charts, scheduler, editor.

---

## 10. Developer ergonomics

### 10.1 Registration

`AddSufficitUI(Action<SUIThemeOptions>?)` (`src/ServiceCollectionExtensions.cs:25-38`) registers `ISUITheme` (scoped lambda returning one captured instance), `SUIAnimationPolicy` (singleton), `ISUISnackbar`, `ISUIToast`, `ISUIDialogService` (scoped). The options type has two members: `Theme` and `Animations` (`SUIThemeOptions.cs`). Not configurable: default locale/strings, default density, default sizes, toast/snackbar duration and max visible, dialog defaults, icon resolver. Registrations use `Add*`, not `TryAdd*`, so a host cannot pre-register a replacement before calling the method.

### 10.2 Required host setup (derived from the samples and `validate-package.sh`)

1. `builder.Services.AddSufficitUI()`.
2. `<link rel="stylesheet" href="_content/Sufficit.Blazor.UI/sufficit-ui.css" />`.
3. The host's own `{App}.styles.css` link (pulls the scoped bundle).
4. `<SUIThemeProvider>` around the app.
5. `<SUIDialogHost />`, `<SUISnackbarHost />`, `<SUIToastHost />` inside an interactive tree.
6. The JS initializer loads by itself with `blazor.web.js`; hosts without the static-assets manifest import `sui-style.js` by hand.

Six steps, none of which is checked at run time.

### 10.3 Failure modes when setup is missing

| Missing piece | What happens | Evidence |
|---|---|---|
| `AddSufficitUI` | `SUIThemeProvider` degrades gracefully to the default theme (`SUIThemeProvider.razor:36-40`); `SUIStat` degrades (`GetService`); `SUICopyToClipboard`, the three hosts and any consumer `@inject ISUISnackbar` fail with the framework's generic "no registered service" error that does not mention `AddSufficitUI` | `SUICopyToClipboard.razor:7`, `SUIDialogHost.razor:6` |
| `SUIDialogHost` | `ShowAsync`/`ConfirmAsync` enqueue the request and return a task that never completes; the caller hangs with no log | `SUIDialogService.cs:68-74` (queue), `:80-88` (await) |
| `SUISnackbarHost` / `SUIToastHost` | messages are dropped silently | `SUISnackbarService.cs:23`, `SUIToastService.cs:25` (`OnEnqueue?.Invoke`) |
| `sufficit-ui.css` | unstyled markup, no diagnostic | — |
| Scoped stylesheet | 32 components partially unstyled, no diagnostic | section 3.2 |
| `SUIThemeProvider` | components use the CSS `:root` defaults (works; light only) | `sui-foundations.css:189-193` comment |
| Initializer / `sui-style.js` | drawer width, form-grid template, dialog max width, popover width, nav collapse height, progress scale and skeleton size fall back to CSS defaults silently | `data-sui-style` in 8 components |
| Unknown icon name | a circle is drawn | `SUIIcon.razor:115` |

The only explicit guard exceptions in the library are argument checks (`SUIFileUpload.razor.cs:65`, `SUIDataTable.razor.cs:85`) and the dialog-options shim.

### 10.4 Built-in strings (localization)

There is no `IStringLocalizer`, no `.resx`, no central string table. Text is supplied as per-instance parameters with hard-coded defaults; the defaults are Portuguese except where noted.

Portuguese defaults (file:line):

- `SUIValidatedField.razor:25` "Preencha este campo."
- `SUIFieldParts.cs:9` "(opcional)"
- `SUIFileUpload.razor.cs:18,20,22,39,45` "Arquivo", "Escolher arquivo", "Nenhum arquivo selecionado.", "O número de arquivos excede o limite permitido.", "O arquivo excede o limite permitido."
- `SUITextField.razor.cs:136,148,152` "Limpar campo", "Mostrar valor", "Ocultar valor"
- `SUIAutocomplete.razor.cs:105,109,113,117` "Limpar seleção", "Carregando resultados…", "Nenhum resultado encontrado.", "Não foi possível carregar os resultados."
- `SUINumericField.razor:179,182` "Aumentar valor", "Diminuir valor"
- `SUIDrawer.razor.cs:59,61` "Fechar navegação", "Navegação principal"
- `SUIChip.razor:64,72` "Selecionar", "Remover"
- `SUIAudioPlayer.razor:31,37,39,41` "Áudio", "Baixar áudio", "Nenhum áudio disponível para reprodução.", "Não foi possível reproduzir o áudio. Tente baixar o arquivo."
- `SUIPagination.razor:85,87,89,91,93` "itens", "Paginação", "Página anterior", "Próxima página", "Itens por página"; `:119` range text "{a}–{b} de {n} {itens}" (overridable through `RangeFormatter`)
- `SUITable.razor.cs:50,79` "Tabela com rolagem", "Carregando registros"
- `SUIDataTable.razor.cs:66,68,70,72` "Carregando registros", "Não foi possível carregar os registros.", "A lista anterior foi mantida; consulte novamente antes de agir.", "Tentar novamente"
- `SUIRecordTable.razor:35-38` "Nome", "Descrição", "Registros", "Nenhum registro encontrado."
- `SUITableEmpty.razor:35,38` "Nenhum registro encontrado" and a two-sentence description
- `SUIMenu.razor:29` "Ações"
- `SUIDecisionDialog.razor:27,30,33` "Sim", "Não", "Cancelar"
- `SUIDialogHost.razor.cs:31` "Fechar"
- `SUIPopup.razor:24` "Detalhes"
- `SUIProgressSteps.razor:59,71,75,79` "Progresso da configuração", "concluída", "atual", "não iniciada"; `:129` "Etapa {i} de {n}" (overridable through `StepPositionLabel`)
- `SUIPendingChangesBar.razor:48,54,57,60` "Alterações pendentes", "Salvar tudo", "Cancelar alterações", "Alterações pendentes"
- `SUIToast.razor:26` "Fechar"
- `SUIDateTime.razor:13` format `"dd/MM/yyyy"` (a culture decision expressed as a literal)

English defaults in the same library:

- `SUITableSortLabel.razor:57,61,65` ", sorted ascending", ", sorted descending", ", not sorted"

Not overridable at all (literal in markup or code):

- `SUISnackbarHost.razor:14` `aria-label="Fechar"`
- `SUIAlert.razor:16` `aria-label="Fechar"`
- `SUIConfirmDialog.razor:10-11` button text "Cancelar" / "Confirmar" (and `ISUIDialogService.ConfirmAsync(title, message)` offers no way to pass labels)
- `SUICopyToClipboard.razor:94,102,105` "{Title} copiado para a área de transferência.", "falha desconhecida", "Erro ao copiar"

A third approach in one component: `SUIDateField.razor.cs:113,154-161` switches between Portuguese and English with a private `IsPortuguese` test on the culture ("Escolher data"/"Choose date", "Mês anterior"/"Previous month", "Hoje"/"Today", "Limpar"/"Clear"). Any other culture gets English, and these strings cannot be overridden.

Net effect: an English (or any non-pt-BR) application must set roughly 70 parameters across every instance, cannot fix five strings at all, and gets mixed-language screen-reader output from sort labels out of the box.

### 10.5 IntelliSense quality

- `.cs` members: documented, with unusually informative summaries (enum members name the CSS class and token they map to, `SUIEnums.cs`).
- `.razor` `@code` members: about a quarter of the public surface (≈256 members) has no summary, including the most used parameters (`SUIButton.ColorValue`, `VariantValue`, `SizeValue`, `Disabled`, `Href`, `FullWidth`; all of `SUIRecordTable`; most of `SUINavLink`).
- `[EditorRequired]` is used on `SUIRecordTable` only; `SUIChoiceCard.Value`/`Title`, `SUITabPanel` title, `SUIProgressSteps.Steps` and similar are effectively required without the attribute.
- Icon names and string-typed closed sets (`Variant="responsive"`, `MaxWidth="lg"`, `Justify`, `InputType`) give no completion.
- Naming irregularity (`ColorValue` vs `Color` vs `Tone` vs `ToneValue`) forces lookup per component.

### 10.6 Catalog discoverability

Strong: every component has an example that is compiled in CI, a generated parameter table with defaults and deprecation flags, a playground and a theme editor, published on GitHub Pages on every push to `main`. Limits: Portuguese only; one example per component; descriptions inherit the documentation gaps above (a parameter without a `<summary>` shows an empty description); no search facet by capability.

---

## 11. Weaknesses and design-level improvements (prioritised by impact)

### P1 — correctness of the delivery pipeline and consumer-facing contracts

**W1. Half of the browser suite does not gate releases and never runs on Firefox/WebKit.**
Evidence: `ShowcaseBrowserTests.cs:15-16`; `build.yml` has no `SUI_SHOWCASE_URL`; `publish.yml` gates = `build.yml` only.
Improvement: add a `showcase-tests` job to `build.yml` that publishes the Showcase, serves it, and runs `--filter FullyQualifiedName~ShowcaseBrowserTests` on the same browser matrix; let `pages.yml` reuse that job's artifact instead of duplicating the steps. Replace the silent `Assert.Ignore` with a hard failure when `CI=true` and the variable is missing, so a mis-wired pipeline cannot go green. Trade-off: about one more WASM publish per run (several minutes); mitigated by sharing the artifact with the Pages job.

**W2. Theme publication is global, duplicated four times and untyped; nested themes are impossible.**
Evidence: `SUIThemeCssWriter.cs:44` (`:root,.sui-root[data-sui-theme]`), `SUIPalette.cs` + `SUITheme.cs:19-32` + `sui-foundations.css:14-187`, 18 CSS-only tokens, string-typed records, defects in section 2.4.
Improvement, in three steps that can ship separately:
1. *Scope the provider.* Give each provider instance a generated scope attribute (`data-sui-scope="<id>"`) and emit tokens on `[data-sui-scope="<id>"]`; emit `:root` only when a new `Root` parameter (default true for the outermost provider, detected through a cascaded marker) is set. Portals already land in the top layer for popovers; for the dialog host, copy the scope attribute onto the overlay element. Lands in `SUIThemeProvider.razor` and `SUIThemeCssWriter.Write(theme, selector)`. Trade-off: body-level content outside any provider keeps defaults, which must be documented.
2. *Single token source.* Introduce `eng/tokens/*.tokens.json` in DTCG shape (`$value`, `$type`, aliases, modes `light`/`dark`), and a build step (extend `scripts/build-css.mjs` or a small Roslyn incremental generator) that emits (a) the `:root`/dark blocks of `sui-foundations.css`, (b) the default values of `SUIPalette`/`SUITypography`/`SUILayout`, (c) the 87 `Append` calls as a generated table, (d) the catalog token page. `ThemeParityTests` then becomes a generator freshness check. Trade-off: one more generated artifact and a generator to maintain; removes four hand-synchronised copies and makes the 18 CSS-only tokens themeable for free.
3. *Add a primitive tier and typed values gradually.* Keep the public records as strings for compatibility, add optional typed factories (`SUIColorValue.Hex("#…")`, `SUIDimension.Px(8)`) that validate at construction, and report rejected values through an `ILogger` warning instead of silently substituting defaults (`SUIThemeCssWriter.cs:216`).
Also fix now: `sui-artwork.css:29` (`--sui-primary`), `SUIPopup.razor.css:15` (`--sui-shadow`), popover literals; add a contract test "every `var(--sui-*)` without a fallback resolves to a defined or run-time-set token".

**W3. Built-in strings are per-instance parameters with Portuguese defaults, three English ones and five non-overridable literals.**
Evidence: section 10.4.
Improvement: introduce `ISUIStrings` (or `SUILocalization` options) registered by `AddSufficitUI`, with one property/method per built-in string and culture-keyed default sets (`pt-BR`, `en`); `SUIThemeOptions` gains `Strings`. Components resolve `ParameterValue ?? Strings.X`, so existing parameters keep working and their defaults become `null`. `SUIDateField`'s private `IsPortuguese` switch and the hard-coded `aria-label="Fechar"`/"Cancelar"/"Confirmar" move to the same table. Add an architecture test that fails on any string literal with letters inside `.razor` markup attributes or `[Parameter] string X = "…"` initialisers outside an allow-list. Trade-off: parameter defaults change from a literal to `null` (binary-compatible, visible in the API baseline and in the catalog "default" column); one more service resolution per component (use a cascading value or a static accessor captured at registration to avoid per-render lookups).

**W4. Version and compatibility signalling for consumers floating on `2.*`.**
Evidence: `csproj:21-33,62`, `CompatibilitySuppressions.xml`, `publish.yml` summary text.
Improvement: (a) have the publish job write the just-published stable version back as `PackageValidationBaselineVersion` (a bot PR, like the visual-baseline refresh), and fail the pack when the baseline is more than one stable release behind; (b) regenerate `CompatibilitySuppressions.xml` at each breaking window and fail CI if it is non-empty outside one; (c) give breaking windows a visible channel: publish them first as `-rc`, and move the major when one ships (`3.yy.MMdd.HHmm`), which still sorts above everything and lets `2.*` consumers stay safe. If the corporate scheme forbids changing the major, the minimum is a `PackageReleaseNotes` line and a build-time warning shipped in `build/Sufficit.Blazor.UI.targets` for consumers using removed members. Trade-off: (c) changes a cross-repository convention.

**W5. Silent setup failures.**
Evidence: section 10.3.
Improvement: a small internal `SUIHostRegistry` (scoped) where hosts register on first render. `SUIDialogService.ShowAsync` starts a short timer when no host is registered and, on expiry, faults the reference with `InvalidOperationException("No <SUIDialogHost /> is rendered in an interactive tree. Add it to the layout…")`; snackbar/toast log a warning once through `ILogger` when a message has no subscriber. `SUIThemeProvider` can render a dev-only (`IHostEnvironment.IsDevelopment`) probe element whose computed style proves `sufficit-ui.css` and the scoped bundle are loaded, logging a console warning otherwise (done in `sui-style.js`, which is already global). Use `TryAdd*` in `AddSufficitUI`. Trade-off: a timer per pending dialog; must not fire during the legitimate server-to-WASM gap the queue was written for (use a generous delay and only when no host has ever registered in this scope).

### P2 — structural debt that multiplies maintenance cost

**W6. Form-field shell duplicated across seven controls with diverging accessibility.**
Evidence: section 1.7.
Improvement: extract `SUIFieldShell` (internal component: label with optional marker, control slot, helper/warning/error with stable ids, `role="alert"` policy, reserved error height) and `SUIFieldBase<TValue> : SUIComponentBase` (parameters `Label`, `LabelContent`, `HelperText`, `HelperContent`, `WarningText`, `ErrorText`, `Invalid`, `Optional`, `OptionalText`, `Required`, `Disabled`, `ReadOnly`, `Id`, `Name`, `AriaDescribedBy`, `Value`/`ValueChanged`/`ValueExpression`, `EditContext` binding, `EffectiveId`, `DescribedBy` computation). Lands in `src/Components/Forms/`. Migrate one control per change, pinned by the existing `FormLayoutContractTests`/`TextFieldAccessibilityTests`, then add one theory that runs the same accessibility assertions over every `SUIFieldBase` subclass. Trade-off: moving parameters to a base class changes declaring types in `PublicApiBaseline.txt` (source-compatible for Razor consumers, a reviewed baseline diff); generic base + Razor partials needs care with `@inherits SUIFieldBase<TValue>`. Payoff: `SUISelect.razor.cs` and `SUIAutocomplete.razor.cs` drop below the 400-line rule as a side effect, and missing features (`Optional` on Select, `WarningText` everywhere, `ReadOnly`) arrive uniformly.

**W7. Eight overlay positioning implementations and three layering mechanisms.**
Evidence: section 1.7, section 4.
Improvement: add one shared module `src/wwwroot/sui-floating.js` (placement with flip/shift/size, auto-update on scroll/resize, Escape and outside-press stack, focus return) built from the pure helpers already in `SUIPopover.razor.js`, imported by the component modules with a relative `import`. On the C# side add `SUIFloatingInterop` (one place for the module URL, cache key, disposal and the repeated `catch` filter). Move `SUIDialogHost` to native `<dialog>.showModal()` so dialogs, popovers and tooltips share the top layer and the browser's focus trap/inert; keep a stack in the host so dialogs can nest. Where supported, prefer CSS anchor positioning (already used for the rail flyout) and keep JS as the fallback. Trade-off: one extra module request (cached, small); `showModal` changes backdrop markup and needs the visual baselines refreshed; the `EveryJsModule_FitsTheParseBudget` test needs the shared module counted once.

**W8. Parameter naming and typing inconsistencies frozen by a test.**
Evidence: section 1.3; `PublicApiCompatibilityTests.cs:11-52`.
Improvement: decide the canonical names once — `Color`, `Variant`, `Size`, `Tone` typed as the enums — and schedule them for the next breaking window: add the canonical parameters now as the real ones, keep `*Value` as `[Obsolete]` forwarding aliases through the existing `OnParametersSet` bridge pattern, invert the assertion in the compatibility test, and remove the aliases together with the 23 existing bridges. Replace string-typed closed sets with enums (`SUIDrawerVariant`, `SUIContainerWidth`, `SUIJustify`, `SUITimelinePosition`, `SUIAppBarColor` → `SUIColor`), keeping string overloads obsolete for one window; type `SUITableSortLabel.InitialDirection`. Add a naming test: "a parameter whose type is `SUIColor`/`SUISize`/`SUIVariant`/`SUITone` is named exactly `Color`/`Size`/`Variant`/`Tone` or ends with it". Trade-off: one more round of consumer churn; best batched with W6 so consumers migrate once.

**W9. XML documentation gate does not cover Razor `@code`; file rules are looser than the workspace policy.**
Evidence: section 5.
Improvement: move every `[Parameter]` and public member out of `@code` into `*.razor.cs` partials (the repository already does this for the larger components), where CS1591 applies; add an architecture test "no `[Parameter]` attribute inside a `.razor` file" plus a reflection test that every exported member has an entry in the generated XML file. Lower `CSharpBudget` to 400 and add a one-type-per-file test (split `SUIEnums.cs`, `ISuiDialogService.cs`, `ISuiToast.cs`, `ISuiSnackbar.cs`, `SUITableQuery.cs`, `SUIArtworkEnums.cs`, `SUINavGroup.razor.cs`; rename the `ISui*`/`DefaultSui*` files). The catalog generator then also sees every parameter in a regular shape. Trade-off: about 80 new small files; no behavior change.

**W10. No trimming/AOT contract.**
Evidence: section 6.1.
Improvement: set `<IsTrimmable>true</IsTrimmable>` and `<EnableTrimAnalyzer>true</EnableTrimAnalyzer>` (and `IsAotCompatible` once clean), annotate `ISUIDialogService.ShowAsync<[DynamicallyAccessedMembers(All)] T>`, replace `Convert.ChangeType` in `SUISelect.razor.cs:406` with a typed converter path. Add a typed dialog API beside the dictionary one: `ShowAsync<TDialog>(Action<SUIDialogParameters<TDialog>> configure)` using expressions or `nameof`, and `Task<SUIDialogResult<TResult>>`. Trade-off: analyzer warnings become errors under `TreatWarningsAsErrors`, so this is a focused change, not a flag flip.

### P3 — CSS/JS delivery, tests, ergonomics

**W11. No cascade layers; all-or-nothing CSS; sources shipped twice; budgets only ratchet up.**
Evidence: section 3.
Improvement: wrap the bundle in `@layer sui.tokens, sui.base, sui.components, sui.utilities;` (lightningcss handles `@import … layer(...)`), and move the document-level rules (`:root { overflow-wrap }`, reduced motion) into `sui.base` so hosts can override without specificity fights. Run the scoped CSS through the same minifier, or better, pick one scoping strategy: since every class is already `sui-` prefixed, fold the 32 isolated files into the layered bundle (removes 64 `::deep`, the dependency on the host's `{App}.styles.css`, and one silent failure mode). Offer per-family entry files (`sufficit-ui.forms.css`, …) generated from the same sources for hosts that want less. Drop `wwwroot/styles/` at the next breaking window. Keep budget numbers in one JSON file read by the script and both tests; add a per-change growth limit (for example fail when a PR adds more than N bytes without a matching removal) so the budget constrains instead of recording. Trade-off: `@layer` changes precedence against unlayered host CSS (unlayered wins), which is the intended direction but can surprise hosts that relied on losing to SUI; ship behind a second entry file first.

**W12. Test strategy gaps.**
Evidence: section 8.
Improvements:
- Add a `RenderSmokeTests` theory generated from `DemoCatalog.ExampleType` that renders every example in bUnit and asserts no exception and a non-empty root; closes the five untested components and gives every new component a test on day one.
- Add render-mode fixtures to the Catalog (`/ssr/*` static pages, an `InteractiveAuto` page, a WebAssembly page) and run a small matrix of the interaction tests against each.
- Add an RTL fixture page (`dir="rtl"`, `ar` culture) with axe plus geometry assertions for drawer, tabs, progress, date field, autocomplete adornments; replace the 19 physical-property leftovers.
- Move visual regression to per-example screenshots (`[data-example="SUIButton"]` locator screenshots, light/dark), keep the four full-page images as a layout smoke test, tighten tolerance per element.
- Collect coverage (`--collect:"XPlat Code Coverage"`) and publish it; set a floor after measuring.
- Run `node --test scripts/tests` in the CSS job, or delete the orphan file.
- Add `dotnet format --verify-no-changes`, stylelint and ESLint to the `css` job.
Trade-off: more CI minutes; per-example screenshots multiply baseline files (about 170 small PNGs) but make diffs reviewable.

**W13. JS module addressing and caching.**
Evidence: section 4.2.
Improvement: centralise module URLs in one internal `SUIJsModules` class that appends `?v=<assembly informational version>` to every import; remove the three hand-written `?v=N`. Add JSDoc types and `// @ts-check` with `tsc --noEmit` in CI. Trade-off: none significant.

**W14. Icon model.**
Evidence: section 1.7.
Improvement: introduce `SUIIconSource` (readonly struct with implicit conversion from `string` for compatibility) and a generated `SUIIconName` static class of constants for the 66 names, so names complete in IntelliSense; make an unknown name log a development warning; allow an `ISUIIconResolver` in options for external sets. Trade-off: one more public type; keeps all existing call sites compiling.

**W15. Minor items.**
- `SUIThemeProvider` cascades `ISUITheme` non-fixed to no consumer (`SUIThemeProvider.razor:5`): either mark it `IsFixed` when the theme parameter is static or document it as a consumer-facing cascade.
- Nine components accept and drop `AdditionalAttributes` (section 1.2): add a reflection + bUnit theory "every `SUIComponentBase` descendant renders an arbitrary `data-probe` attribute somewhere", with an explicit exemption list.
- `SUIClassBuilder.Slug` doc comment is stale (`SUIClassBuilder.cs:53-58`); cache enum slugs in a static dictionary.
- `SUISnackbarService`/`SUIToastService` use `DateTime.UtcNow` directly while other code injects `TimeProvider`.
- Dependency floor `10.0.14`: lower to the minimum supported patch and let Dependabot raise only the test/sample projects.
- `gates` job permissions in `publish.yml` are broader than a tag build needs; split the baseline-refresh job into its own workflow.
- Add `global.json` with `rollForward: latestFeature`.

---

## 12. Strengths (with evidence)

1. **Zero third-party runtime dependencies, enforced.** Only `Microsoft.AspNetCore.Components(.Web)` (`csproj:87-88`); four tests keep it that way (`NoThirdPartyUiFrameworkTests.cs:31-80`).
2. **Uniform base surface.** 84 of 86 components share `Class`/`Style`/`AdditionalAttributes` through `SUIComponentBase`; the two outliers are identifiable and small.
3. **Reviewed public API baseline in both directions** (`PublicApiCompatibilityTests.cs:73-125`) plus SDK package validation — stronger than most in-house libraries, even with the stale baseline.
4. **Local build equals CI build.** `TreatWarningsAsErrors` in `Directory.Build.props:19` with a reasoned comment on analyzer level.
5. **Security-minded theming.** Structural validation of every token written into the inline style (`SUIThemeCssWriter.cs:70-92`), CSP nonce support (`SUIThemeProvider.razor:30`), and a complete strict-CSP path: no computed inline styles (`DesignTokenContractTests.cs:156`), CSSOM application restricted to `--sui-*` names with an unsafe-value filter (`sui-style.js:24-41`), verified in a real browser under `style-src-attr 'none'` (`StrictCspBrowserTests.cs`, `Catalog/Program.cs:29-35`).
6. **Lazy, colocated JS.** No global script; a component that needs no interop loads none (`StandardsDefaultsTests.cs:64`, `NamingConventionTests.cs:245`); per-module and total budgets (`AssetBudgetTests.cs`).
7. **Asset budgets at three levels**: build script, unit tests, Lighthouse/transfer budgets in the browser (`build-css.mjs:97-101`, `AssetBudgetTests.cs`, `eng/lighthouse-budget.json`, `PerformanceBudgetBrowserTests.cs`).
8. **Design-token discipline in CSS**: one state-tint scale (`sui-foundations.css:39-42`), shared focus-ring tokens, a single density scalar driving all control sizes (`:146-152`), centralised reduced motion (`:354-366`), `forced-colors` support, mostly logical properties, all pinned by contract tests.
9. **Modern platform use where it pays**: Popover API for seven overlays, anchor positioning for the rail flyout behind `@supports`, `color-mix`, `:has`, dynamic viewport units, safe-area insets.
10. **Release engineering**: SHA-pinned actions, least-privilege permissions, NuGet Trusted Publishing through OIDC, protected environment, pre-release channel with explicit messaging, tag validation with unit-tested script, package content and generated-consumer smoke test under root and sub-path (`scripts/validate-package.sh`).
11. **Catalog integrity**: every component must have an example (`generate-catalog.py`, hard failure), the copyable snippet is compiled in CI (`check-catalog-examples.py`), generated files are freshness-checked, and the Showcase is published automatically.
12. **Accessibility is tested, not asserted**: axe across viewports/themes/reduced motion, focus visibility, tab order, text-spacing, landmarks, live regions (`AccessibilityBrowserTests.cs`), plus bUnit accessibility contracts (`AccessibilityContractTests.cs`, 18 tests) and Lighthouse accessibility = 1.0 as a gate.
13. **Cross-browser matrix** (Chromium, Firefox, WebKit) with web-first assertions (303 `Expect`) and almost no fixed waits (13).
14. **File-size budgets with a frozen debt list** (`FileSizeBudgetTests.cs`) and a self-checking rule that stale debt entries fail.
15. **Governed deprecation**: the bridge set is inventoried and frozen by tests (`NamingConventionTests.cs:89`, `BreakingWindowContractTests.cs`), so debt cannot grow unnoticed.
16. **Robustness details in services**: dialog requests queued across the server-to-WASM handoff (`SUIDialogService.cs:25-45`), notification hosts with pause/resume and cancellation (`SUINotificationHostBase.cs`), click re-entry protection and delayed spinner (`SUIButton.razor:128-147`, `SUIClickLoading.cs`).
17. **Consumer tooling**: XML docs for the `.cs` surface with class/token mapping in enum docs, SourceLink, `.snupkg`, deterministic CI builds.

---

## 13. Limits of this review

- Nothing was built or executed; pass/fail status of any gate is unknown to this review.
- The real `.nupkg` was not opened; packaging statements come from the csproj and `validate-package.sh`.
- Test-per-component counts are name matches in test sources; a component rendered only inside another component's test is counted for the outer one.
- The undocumented-member figure (≈256 in `.razor`) is a regex estimate.
- `--sui-primary` in `sui-artwork.css:29` is a probable defect by static analysis; it was not confirmed visually.
- The suspicion that the catalog's regex misses one-line parameter declarations (section 7) was not checked against `catalog.json`.

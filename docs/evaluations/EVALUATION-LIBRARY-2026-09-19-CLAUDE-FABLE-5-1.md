# Independent assessment: Sufficit.Blazor.UI (SUI)

| Campo | Valor |
|---|---|
| Data | 2026-09-19 |
| Modelo | Claude Fable 5.1 (`claude-fable-5-1`) |
| Review assessed | `91f016e` (branch `main`, árvore limpa) |
| Método | Full source reading (`src/`, `samples/`, `tests/`, `scripts/`, `eng/`, `.github/`), built Release with `-warnaserror`, execution of unit and browser tests, inspection of package published on NuGet.org, query the GitHub API for the repository's protection status, web search on competitors. Four reading agents per area and one market research agent, with each finding of high severity or critical review manually in the code. |
| Hard rule | No document of the project itself was read (README, CHANGELOG, DESIGN.md, PRODUCT.md, `docs/`, `skills/`, `.impeccable/`). Comments and XML docs were treated as statements to verify, not as facts. Where the comment and code differ, the code has won and the divergence appears as a finding (section 1.13). |

Reference Convention: `arquivo:linha` for the root of the repository. Severities: **Critical**(direct exploitation or loss of data without unlikely pre-condition),**Alto**(exploitation or serious failure under realistic scenario),**Medium**(defect visible to user or normative breach),**Baixo** (noise, debt, inconsistency).

---

## 1. Recognition: what the library really is

### 1.1 Repository Shape

- `Sufficit.Blazor.UI.slnx` solution with 1 library (`src/`), 3 samples (`samples/`) and 2 test projects (`tests/`).
- Library: Razor Class Library `net10.0`, `Microsoft.NET.Sdk.Razor`, unique dependencies `Microsoft.AspNetCore.Components` and `.Web` 10.0.12 fixed (`src/Sufficit.Blazor.UI.csproj:75-76`). No third party UI framework. `Directory.Build.props` and `Directory.Packages.props` exist only to isolate the tree from a brother worktree (Identity).
- Size: 69 `.razor` components in 7 folders (Actions 5, DataDisplay 15, Feedback 13, Forms 16, Layout 15, Navigation 15, Overlays 5) plus `SUIThemeProvider`; 642 declarations `[Parameter]`; 12 modules JS placed; 37 source CSS files; 13.707 `src/` lines (excluding output generated), 7.259 test lines, 2.814 sample lines.
- History: 260 commits between 2026-08-09 and 2026-09-19 (six weeks), 230 from a single author, 15 from GitHub Actions bot, 9 from Dependabot. 27 versions published on NuGet.org in the same period.
- Real consumers in `/mnt/sufficit`: 20 projects in 13 repositories (identity, ai-genius, blazor, fleet, checkout, background, network-control, services-run, telephony-panel, cloud-mobile). Ten of them use `2.*` floating range, two fix `2.26.911.2323`, three via `Directory.Packages.props` with `2.*`.

### 1.2 Taxonomy and composition of components

**There is no base class.** Each component derives directly from `ComponentBase` (the only explicit `partial class` is `SUINavGroup`, `src/Components/Navigation/SUINavGroup.razor.cs:17`). Measured consequence:

| Cross-sectional concern | How it's done today | How many copies |
|---|---|---|
| Consumer CSS class | `Class` (66 components), `CssClass` (`SUIIcon`), none (`SUISelect`, `SUIDateField`, `SUIAutocomplete`, `SUIDrawer`, `SUINavGroup`, `SUIDialogHost`...) | 3 conventions |
| Unmapped attributes | `UserAttributes` (Forms, Actions, Tooltip, NavLink), `AdditionalAttributes` (Feedback, DataDisplay, Tabs, Drawer), `Attributes` (Card*, also NavLink), `IReadOnlyDictionary` only in `SUIFormGrid` | 3 names, 2 types |
| `@attributes` splat position | last (wins `class`, `id`, `role`, `aria-*`, `type`, `on*`) mostly; first (loss `class`/`style` of consumer) in `SUITooltip`, `SUINavGroup`, `SUINavLink`, `SUIFormGrid` | 2 opposite semantics |
| Effective field id | `Id.Trim()`, `Id` cru, `Id ?? _id`, `IsNullOrWhiteSpace` | 4 variantes (`SUISelect.razor.cs:97`, `SUITextField.razor:157`, `SUISwitch.razor:50`, `SUICheckbox.razor:102`) |
| `aria-describedby` composto | private function per component | 6 cópias |
| Import of JS module + discard | `OnAfterRenderAsync` + `DisposeAsync` com `catch (JSDisconnectedException)` | 12 copies, 3 of them with different `_disposed` gate |
| UI strings | literal pt-BR ("Limpar seleção", "Fechar", "Sim", "Não", "Cancelar", "Nenhum registro") | scattered in 14 files without location service |

Real composition: `RenderFragment` for content (ChildContent, `ItemTemplate<T>`, `RowTemplate<T>`, card header slots), generics where there is value (`SUISelect<T>`, `SUIAutocomplete<T>`, `SUITextField<T>`, `SUINumericField<T>`, `SUIChoiceCard<TValue>`, `SUITable<T>`, `SUITableSortLabel<T>`), cascading values for parent-child registration (`SUISelect` shells itself as `ISUISelectRegistry`, `SUITabs`/`SUISlidingTabs` idem, `SUIFilterTree`, `SUINavGroup` with two values named `SufficitRailMode`/`SufficitRailFlyoutMode` and a `SUINavigationContext`), and an `DynamicComponent` in the dialog host. Shared enumerations in `src/Components/SUIEnums.cs` (`SUIColor`, `SUIVariant`, `SUISize`, `SUITone`, `SUIEdge`, `SUIButtonType`), but several parameters continue `string` where it would fit enum (`SUIDrawer.Variant`, `SUIContainer.MaxWidth`, `SUIAppBar.Color`, `SUIStack.AlignItems/Justify`, `SUITimeline.TimelinePosition`, `SUINavLink.ActiveClass`).

### 1.3 Form Layer

- Standard bidirectional `Value`/`ValueChanged`/`ValueExpression` connection; the component never muta `Value` (except: `SUISwitchButton` muta `Checked`, `src/Components/Forms/SUISwitchButton.razor:39`).
- Integration with `EditContext` via `[CascadingParameter] EditContext? FormContext` and the internal utility `SUIFieldBinding<T>` (`src/Utilities/SUIFieldBinding.cs`), which ressigns in `Configure`, maintains an `ValidationMessageStore` itself and exposes `Error` (parse error or first validation message). It does `FieldIdentifier.Create` all over `OnParametersSet` (`:20`).
- Ids generated with `Guid.NewGuid():N` and `-label/-helper/-error/-menu/-listbox/-calendar/-status/-option-{i}` derivatives.
- `SUISelect<T>`: `<button role="combobox">` + listbox `popover="manual"` trigger with `showPopover()` and fixed positioning with JS inversion; `SUISelectItem` does not render anything, only registers. Comparison of value by `Equals(object, object)` between `SUISelectItem.Value : object?` and `T` (`SUISelect.razor.cs:126`).
- `SUIAutocomplete<T>`: input + listbox; re-exports Select (`SUIAutocomplete.razor.js:1`) module to share `activeMenu`; debounce by `Task.Delay` with `CancellationToken`.
- `SUIDateField`: own calendar grid (`SUIDateField.Calendar.cs`), `DotNetObjectReference` for `CloseFromJs`, ISO hidden input with `name` (`SUIDateField.razor:36-39`). `Today` comes from `DateTime.Today` server (`SUIDateField.razor.cs:112`).
- `SUINumericField<T>`: `type="number"`, mouse/setas/spinner wheel configured via JS each render.
- Static SSR reality: `SUICheckbox`, `SUIChoiceCard` and `SUIDateField` emit `name`; `SUITextField`, `SUINumericField`, `SUISwitch` not; `SUISelect` and `SUIAutocomplete` do not render native control any. No component derives `name` from `ValueExpression` as `InputBase<T>` from the framework. The library contains no reference to `RendererInfo`, `AssignedRenderMode`, `SupplyParameterFromForm`, `FormName` or `data-permanent`.

### 1.4 Overlays and Services

- `AddSufficitUI` (`src/ServiceCollectionExtensions.cs:24-37`) records **Scoped**: the unique instance of `ISUITheme` (captured in configuration), `ISUISnackbar → SUISnackbarService`, `ISUIDialogService → SUIDialogService`.
- Dialogs: `ShowAsync<T>` creates `SUIDialogRequest` (type, title, parameters, `SUIDialogReference` with `TaskCompletionSource<object?>`), event with replay queue until host sign (`SUIDialogService.cs:23-50`). `SUIDialogHost` renders a single `DynamicComponent`; open a second dialog closes the first with `null` (`SUIDialogHost.razor.cs:68-72`). Untyped result. JS: Initial focus on the first focus (the X button), Tab trap and Escape in `document` capture phase, focus restoration with three attempts.
- Snackbar: event without queue and without lock (`SUISnackbarService.cs:14-25`); Messages before the host sign are lost. Host with `aria-live="polite" aria-atomic="true"`, 5 input limit, expiration by `Task.Delay`.
- `SUIToast` is an isolated visual component, not connected to the service.
- `SUITooltip`: `#sui-tooltip-portal` singleton portal on `body`, `textContent` text, `getBoundingClientRect` positioning with inversion candidates. No CSS anchor positioning.

### 1.5 Navigation and layout

- `SUILayout`, `SUIAppBar`, `SUIDrawer` do not exchange context; the consumer connects `@bind-Open`. The drawer uses `matchMedia` in JS with parameterized breakpoint (900) while the CSS of the shell app uses fixed `900px` (`sui-shared-app-shell-…css:112`).
- `SUINavGroup` has "rail" mode with flyouts; coordination between groups by **static process event** `private static event Action<SUINavGroup>? RailFlyoutOpened` (`SUINavGroup.Rail.cs:42`).
- `SUINavLink` has four render branches (`<button>`, `<a>` with `NavigateTo(forceLoad:true)`, `<span>` disabled, `NavLink` from the framework) and two attribute dictionaries (`Attributes` and `UserAttributes`).
- Tabs: roving tabindex and arrows on .NET; only the active panel is rendered (form state is lost when changing tab).

### 1.6 Theme, order in order

`ISUITheme` = `SUIPalette` + `SUITypography` + `SUILayout` (records of **strings cruas**) + `IsDark` (`src/Themes/ISUITheme.cs`). `SUIThemeProvider.razor` solves `Theme` (parameter) ?? DI? `DefaultSUITheme.Instance`, involves content in `<div class="sui-root" data-sui-theme="dark|light">` and emits `<style nonce="…">` with ~80 properties `--sui-*` concatenated by `StringBuilder` and injected via `(MarkupString)` (`SUIThemeProvider.razor:9,52-144`), under the `:root,.sui-root[data-sui-theme]` selector. Claro/escuro is decided by the theme `IsDark`; there is no `prefers-color-scheme` anywhere in the library (the system preference is in charge of the host, as `samples/…/Showcase/wwwroot/theme.js` does). `sui-foundations.css:15-121` brings light fallback in `:root` and `:123-147` dark in `[data-sui-theme="dark"], :root.theme-dark, .theme-dark`. Portals attached to `body` read the `:root` copy.

### 1.7 CSS: author, build, delivery, scope

- Source: `src/styles/sui-entry.css` imports foundations, portals, 7 component sheets and `sui-components.css`, which imports 26 `sui-shared-*` sheets. `scripts/build-css.mjs` wheel `lightningcss` (1.33.0, fixed, lockfile present, `npm audit` clean) with `bundle({minify:true})` for `src/wwwroot/sufficit-ui.css` and, in addition, **copies the 37 sources without minifying** for `src/wwwroot/styles/` (`build-css.mjs:60-72`). `--check` compares bytes with commit. Verified: `node scripts/build-css.mjs --check` passes; bundle = 55.437 bytes raw, 10.212 gzip, 8.937 brotli.
- Scope: two strategies coexist. Global classes prefixed `.sui-*` (most) and isolation CSS `.razor.css` (17 files: `SUITable`, `SUITimeline`, `SUIEmptyState`, `SUIPendingChangesBar`, `SUIStatusBadge`, `SUIAutocomplete`, `SUIDateField`, `SUIChoiceCard`, `SUIFormGrid`, `SUINumericField`, `SUISwitch`, `SUICardHeader`, `SUIPageHeader`, `SUITabs`, `SUISlidingTabs`, `SUICopyToClipboard`, `SUIDecisionDialog`). Within `SUITable` the basic rules are embossed with `::deep` and the mobile presentation and sorting button are global.
- Delivery: The package published (2.26.918.1935, 260,9 KB) embarks **three forms** of the same CSS: `sufficit-ui.css` (55 KB), `styles/*.css` (37 files, ~90 KB, without any referencer in `src/` or `samples/`) and `Sufficit.Blazor.UI.<hash>.bundle.scp.css` (37 KB). Consumers link `_content/Sufficit.Blazor.UI/sufficit-ui.css` and the `{App}.styles.css` of the app itself (which imports the bundle covered). The name `sufficit-ui.css` is not fingerprinted; the samples use `@Assets[]` only for their CSS.

### 1.8 Interop JS

Uniform and correct pattern in shape: Each component imports the module placed in `OnAfterRenderAsync` via `JS.InvokeAsync<IJSObjectReference>("import", "./_content/Sufficit.Blazor.UI/…")`, guard `_module`, discards in `DisposeAsync` by swallowing `JSDisconnectedException`. Three components create `DotNetObjectReference` (DateField, Drawer, DialogHost); four `[JSInvokable]` methods. Verified by grep: no global `window.*`, no `innerHTML`/`insertAdjacentHTML`/`eval`. JS status in `WeakMap` module. Manual Cache-busting `?v=2`/`?v=1` only in Tabs, SlidingTabs and Select. `SUILoadingButton.razor.js` records a permanent `click` listener in `document` capture.

### 1.9 Public API and Guards

- `eng/PublicApiBaseline.txt`: 1.578 lines generated by the reflection test itself (`tests/…/PublicApiCompatibilityTests.cs:77-142`), regenerated with `SUI_UPDATE_PUBLIC_API=1`. The comparison is `baseline − atual`: **detects removals, never additions**. ~25 % of lines are inherited interfaces (`IComponent`, `IHandleEvent`, `IHandleAfterRender`) and `ComponentBase`, noise that is not library API.
- `EnablePackageValidation=true` without `PackageValidationBaselineVersion` (`csproj:50`): with a single TFM, effectively validates nothing against the previous version.
- **None** `TreatWarningsAsErrors`, `AnalysisLevel`, `AnalysisMode`, `EnforceCodeStyleInBuild` or `.editorconfig` in the repository. `-warnaserror` exists only on the IC command lines. Local build accepts CS1591 and zero notices. Confirmed: `dotnet build -c Release --no-incremental -warnaserror` passes with 0 warnings.
- XUnit contract tests reading repository: name convention, line budget per file, CSS byte budget gzip/brotli, absence of third party framework, README↔catalogue sync, `catalog.json`↔parameters sync.

### 1.10 Versioning, packaging and publication

- Version: `VersionSuffix` is used as an entire version. Out of Debug and without suffix coming from CI: `2.$(UtcNow:yy.MMdd.HHmm)`; Debug: `2.99.0.0`. `AssemblyVersion = Version` (change every release). NuGet normalizes zeros on the left (`2.26.0918.1935` turns `2.26.918.1935`); Git tags mix the two formats (`v2.26.912.1208` and `v2.26.0918.1935`).
- CI (`.github/workflows/build.yml`): jobs css, build, pack, component-tests, browser-tests (chromium/firefox/webkit matrix against Catalog in `/` and `/app`), lighthouse; `publish` only in `refs/tags/v*`, after `pack` + `validate-package.sh`, with **Trusted Publishing OIDC** (`NuGet/login@v1`). Actions by third parties fixed by SHA. No `pull_request_target`. No `${{ github.event.* }}` reaches `run:`. `scripts/release_version.py` validates the tag (strict regex with calendar) and rejects any suffix: **there is no pre-release** channel.
- `validate-package.sh` verifies version format, 11 mandatory inputs (6 only of 12 `.razor.js`), absence of `lib/net9.0`, presence of the cloudy bundle, and makes a real smoke test: creates a RCL consumer and a Blazor Server app from the local feed, ups the app in `/` and `/app`, curls HTML, the global CSS, two JS modules and verifies that the `.styles.css` of the host imports the bundle SUI. Version of ASP.NET Core hardcoded `10.0.12` (`:77`).
- Real protection status (GitHub IP in 2026-09-19): `production` environment with `protection_rules: []`, `can_admins_bypass: true`; `main` without mandatory revision, `enforce_admins: false`; zero rulesets; no tag protection. `maintenance.yml` (which would list the legacy versions with a long-life `NUGET_API_KEY`) **never rotated**; 27 versions, including 1.27.0, 1.28.0, 2.0.0, 2.1.1 and 2.2.1, remain listed.
- Consequences for floating tracks: `2.*` solves for the largest date (runs, but gets **toda** tag at the moment it is published without pre-release stage); `1.*` solves for `1.28.0` forever (published in 2026-08-17 above any `1.26.x` calendar); the `Packing` configuration declared in csproj is not used anywhere; `CatalogBuildInfo.IsDevelopment` test prefix `0.0.0` while the real sentinel is `2.99.0.0`.

### 1.11 Amostras

- **Catalog**: Blazor Web App with global `InteractiveServer` and prerender (`samples/…/Catalog/Components/App.razor:19,23`); fixture pages for browser tests; supports `PathBase`. Reference library by project.
- **Showcase**: WebAssemblly standalone published in GitHub Pages by `pages.yml` + `scripts/prepare-pages.py`; theme editor in browser; Classic `theme.js` with `localStorage`.
- **Demos**: RCL with a `Examples/<Componente>Example.razor` per component (70 = 70), `DemoBase.cs` with shared status. `scripts/generate-catalog.py` extracts `[Parameter]` + `<summary>` per regex and generates `catalog.json` (177 KB, built-in feature) and `DemoCatalog.Generated.cs`; `check-catalog-examples.py` compiles each extracted example. These two checks run **só on `pages.yml`**, which does not fire on tags.
- Exercised render modes: InteractiveServer and WebAssembly. **No** exercised: InteractiveAuto, static SSR without interactivity, streaming, WebView/MAUI (although `sufficit-ai-genius` consumes the library in Blazor Hybrid).
- No secrets, telemetry, analytics or external endpoints on the samples.

### 1.12 Tests

| Layer | Ferramenta | Volume | Local result | No CI |
|---|---|---|---|---|
| Unitary + surrender | xUnit 2.9.3 + bUnit 2.9.0 (`JSRuntimeMode.Loose`) | 698 | 698 approved, 0,7 | sim |
| Repository contract | xUnit reading files | included above | | sim |
| Navigator + axe | NUnit 4.3.2 + Playwright 1.62 + Deque.AxeCore | 110 casos | 57 approved, 52 jumped (Showcase Pages only), **1 failure**: `expected 1440x5380, actual 1440x5398` visual baseline | matrix 3 browsers |
| Visual | 4 full-page PNGs, pixel diff in canvas, 0,5 tolerance % | 1 | fault out of exact runner | chromium; refresh committed directly to `main` by bot (5 times in 10 days) |
| Performance | `performance` API + Lighthouse 12 (`npx --yes lighthouse@12`, not fixed) with budget `eng/lighthouse-budget.json` (perf ≥ 0,95; a11y/BP/SEO = 1,0) | 5 + 1 | | sim |
| Scripts Python | unittest | 12 | | sim |

Code coverage is not collected (coverlet referenced, never invoked). Browser tests scan the initial status of the catalog; none opens dialogue, drawer, flyout or tooltip, so the axe never listens to overlays.

### 1.13 Divergencies comment ↔ code (found by you)

| Onde | comentário/doc says | The code does |
|---|---|---|
| `src/Sufficit.Blazor.UI.csproj:51-53` | "with warnings as errors, CS1591 keeps it that way" | Nothing in the csproj; only in the IC |
| `src/Components/DataDisplay/SUIIcon.razor:115-116` | "only library-defined, trusted markup belongs here" | any string initiated by `<` is rendered raw |
| `src/Components/Layout/SUIDrawer.razor.cs:9-12` | focus trap | selector omits `input/select/textarea` (`SUIDrawer.razor.js:16`) |
| `src/Components/Forms/SUISelect.razor.cs:10` | accepts `Guid` per parse | display compares `Equals(object,T)` and never home |
| `src/Components/DataDisplay/SUITableSortLabel.razor:4-7` | `aria-sort` is consumer responsibility | `SUITh` has no parameter for this |
| `src/Components/Feedback/SUIAlert.razor:40-41` | Implicit icon by tone | never rendered |
| `tests/…/RenderContractLayoutTests.cs:8-9` | primitive layout does not capture attributes | `SUISection`, `SUIPageHeader`, `SUICard*` capturam |
| `tests/…/CatalogBrowserTests.cs:407` | "End only moves the caret" | The test presses ArrowDown; the code capture End |
| `samples/…/CatalogBuildInfo.cs:12` e `scripts/test_release_version.py:15` | sentinela `0.0.0` | csproj uses `2.99.0.0` |
| `src/Components/Navigation/SUISlidingTabPanel.razor:16-17` | trusted icon | mesmo sink de `SUIIcon` |

---

## 2. Vulnerability and defects

Each item brings concrete scenario and project level remediation. Items marked **[op]** are purely operational.

### 2.1 Injection surfaces

| # | Sev | Finding | Scenario | Remediation |
|---|---|---|---|---|
| I1 | **Critic** | Theme values enter `<style>` without validation or encoding: `SUIThemeProvider.razor:143-144` concatena and `:9` injects via `MarkupString`. `SUIColorContrast.IsHexColor` exists and is never used by `src/`. | Tenant brand colors coming from the bank (Showcase already reads Success/Error input, `ShowcaseTheme.cs:32-33`). `Primary = "#fff}</style><script>…"` runs in prerender/SSR; `<img onerror>` performs in interactive render; Pure CSS (`url()` exfiltration, `@import`, restill `.sui-*` for spoofing) always works. | Introduce `SUIThemeCssWriter` (single and testable mapping) that only accepts `CssColor`, `CssLength`, `CssFontStack`, `CssShadow`, `CssTiming` types with strict grammar and fallback for default failure; `SUIPalette` becomes typed, failing construction. Escape explicit hatch `CssValue.Unsafe(string)`. Trade-off: Breaks consumers who pass `oklch()`/`light-dark()` until grammar covers them. |
| I2 | **High** | Icons are strings that can be markup: `SUIIcon.razor:14,128`, `SUIButton.razor:146,153`, `SUIIconButton.razor:128`, `SUILoadingButton.razor:54,59,125-126` (interpolation within `<svg>`), `SUINavLink.razor:188`, `SUINavGroup.razor:86,124`, `SUITableEmpty.razor:5`, `SUIEmptyState.razor:8` (neither Czech `<`), `SUIProgressCircular.razor:19`, and by referral `SUITextField.AdornmentIcon`, `SUIAutocomplete.AdornmentIcon`, `SUIChip.Icon`, `SUIAlert.Icon`, `SUIStatusBadge.Icon`, `SUIStat.Icon`, `SUICardHeader.Icon`, `SUISlidingTabPanel.Icon`. | Menu, tabs or categories mounted from editable table with `icon` column → XSS stored via `<svg onload>`, `<foreignObject>`, `<image onerror>`. | Sealed type `SUIIconRef` (`readonly record struct`) built only by `Named("trash")` or `Path(d, stroke…)` with parsed path data; `SUIIcons` constants saw `SUIIconRef`; `SUIIcon` renders `<path d=@d>` by `AddAttribute` (coded), never `MarkupString`. Keep `[Obsolete] SUIIconRef.Markup(string)` for a release behind a sanitizer with allowlist (`path|circle|rect|g|line|polyline|polygon`, sem `on*`/`href`). Teste: string com `<script` vira texto. |
| I3 | **High** | Splat `@attributes` finally wins the component contract: `SUITextField.razor:26,44`, `SUINumericField.razor:27`, `SUISelect.razor:33` (`role`, `aria-expanded`, `id`), `SUIDateField.razor:29`, `SUIToast.razor:4`, `SUIDrawer.razor:23`, `SUITabs.razor:6`, `SUISlidingTabs.razor:11`, `SUIProgressSteps.razor:4`, `SUICard*.razor:3`, `SUIPageHeader.razor:3`, `SUISection.razor:3`, all Actions. Consumer Splat First Discards `class`/`style` at `SUITooltip.razor:8-10`, `SUINavGroup.razor:57-60`, `SUINavLink.razor:5-7`. | `class="mt-2"` removes `sui-field__input` (styleless control); `id="x"` breaks `<label for>` and the `aria-describedby` chain; an `onclick` attribute coming from data turns handler inline (XSS/CSP). `<SUIDrawer role="navigation">` deletes dialog semantics. | Unique `SUIAttributes.Merge` policy in the base class (4 section): split first everywhere, `class`/`style` concatenated, `id` honored as `EffectiveId`, `aria-describedby` attached, `type`/`role`/`href`/`on*` refusal. a single name `AdditionalAttributes`; `Attributes` and `UserAttributes` marked `[Obsolete]`. |
| I4 | Medium | `Href` not validated in `SUINavLink.razor:150,171,218` (`NavigateTo(Href, forceLoad:true)` runs `javascript:`), `SUIButton.razor:22`, `SUIIconButton.razor:25`, `SUILoadingButton.razor:25`, `SUILink.razor:3`. `SUILink` does not add `rel=noopener` as `SUIButton.razor:88-96` does. `SUIButton` renders `rel=""`. | CMS/tenant-powered navigation links. | `SUIUrl.IsSafeHref` (relative, `http(s)`, `mailto`, `tel`) applied by all `Href` renderers; `rel=noopener` automatic `SUILink`. |
| I5 | Medium | `style` inline from parameters: `SUISkeletonLoader.razor:15` (`Size`), `SUITable.razor:37,48` (`RowStyleFunc` raw), `SUITooltip` (14 style parameters copied to the portal), `TooltipClass` applied to the portal in `body` (`SUITooltip.razor.js:123-126`). | CSS/classe injection from data; CSP breach. | Types `CssLength`/`CssStyle` of I1; tooltip receives a typed `SUITooltipStyle`. |
| I6 | Medium | `Nonce` from `SUIThemeProvider` gives false trust in strict CSP: the library requires `style-src 'unsafe-inline'` because of `style=` inline in `SUIPagination.razor:4,10`, `SUIStat.razor:3`, `SUIText.razor:84`, `SUISkeletonLoader.razor:15,21`, `SUIProgressLinear.razor:7`, `SUIAvatar.razor:8,17`, `SUIAlert.razor:3`, `SUITextField.razor:17,30,49,60,73`, `SUINumericField.razor:48`. | Host with `style-src 'self' 'nonce-…'` sees pagination, statistics and text fields without layout. | Move layout to classes (`.sui-pagination`, `.sui-stat` today do not have CSS); `SUIText.Color` issues existing `.sui-color-*` classes; progress bar via `el.style.setProperty` on JS (CSOM is free of CSP) or custom property. Test enumerating `style` attributes on render. |
| I7 | Low | `SUISnackbarHost.razor:9` interpolates unvalidated class severity; `SUITimeline.TimelinePosition` string → class. | Class injection only. | Enum `SUISeverity`; in a position. |

### 2.2 Interop JS Confidence Border

| # | Sev | Finding | Scenario | Remediation |
|---|---|---|---|---|
| J1 | **High** | Import module without `try/catch` in `OnAfterRenderAsync`: `SUIDialogHost.razor.cs:38`, `SUITooltip.razor:141`, `SUITabs.razor:138`, `SUISlidingTabs.razor:155`, `SUIDrawer.razor.cs:95`, `SUINavGroup.razor.cs:65`, more Forms. Only `SUILoadingButton.razor:152-164` protects. | Transient 404, CSP blocking the module or network timeout → "Unhandled exception rendering component", entire circuit dies. | Helper `SUIJsModule` (`Lazy<Task<IJSObjectReference?>>`, `try/catch`, `ILogger`, `IsAvailable` flag, `DisposeAsync` idempotent capturing `JSDisconnectedException`, `ObjectDisposedException`, `TaskCanceledException`) of the base class. Components degrade to the path without JS. |
| J2 | Medium | Discard Races: `SUINumericField.razor:64-90` (`Dispose()` brand `_disposed`; `OnAfterRenderAsync` pending discards `_module` but leaves field; `DisposeAsync` invokes in discarded reference and only captures `JSDisconnectedException`; `SUISelect.Interop.cs:16` (import pending assigns `_module` after disposal → reference JS leaked); `SUIDateField.razor.cs:200-208` (no gate; listener `pointerdown` in `document` gets `DotNetObjectReference` discarded; `SUIDialogHost.razor.cs:146→80-84→114-134` (fire-and-forget in discarded component); `SUINavGroup.Rail.cs:106,128`; `SUIFilterTree.razor:75,85`. | Fast navigation between pages in Blazor Server → `ObjectDisposedException` not observed; in some cases it knocks down the circuit. | the same `SUIJsModule`; `CancellationTokenSource` component life canceling pending imports and delays. |
| J3 | Medium | Escape swallowed in `document` capture phase by `SUIDialogHost.razor.js:71-77,102` and `SUIDrawer.razor.js:10-14,25`; Select/Autocomplete/DateField treat Escape in the element itself. Escape with `preventDefault` even with closed popup (`SUISelect.razor.js:69`, `SUIDateField.razor.js:117`). | `SUISelect` opened within a dialog: Escape closes the dialog, the listbox never sees the key. Compact Drawer + dialog: Escape closes both. Closed field within dialog: Escape does not close dialogue. | `SUIOverlayManager` (4 section, P4): Layer stack, a single keyboard listener, Escape routed only to the top layer. |
| J4 | Medium | `SUILoadingButton.razor.js:26-27` adds `sui-btn--pending` (`pointer-events:none`, `sui-buttons.css:110`) in click capture; is only removed by 8 s timer or when Blazor rewrites `class`. `InstantFeedback` standard `true`. | `<SUILoadingButton OnClick="TogglePanel">` without playing `IsLoading`: second click ignored by 8 s. | `InstantFeedback` standard `false` unless `IsLoading` is connected; JS clears the class by `MutationObserver` in `aria-busy` or after fixed short animation. |
| J5 | Medium | Double activation when JS arrives late or not: triggers with `@onclick` **e** keydown Enter/Space → `Toggle` (`SUIDateField.razor:27-28`, `SUISelect.razor:31-32`); idem calendar day (`SUIDateField.razor:88-89`). `<button>` synthesizes `click` natively in Enter/Space; the suppression depends on `preventDefault` in JS that only connects after the first `OnAfterRenderAsync` (and in Select only with items). | Asset 404 or CSP → Enter opens and closes; Unusable keyboard; Enter in one day shoots `ValueChanged` twice. | Remove Enter/Space from .NET handlers (leave native click), keep only ArrowDown/Escape; extract a shared `SUIPopupTrigger` fragment. |
| J6 | Low | No fingerprint of JS modules (`?v=2` manual in three places, none in the other nine); `sufficit-ui.css` without fingerprint on the samples. | Browser cache serves old JS after package update. | Use the .NET 9/10 static web asset fingerprint (`@Assets[]`, `ImportMap`) and import by solved path; remove `?v=`. |
| J7 | Low | `document`/`window` permanent listers without counting per page at `SUILoadingButton.razor.js:16-37`; unrendered rail flyout observers (`SUINavGroup.razor.cs:58-72`). | Cumulative cost in long SPA. | Register via `SUIOverlayManager`/`lib.module.js` with `enhancedload` lifecycle. |

### 2.3 Component Correction

| # | Sev | Finding | Scenario | Remediation |
|---|---|---|---|---|
| C1 | **High** | static process event `SUINavGroup.Rail.cs:42` `private static event Action<SUINavGroup>? RailFlyoutOpened`; `OpenFlyout` (`:54`) notifies **all** process instances; handlers call `InvokeAsync(StateHasChanged)` in other user components (`:85-95`). | Blazor Server: user A passes the mouse on the rail → flyout of every other user closes; N circuits → N handlers per hover; references attached by the static delegate to the disposal. | `SUIRailFlyoutCoordinator` Scoped registered in `AddSufficitUI` or `SUINavRailScope` shelled by the drawer. Test with two `TestContext` bUnit proving isolation. |
| C2 | **High** | `SUITable.razor:9` passes `Indeterminate="true"` to `SUIProgressLinear`, which does not have that parameter (`SUIProgressLinear.razor:10-31`); turns HTML attribute; `Value=0` → `scaleX(0)`; AT listens to `aria-valuenow="0"`. `AccessibilityContractTests.cs:284-287` only verifies that there is a progressbar. | Every table with `Loading=true` shows invisible bar and announces 0 %. | Add `Indeterminate` to `SUIProgressLinear` (omit `aria-valuenow`, slide animation); test that the bar is not on 0 scale. Gate: `DynamicComponent`/unknown parameters fail in Debug. |
| C3 | Medium | `SUISelect<T>`: `Equals(item.Value, Value)` between `object?` and `T` (`SUISelect.razor.cs:126`) never home for `Guid`×string or `long`×int → placeholder displayed with defined value, `aria-selected` never `true`; Enter uses `_items[_activeIndex]` without upper limit after `Unregister` (`:243-245,177-184`) → `IndexOutOfRange` kills the circuit; `Convert.ChangeType` can be released `OverflowException` (`:380`). | Item list changes while the menu is open; form with `Guid` and string values. | generic `SUISelectItem<T>` and `ISUISelectRegistry<T>` with `EqualityComparer<T>`; `_activeIndex` clamp in `Unregister`. |
| C4 | Medium | `<textarea …>@Value</textarea>` (`SUITextField.razor:26`) defines `defaultValue`; after the user type, programmatic changes of `Value` do not appear. | "Clean form" leaves the old text. | `value="@Value"` as an attribute (the renderer defines `.value`). |
| C5 | Medium | Fusion and culture: `Today = DateOnly.FromDateTime(DateTime.Today)` on the server (`SUIDateField.razor.cs:112`); format directed by `CurrentUICulture` (`:110`); strings via `IsPortuguese` (`:152-159`) and literal pt-BR in `SUIAutocomplete.razor.cs:91-103,175`, `SUINumericField.razor:150-153,205`, `SUITextField.razor:147,215`, `SUIPagination.razor:14-61` (with `N0` in `CurrentCulture`), `SUIDialogHost.razor:21`, `SUIConfirmDialog.razor:9-10`, `SUISnackbarHost.razor:11`, `SUICopyToClipboard.razor:100-111`, `SUITableEmpty.razor:33,36` (which still breaks `". "`, `:59-63` descriptions, starting "Mr. Silva"). | User en-BR at 9:30 p.m. in UTC host: "Today" picks tomorrow. App with `en` UI and `pt-BR` culture shows `mm/dd/yyyy`. | `TimeProvider` injected (+ browser offset per circuit); `ISUILocalizer` with standard pt-BR feature; `Culture` (format) separated from strings; Remove the phrase heuristics. |
| C6 | Medium | `SUITable<T>`: `Items?.ToArray()` unrendered (`SUITable.razor:4`) renumbers `IQueryable`; `@key` falls to the item reference (`:36,47`) → Repeat instance or records with equal value cast duplicate key exception. | List with the same object twice knocks down the render. | Materialize in `OnParametersSet`; `@key` per tuple `(RowKey, index)` when `RowKey` is null; require `RowKey` for value types. |
| C7 | Medium | Dialogues: untyped result `Task<object?>`; one dialogue at a time (the second closes the first with `null`, `SUIDialogHost.razor.cs:68-72`); `SUIDialogService.cs:61` does hardcast `IDictionary → IReadOnlyDictionary` (`InvalidCastException` for implementations that are not `Dictionary`); wrong parameter key in `DynamicComponent` launches during rendering. Snackbar without queue (messages before the host signing are lost) and without lock. | `ShowAsync<T>(…, {["Mesage"]=…})` takes down the circuit. Confirmation nested in another dialogue cancels the father. | `ShowAsync<TDialog,TResult>` → `SUIDialogReference<TResult>`; `Stack<SUIDialogRequest>` on host; `SUIDialogOptions`; validate keys against `[Parameter]` of `T` (muffled reflection) and miss `SUIDialogReference` instead of render; copy parameters to new `Dictionary`. Snackbar with limited queue and replay as dialogue. |
| C8 | Medium | Tabs: `ActiveIndexChanged.InvokeAsync` fire-and-forget (`SUITabs.razor:108`, `SUISlidingTabs.razor:127`); Unmounted inactive panels (`SUITabs.razor:29-38`); Arrows stop in disabled tab in SlidingTabs. | Exception of the father not observed; form status lost when changing tab. | Option `KeepPanelsMounted`; Callback `await`; jump disabled; local state mirror as `SUINavGroup._expandedState`. |
| C9 | Medium | Buttons (`SUIButton.razor:17,31,112-121`, `SUIIconButton.razor:20,34,101-110`, `SUILoadingButton.razor:36`) set `disabled` while the handler runs → the browser drops focus. | Keyboard user presses "Save": when finished, focus on `<body>`, mute screen reader. | Busy state with `aria-busy` + `aria-disabled` + CSS `pointer-events:none`, keeping focus. |
| C10 | Medium | Surrender churn in navigation: new unrendered `RailFlyoutContext` (`Rail.cs:46-47`); `SUINavigationContext` replaced in all `OnParametersSet` (`SUINavGroup.razor.cs:252-261`) → all descendants re-render to each father's surrender; one trip to JS per unrendered root group (`:71`). | Menu with 40 links re-render whole when opening a group. | Cache the record and replace it only when `Disabled`/`Expanded` change. |
| C11 | Low | Dead or misleading parameters: `SUINavLink.TabIndex` (never rendered), `SUINavGroup.Ripple`, `SUILayout.DrawerOpenChanged` (never invoked), `SUITable.SortBy`/`InitialDirection`, `SUIProgressCircular.CounterClockwise` (class `--reverse` without CSS), `SUICheckbox.ColorValue` (without CSS), `SUIAutocomplete.ChildContent` (never rendered), `SUIAvatar ColorValue` (issue `sui-color-*`, color the text instead of the background). `GetInitials` skips words ≤ 3 letters ("Bob Lee" → empty avatar). `SUIIcon.Name == null` → NRE. | API promises what doesn't deliver. | Remove or implement; class ↔CSS parity test (section 4, P9). |
| C12 | Low | `SUISwitchButton` mutates the `Checked` parameter itself (`:39`); `SUIAutocomplete` with `T` structure: clean button always visible and "clean" publishes `default` (`SUIAutocomplete.razor.cs:150-151,215`); `Convert.ToString(double)` produces `"1E-07"` that `type=number` rejects (`SUINumericField.razor:186`); `aria-describedby=""` rendered when empty. | State noise. | Corrected by the base class of inputs. |

### 2.4 Accessibility (WCAG 2.2 AA + WAI-ARIA APG)

| # | Sev | Finding | Scenario | Remediation |
|---|---|---|---|---|
| A1 | **High** | `<tr role="button">` on clickable lines (`SUITable.razor:36-41`) removes semantics from linha/célula; every cell turns the contents of the button; `aria-required-children` fails. | Screen reader loses navigation per table in any table with `OnRowClick`. | Keep `tr` as a line; `ActivateOnRowClick` mode renders `<button>` visually hidden in the first cell (or named link column) and keeps the handler in line; or `role="row"` + `aria-selected` for selection grids. |
| A2 | **High** | Contrast (computer): of course `--sui-text-disabled #94a3b8` sobre surface **2,56:1** e sobre surface-2 **2,34:1** (is the text color of disabled inputs, `sui-foundations.css:255`); border of input/checkbox `--sui-border-strong #cbd5e1` about white **1,48:1** (1.4.11 pede 3:1); `--sui-border` **1,23:1**. Escuro: `--sui-border #334155` **1,72:1**; dark CSS fallback (without providing) secondary text **3,75:1** / **3,07:1** porque `SUITheme.Dark` (`SUITheme.cs:23-30`) e `sui-foundations.css:123-147` divergem. `SUIStatusBanner` hardcoded: sinal info `#0369a1` sobre `#202326` **2,66:1**, primário **3,06:1** (`sui-shared-status-banner.css:55,63`). Pairs passing: primário/contraste 5,17; primary text 17,85; secundário 7,58; semânticos 5,9 a 7,1. | User with low view does not distinguish disabled field or field edge. | `SUIPaletteContrastTests` itering paper pairs for `SUIPalette.Default` and `SUITheme.Dark` via `SUIColorContrast`; `TextDisabled ≥ #64748b` (4,76) or disabled by `opacity` on approved color; `BorderStrong` for control ≥ 3:1; banner signals derived from the theme. Generate CSS token block from C# (P3). |
| A3 | Medium | Tooltip 1.4.13 failure: no escape in `SUITooltip.razor.js`; `pointer-events:none` (`sui-portals.css:32`) + hide in `pointerleave` → not "hoverable"; focusless anchors receive `aria-describedby` in an `<span>` (`js:142-146`) and never open by focus. | Keyboard inaccessible tooltip content and unreadable with zoom. | Portal managed by `SUIOverlayManager` with Escape; allow hover on the portal; require focusable anchor or automatic `tabindex=0`. |
| A4 | Medium | Rail Flyout: `role="menu"`/`aria-haspopup="menu"` (`SUINavGroup.razor:11,21`) with children `<div><a>` and `<nav>` nested → `aria-required-children`; No arrows, no escape, no `@onfocusout`. Each non-rail group emits `<nav aria-label>` including nested (`:57-61`) → dozens of navigational landmarks. | Keyboard: flyout opens in focus and stays open after focus exits. | Pattern disclosure (`aria-expanded` on trigger, `role=group aria-labelledby` on panel); only the root group emits `<nav>`, nested `<div role="group">`. |
| A5 | Medium | Dialogue: initial focus on X button (`SUIDialogHost.razor.js:113-114`) and not on safe action; without `aria-describedby` for the message; no `body` scroll lock; background depends on `aria-modal`, not `inert`; trap does not redirect Tab from outside (`:26-30,93-99`). Drawer: focus selector omits `input/select/textarea` (`SUIDrawer.razor.js:16`). | Mobile Drawer with filter input as last focus: Tab escapes modal. | `SUIOverlayManager` with shared `focusables()` (inputs, `[inert]`, `visibility:hidden`), `inert` in siblings, scroll lock, `SUIDialogOptions.InitialFocus`. |
| A6 | Medium | Forms: `SUISwitch.razor:5` without `role="switch"`; `SUISwitchButton.razor:4` without `aria-pressed`; `SUIDateField` only has `Required`/`aria-required`, no visual brand (3.3.2); calendar grid with `role="row"`/`columnheader` outside `role="grid"` (`SUIDateField.razor:65-72`) and `<button role="gridcell">` (not allowed by ARIA in HTML); Tab exits the calendar without closing; combobox only selection without type-ahead (APG); Autocomplete capture Home/End preventing moving the cursor (`SUIAutocomplete.razor.cs:299-312`); `SUIChoiceCard` without `radiogroup`/fieldset and with N identical `role=alert` errors per group (`SUIChoiceCard.razor:48-51`); `role="alert"` error only in Checkbox/Switch/ChoiceCard; TextField/Numeric reserve error space only with `EditContext` (lines change height in `SUIFormGrid`). | Each item is a component compliance failure. | Classe base `SUIInputBase<T>` com `Required`, marcador, `aria-required`, erro uniforme; `SUIListboxNavigator` com type-ahead; `SUIChoiceGroup<T>`; `<table role=grid>` com `<th>` e `<td role=gridcell tabindex>` roving. |
| A7 | Medium | Table: without `Caption`/`AriaLabel`; `aria-busy` on `div` and not on `<table>`; `aria-sort` impossible; Sort icon revealed only in `:hover` (`sui-sort-label.css:31,34`), never in `:focus-visible`. Pagination with fixed pt-BR strings. | Orderly heads don't announce direction. | `SUITh.SortDirection` issuing `aria-sort`; `SUITableSortContext` shelled; `Caption` renders `<caption class="sui-sr-only">`. |
| A8 | Medium | Live regions: `SUIAlert` always `role="alert"` (assertive) even for persistent Info; `SUIStatusBanner` puts `role="status"`+`aria-live` in an entire region with fixed `<h2>` (`:6-8,18`); snackbar host `aria-atomic="true"` re-enacts all entries at each change and `danger` uses polished `status`; no pause in hover/foco. | Screen reader interrupted by static content; critical error announced as polished. | Override-derived paper; `HeadingLevel`; live region limited to description; `aria-atomic` per entry; `role=alert` for danger/warning; `PauseOnHover`. |
| A9 | Medium | Accessible names: `SUIIconButton` with `Icon` and without `Title` has no name (`SUIIconButton.razor:26,34`, svg `aria-hidden`); `SUICopyToClipboard` in ChildContent mode is `<span>` only-click with `stopPropagation` (`:18-22`); `SUIStatusBadge` unnamed icon only; `SUIAvatar` with `Alt=null` omits `alt`; `SUIProgress*` with `AriaLabel=null` without name; `SUISkeletonLoader` without `aria-hidden`/`aria-busy`. | Icon buttons advertised as "button." | `Title` `[EditorRequired]` + test; `SUICopyToClipboard` involves in `<button type=button>`; `alt=""` decorative; Skeleton `aria-hidden`. |
| A10 | Low | Reduced movement: `sui-shared-dialog-host.css:63-67` zeros the undetermined spinner animation (indistinguishable static arc of "ready"); `prefers-reduced-motion` duplicate blocks in 12 files. | User with reduced movement does not know that is loading. | Slow down (2,4 s as `sui-buttons.css:124-126` already does) instead of removing; centralize on a custom-media. |
| A11 | Low | Global CSS leak: `:root { overflow-wrap: anywhere }` (`sui-foundations.css:173`) rewrites the line break of the entire document; `:root { color-scheme: light }` (`:120`) forces light controls on dark host without SUI; `.theme-dark`/`:root.theme-dark` without prefix; `.sui-root *` box-sizing turns global reset because the provider involves the app. An `!important` (`nav-2.css:116`) but `StyleContractTests.cs:123` allows one per file (37 files). | Host mixing SUI with other library see line breaks and scrollbars change. | Scope `overflow-wrap` and `color-scheme` to `.sui-root`; `.theme-dark` for an optional `sui-compat-theme-dark.css`; global budget of `!important` = 0 with allowlist. |

### 2.5 Supply Chain and Delivery

| # | Sev | Finding | Scenario | Remediation |
|---|---|---|---|---|
| S1 | **High** | Release = unprotected tag push (`build.yml:448`); `production` environment without rules, `can_admins_bypass: true`; `main` without mandatory revision, `enforce_admins: false`; zero rulesets; Free tags. | Engaged maintainer credentials or `git push --tags` by mistake publishes irrevocable GA version on NuGet.org at ~5 minutes without PR or review; the ten consumers in `2.*` receive it in the next restor. | **[op]** Rulet for creating `v*` tags restricted to release paper; mandatory reviewers in the `production` environment; mandatory `main` revision with `enforce_admins`. Design Lever: publish only from `release` created by revised workflow. |
| S2 | **High** | Workflow-level `permissions: contents: write` (`build.yml:20-23`) applies to css, build, pack, component-tests, browser-tests, and lighthouse. Those jobs run `npm ci`, `dotnet restore`, Playwright `install --with-deps`, and `npx --yes lighthouse@12` (`:426`, without an exact pin or lockfile). | Compromise any transitive dependency of these jobs runs with write token in the repository and can push commit in `main` (which already receives pushes from the bot). | **[op]** Set `contents: read` at workflow level, move baseline refresh into its own workflow with `contents: write`, and pin `lighthouse` as a development dependency in `package-lock.json`. |
| S3 | Medium | Refresh direct visual baselines in `main` by bot (`build.yml:316-326`; 5 commits). | Captured return becomes the truth of the gate without revision. | Open PR instead of `git push`. |
| S4 | Medium | long-life `NUGET_API_KEY` maintained for `maintenance.yml`, which never ran; Publication already uses OIDC. NuGet.org policy expires old keys in 2026-11-01. | Key leak allows push/unlist of any version. | **[op]** Delete the secret; desist once by the UI and remove the workflow. |
| S5 | Medium | `validate-package.sh:77` and `Showcase.csproj:19-20` hardcodam `10.0.12`; Dependabot only watches `/src`; `tests/` and `samples/` outdated (bUnit 2.9.0 → 2.11.3, NUnit 4.3.2 → 4.6.1, Test.Sdk 17.14 → 18.10, coverlet 6 → 10). | Next bump for 10.0.13 → NU1605 in synthetic consumer → `pack` red until manual edition. | Script reads the version of nuspec; Dependabot covers `samples/` and `tests/`. |
| S6 | Medium | API Baseline detects only removals; without `PackageValidationBaselineVersion`; analyzers/warnaserror only in IC; with no pre-release channel; `AssemblyVersion` changes with each release. | New public member or binary break pass without revision; consumer compiled against newer SUI that implanted fails with `FileLoadException`. | Failed to `atual − baseline`; remove inherited interfaces from the file; `PackageValidationBaselineVersion` = last tag (CI passes `git describe`); `TreatWarningsAsErrors`, `AnalysisLevel=latest-recommended`, `EnforceCodeStyleInBuild` in `Directory.Build.props`; allow `2.yy.MMdd.HHmm-<label>.N` behind `prerelease` environment; `AssemblyVersion` fixed `2.0.0.0` with calendar in `FileVersion`/package. |
| S7 | Low | Package embarks CSS three times (55 + 90 + 37 KB); `validate-package.sh` Czech 6 12 modules JS; catalogue checks only in `pages.yml`; CodeQL only C# (13 files sent JS are not analyzed); `Packing` configuration dead; collision of tags in the same minute → 409. | Bloat and partial gate blindness. | Stop copying sources to `wwwroot/styles`; derive the list of modules of `src/**/*.razor.js`; move catalog checks to `build.yml`; `javascript-typescript` in CodeQL. |

Scanner results: `npm audit` 0 vulnerabilities; `lightningcss` 1.33.0 is the last; `dotnet list package --vulnerable --include-transitive` clean in `src`, tests and samples; `Microsoft.AspNetCore.Components` 10.0.12 is the last. Published package loads NuGet.org repository signature, `.snupkg` with portable pdb, SourceLink metadata (`commit`, `branch`), README and icon.

### 2.6 Fragile defaults that the consumer receives "free"

- Global CSS leak in `:root` (A11) and `color-scheme` forced.
- Global JS state of process in rail (C1).
- `InstantFeedback=true` by default (J4).
- Non-replaceable (C5) en-BR Strings.
- Listbox/tooltip/dialog/snackbar without layer coordination (J3).
- No network calls, telemetry or analytics: checked by grep in `src/` and `samples/`.

---

## 3. Market Comparison (State 2026-09-19)

Primary sources consulted today: NuGet.org, GitHub repositories, Microsoft Learn, supplier price and accessibility pages, W3C DTCG, npm. **[V]**verified,**[U]** uncertain.

### 3.1 Facts Table

| Biblioteca | Stable version (date) | .NET | License/price | Components | Stars / downloads |
|---|---|---|---|---|---|
| MudBlazor | 9.10.0 (2026-09-13) [V] | 8/9/10 | MIT | ~83 families | 10,6 k / 37,3 M |
| Radzen Blazor | 11.4.1 (2026-09-17) [V] | 8/9/10 | MIT (premium themes paid) | 145+ | 4,35 k / 21,8 M |
| Microsoft Fluent UI Blazor | 4.14.4 (2026-07-30); v5 also RC5 (2026-08-09) [V] | 8/9/10 | MIT | 56 | 4,8 k / 3,7 M |
| Blazorise | 2.3.2 (2026-09-08) [V] | 8/9/10 | Dual: Community restrito, Pro €590/dev/ano, Enterprise €990 | 90+ | 3,5 k / 7,1 M |
| Ant Design Blazor | 1.6.2 (2026-06-16) [V] | 5–10 | MIT | 75 | 6,2 k / 2,8 M |
| Havit.Blazor | 4.27.0 (2026-09-15) [V] | 8/9/10 | MIT | 70+ | 604 / 749 k |
| BootstrapBlazor | 10.10.2 (2026-09-11) [V] | 6–10 | Apache-2.0 | 135+ | 4,9 k / 5,8 M |
| Blazor Bootstrap (vikramlearning) | 4.0.0 (2026-08-30) [V] | 8/9/10 | Apache-2.0 | — | 1,2 k / 2,6 M |
| Telerik UI for Blazor | 15.0.1 (2026-08-27) [V] | — | US$ 749 a 1.249/dev/ano | 120+ | fechado |
| Syncfusion Blazor | 2026 Vol 2 (Grid 34.2.8, 2026-09-14) [V] | 8/9/10 | US$ 1.199/dev/ano (mín. 5); Community License com limites | 145+ | fechado |
| DevExpress Blazor | 26.1.5 (2026-09-18); 26.2 in dez/2026 requires .NET 10 [V] | 8 | subscription US$ 1.078/year [U] | — | fechado |
| Headless Blazor: Blazor Blueprint, NeoUI, Blazix.BaseUI, Blaizio, Navius | 0.x, 2026 assets [V] | 8/10 | MIT/Apache | 16 to 28 primitive + stylized layer | 0 a 600 |
| **SUI (this project)** | 2.26.918.1935 (2026-09-18) | 10 | MIT | 69 | private / 27 versions in 6 weeks |

### 3.2 Eixos

1. **Component Architecture.**All established libraries have their own base class (`MudComponentBase`, `RadzenComponent`, `FluentComponentBase`, `BaseComponent`), generics where there are data, templates and cascade providers. The novelty of 2026 is the headless layer in Blazor (Blueprint, NeoUI, Blazix.BaseUI, Blaizio, Navius), mirroring Radix/Base UI/Headless UI: ARIA + keyboard + focus + `data-state` without CSS, with skin on top. Fluent v5 brings global "Default Values" by type; Blazorise 2.0 unified `Value/ValueChanged/ValueExpression` and published migration analyzer.**SUI**: without base class, which places it below all those set out in that axis; comportamento/pele separation does not exist.
2. **Theme and tokens.**Two fields: C# object emitting custom properties (MudBlazor, Blazorise, Radzen) and only-CSS skin (Havit, BootstrapBlazor, shadcn-style). DTCG published the first stable version 2025.10 in 2025-10-28 (Format, Color, Solve), adopted by Figma, Penpot, Style Dictionary, Terrazzo. Tailwind 4 uses `@theme` CSS-first. Web material has been in maintenance since 2024-06. No Blazor library exports DTCG today.**SUI**: C# model → custom properties is the market standard, but raw strings and C#/CSS duplication (difference dark) are below MudBlazor/Blazorise, which type colors and generate CSS from the model.
3. **Delivery and isolation of CSS.**Everyone sends a global bundle; No one uses CSS isolation on a library scale. Compressionless measured sizes: MudBlazor 625 KB, Radzen 761 KB, BootstrapBlazor 569 KB, AntDesign 690 KB, Havit 244 KB, Telerik 747 KB to 1,15 MB, Syncfusion 537 to 552 KB, Radix Themes 813 KB.**SUI: 55 KB minified (+ 37 KB escopado), 10 KB gzip.** It is the best market position on this axis, but the double scope strategy and the three copies in the package are debt.
4. **Interop model JS.**Single Script (MudBlazor 70 KB, Radzen 288 KB), web components runtime (Fluent) or ES modules per component (Havit, Blazix.BaseUI). Official library orientation is `{PackageId}.lib.module.js` with `afterWebStarted` and, for static SSR, the `PageScript` standard listening to `enhancedload`.**SUI** uses ES modules per component (modern) but without library initializer and without enhanced browsing treatment.
5. **Render Mode Matrix.**The framework has static SSR, InteractiveServer, WebAssembly, Auto, streaming; `RenderFragment` does not cross the static border→interactive. MudBlazor: "static rendering is not supported"; Radzen and Telerik require interactivity; Havit has "some support for static SSR"; Fluent v5 improved static SSR in RCs.**SUI**: without any mode awareness; Select/Autocomplete do not render native control; only Server and WASM are exercised. MudBlazor/Radzen equivalent, below Havit/Fluent.
6. **Posture accessibility.**Commercials lead: Telerik with WCAG 2.2 table per component and VPAT; Synfesion with WCAG 2.2 + 508 + manual screen reader tests; DevExpress 26.1 with 45+ improvements; Radzen with AA palette, high contrast AAA (paid) and VPAT 2.5. MudBlazor without declaration and with open foco/contraste issues. Blaizio goes to work by family in light and dark in the IC.**SUI**: strong intention (would by field, sr-only, ax in browser, Lighthouse a11y = 1,0, targets of 44 px, `focus-visible`), but findings A1 to A11 show that real compliance is at MudBlazor level, below Radzen and commercials.
7. **API stability and versioning.** SemVer with major following .NET (MudBlazor 9, Radzen 11, Blazorise 2 with migration CLI, BootstrapBlazor 10 the day after GA). None of them use `PublicApiAnalyzers`. **SUI**: `2.yy.MMdd.HHmm` calendar is compatible with `2.*`, but hides breaks; the baseline that only detects removals and the absence of pre-release are below Blazorise and Fluent.
8. **Size and budgets.**No one publishes budgets of CSS/JS, Lighthouse or size gates.**SUI is ahead of the market**: gzip/brotli byte budgets, line budgets per file, Lighthouse with thresholds, `performance` API in tests.
9. **Testes.**bUnit is universal (2.11.3 in 2026-09-13); Fluent has Verify + Playwright; Blazorise has Playwright.Nunit; MudBlazor renders examples of docs as tests; visual baseline and axe in IC are rare (Blaizio).**SUI**: 698 tests bUnit + 110 Playwright with axe + visual baselines + budgets is the second best infrastructure in the group, behind only Fluent in depth; the gap is what the tests do not cover (overlays, static SSR, missing JS, negative paths).
10. **Supply chain and supply chain.**Radzen several times a week; monthly MudBlazor; Quarterly Telerik. Trusted Publishing from NuGet.org since set/2025; old keys expire in 2026-11-01; OSS adoption still shallow (BootstrapBlazor uses OIDC; MudBlazor, Radzen and Ant Design still use long secrets).**SUI already uses OIDC and fixes actions by SHA**, ahead of the majority; the governance of tag/ambiente (S1, S2) is what is missing.

### 3.3 2026 "modern" baseline for a Blazor library, and where SUI is

| Item | SUI status |
|---|---|
| Multi-target net8/9/10 | only net10 (acceptable for internal consumer, limits adoption) |
| Explicit surrender matrix, Static SSR secure | ausente |
| JS Enhanced Navigation Aware (`lib.module.js`, `enhancedload`) | ausente |
| Tokens as custom properties with semantic layer; export DTCG | partial (tokens yes, without separate semantic layer, without DTCG) |
| Changing theme in runtime without FOUC | sim (inline `<style>` do provider) |
| Single Bundle Fingerprinted with `@layer` and prefix | prefix yes; no fingerprint; without `@layer`; three copies |
| Size budgets in the IC | **sim, above market** |
| WCAG 2.2 AA per component + axe in CI + declaration | yes, it does; non-compliance; no declaration |
| Separated headless layer | ausente |
| Public API Baseline with Addition Detection + Break Policy | parcial |
| bUnit + Playwright em Server/WASM/SSR + baselines visuais | Server and WASM yes; SSR not |
| Location and RTL | absent (st-BR fixed) |
| QuickGrid compatible data standards | missing (`SUITable` is basic) |
| Trusted Publishing OIDC, assinatura, SBOM | OIDC yes; SBOM not |
| Global default system and migration CLI/analyzer | ausente |

### 3.4 Ranking

By readiness as the sole foundation of production UI (architecture, a11y, breadth, stability), in 2026-09:

1. Telerik UI for Blazor
2. Syncfusion Blazor
3. DevExpress Blazor
4. MudBlazor
5. Radzen Blazor
6. Blazorise
7. Microsoft Fluent UI Blazor (v4 stable; v5 when exiting RC rises to 4.o)
8. BootstrapBlazor
9. Havit.Blazor
10. Ant Design Blazor
11. **SUI**
12. Blazor Blueprint / NeoUI / Blaizio (headless, jovens)

SUI beats everyone in bundle size and budgets, tied to average in test infrastructure and OIDC pipeline, and loses in base class, accessibility compliance, static SSR, breadth (no real grid, no generic menu/popover, no time picker, no upload, no tree, no location), API stability and release governance.

---

## 4. Architectural score and improvements

### 4.1 Notes (0 to 10)

| Size | Nota | Objective Justification |
|---|---|---|
| Security | **5,0** | 1 Critical (I1), 3 High (I2, I3, S1) and 1 Pipeline High (S2) versus: zero vulnerable dependencies, zero global JS, zero `innerHTML`, OIDC, actions fixed by SHA, real package smoke test, no telemetry. The sinks require the consumer to route unreliable data, but a design system must be secured by construction. |
| Arquitetura | **5,5** | Clean taxonomy, ES modules per component, tokens in custom properties, without dependence on third parties, contract gates and budget. Against: no base class (6 copies of each concern), static process event, three competing foco/Escape managers, icons and stringly-typed variants, two CSS scopes and three copies in the package, duplicated theme in C# and CSS, no consciousness of rendering mode, no location abstraction, untyped dialogue. |
| Code quality | **6,0** | Consistent style, nullable, XML docs complete, 698 rapid tests, contract tests reading the repository. Contra: systematic duplication, 10 dead parameters, 10 divergences comment↔code, fire-and-forget disposal races, analysisers and warnaserror missing from csproj. |
| Acessibilidade | **5,0** | Intent and tooling above the OSS average (air per field, axe, Lighthouse 1,0, targets 44 px, reduced movement). Contra: 2 Altos (`tr role=button`, disabled text contrast 2,56:1 and 1,48:1 borders), 8 Standard mediums (tooltip 1.4.13, Escape, rail menu, dialog, switch without scroll, calendar grid, `aria-sort`, live regions). |
| Full functionality | **5,0** | 69 components cover the core of forms, navigation, overlays and feedback. Missing to be unique foundation: grid with integrated ordenação/paginação/virtualização, generic menu/dropdown/popover, time/date-time picker, upload, tree view, breadcrumb, form stepper, location, RTL, static SSR. |
| Consumer experience | **6,0** | An `AddSufficitUI`, an `<link>`, XML docs, symbols, SourceLink, generated catalog and Showcase published. Contra: `2.*` receives all tag in the act without pre-release, unstable `AssemblyVersion`, three names for the attribute dictionary, `Class` vs `CssClass`, fixed pt-BR strings, CSP requires `unsafe-inline` despite `Nonce`, JS without fingerprint. |
| Readyness for production | **5,5** | Build and green tests, IC with 3 array browsers, package validated by smoke test, already consumed by 13 repositories. Against: six weeks of age, 27 releases GA in six weeks, release without protection, exceptions that topple the circuit (J1, C3, C7), static state between circuits (C1), visual baseline that only passes in the exact runner. |
| **Geral** | **5,4** | Simple average. Promising library, well instrumented, with structural debt concentrated on a single root problem: absence of shared layers (component base, input base, overlay manager, theme writer). |

### 4.2 Architecture improvements by impact

**P1. `SUIComponentBase` and `SUIInputBase<T>` (+ `SUIPopupInputBase<T>`).** Introduce `src/Components/SUIComponentBase.cs` with `Class`, `Style`, `AdditionalAttributes` single, `SUIAttributes.Merge` (first plate, `class`/`style` concatenate, `id` honored, `role`/`type`/`href`/`on*`), `SUIClassBuilder` and `Slug` shared, optional `SUIJsModule`. `SUIInputBase<T>` adds `Id`/`EffectiveId` single, `Label`, `HelperText`, `ErrorText`, `Invalid`, `Required` (marker + `aria-required`), `Name` with `NameAttributeValue` derived from `ValueExpression`, `AriaDescribedBy` compound, `Disabled`, `SUIFieldBinding` lifecycle, erro/ajuda fragments uniform with `role=alert`, `ISUILocalizer`. `SUIPopupInputBase<T>` adds `_open`, focus-out controller, popover transitions and `SUIListboxNavigator` (indexes, type-ahead, skip disabled). Migrate 9 inputs. Solves I3, J2, J5, A6, C4, C12, L1-L10 of the form section. Trade-off: plays all `src/Components/Forms` files; do in a PR per component with updated API baseline.

**P2. Typed icon value `SUIIconRef`.** `src/Components/DataDisplay/SUIIconRef.cs`: `readonly record struct` with `Named(string)` and `Path(string d, SUIIconStroke)` plants; `SUIIcons` turns `SUIIconRef`; all parameters `Icon`, `StartIcon`, `EndIcon`, `ExpandIcon`, `LoadingIcon`, `AdornmentIcon`, `IconPath` change type; `SUIIcon` renders by `AddAttribute`. Unify the three icon dialects (name switch, `SUIIcons` constants, `SUIEmptyState` mini-set) into a single record. Solves I2 and the "silent circle" of unknown name. Trade-off: API crash; a release with `[Obsolete]` and sanitizer.

**P3. `SUIThemeCssWriter` with CSS types and fallback generation from C#.** `src/Themes/Css/` with `CssColor`, `CssLength`, `CssFontStack`, `CssShadow`, `CssTiming`; `SUIPalette`/`SUITypography`/`SUILayout` typed; `SUIThemeCssWriter.Write(ISUITheme)` single and tested; `tools/TokenGen` tool that generates the `sui-foundations.css` token block from `SUIPalette.Default` and `SUITheme.Dark`, verified by the same `--check`; test that requires that any `--sui-*` of the CSS has property in the model or is in allowlist; `SUIPaletteContrastTests`. Publish tokens only in wrapper and give `data-sui-theme` portals copied by JS (resolve the `.theme-dark` conflict in `body`). Solves I1, I5, A2, D6-D9, D12 of the theme. Trade-off: consumers passing exotic CSS need `CssValue.Unsafe`.

**P4. `SUIOverlayManager` + `sui-overlay.js`.** Service Scoped registered in `AddSufficitUI` and single module with layer stack: a keyboard lister in `document`, Top-Routed Escape, `inert` in the brothers, `focusables()` shared (inputs, `[inert]`, `visibility:hidden`), scroll lock, focus restore, z-order by `--sui-z-*`. DialogHost, Compact Drawer, Rail flyout, tooltip, Select/Autocomplete/DateField record and unregister. Solve J3, J7, A3, A5 and part of A6. Trade-off: a larger module shared and migration of the three form popovers.

**P5. Track Coordinator Scoped and ARIA navigation.** Replace static event with `SUIRailFlyoutCoordinator` Scoped (or `SUINavRailScope` shelled); flyout as disclosure (`aria-expanded` + `role=group aria-labelledby`), `@onfocusout` and Escape; only the root group emits `<nav>`; cache `SUINavigationContext`. Solve C1, C10, A4.

**P6. Render Mode Strategy.** Input Base exposes `NameAttributeValue`; `SUISelect` renders native `<select name>` and `SUIAutocomplete` `<input name>` when `RendererInfo.IsInteractive == false`; `Sufficit.Blazor.UI.lib.module.js` with `afterWebStarted` and `enhancedload` for global listeners; `HtmlRenderer` tests for static SSR and an InteractiveAuto sample. Solves form H3 and 2 and 3 item from 2026 baseline. Trade-off: Two render paths per popup component.

**P7. Snackbar dialog and parity type API.** `ShowAsync<TDialog,TResult>` → `SUIDialogReference<TResult>`, host stack, `SUIDialogOptions` (backdrop, Escape, initial focus, labels), parameter key validation, defensive copy of dictionary; `SUISnackbarService` with limited queue and replay, `SUISeverity` enum, `aria-atomic` per input, `PauseOnHover`. Solves C7, A8, I7.

**P8. Governance of release and gates of API.** Rulet tags + reviewers in `production` environment; `contents: read` at the top of workflow; visual baseline per PR; delete `NUGET_API_KEY`; API baseline failing additions and no inherited interfaces; `PackageValidationBaselineVersion` = last tag; `TreatWarningsAsErrors` + `AnalysisLevel=latest-recommended` + `EnforceCodeStyleInBuild` + `.editorconfig` in `Directory.Build.props`; pre-release channel `2.yy.MMdd.HHmm-<label>.N`; `AssemblyVersion` fixed `2.0.0.0`; Dependabot in `samples/` and `tests/`; `javascript-typescript` in CodeQL; `build.yml` catalog checks. Solve S1 to S7 and S6. Majorly operational; the design lever is the addition gate and package validation against the previous version.

**P9. Consolidation of CSS.** A scope strategy by explicit decision (recommendation: global prefixed for everything that is composed of children, isolation only for SUI childless leaves); stop copying `wwwroot/styles/*` into the package; `ClassCssParityTests` (`.sui-*` selectors of bundle+spaced × class literals in `.razor`/`.cs`, failing in both directions); budgets in a single `eng/budgets.json`; Global `!important` = 0; custom-media/mixins lightningcss for the four repeated patterns (sr-only ×4, target 44 px ×12, focus ring ×9, reduced movement ×12); scope `overflow-wrap` and `color-scheme` to `.sui-root`; `@layer sui.base, sui.components, sui.overrides`. Solves A11, CSS D10-D12, S7.

**P10. `ISUILocalizer` + `TimeProvider`.** Service with standard pt-BR feature and override by `IStringLocalizer`; all fixed strings and parse messages pass through it; `TimeProvider` injected into DateField with circuit browser offset. It solves C5.

**P11. Table and progress.** `SUITh.SortDirection` → `aria-sort`; `SUITableSortContext`; `Caption`; `aria-busy` on `<table>`; `ActivateOnRowClick` without `role=button`; `Indeterminate` in `SUIProgressLinear`; `@key` per tuple. Solves A1, A7, C2, C6.

**P12. Busy status of buttons without `disabled`.** `aria-busy` + `aria-disabled` + `pointer-events:none`, preserved focus; `InstantFeedback` standard `false` without `IsLoading` on. It solves C9, J4.

---

## 5. Veredito

**Pontos strong.** Bundle 55 KB versus 500 KB to 1,1 MB of competitors; zero dependencies of third-party IU; ES modules per component without global or `innerHTML`; tokens in custom properties with theme change in runtime; rare quality infrastructure in OSS (698 tests bUnit, 110 tests Playwright with Axe in three browsers, visual baselines, byte and Lighthouse budgets, package smoke test in a real consumer, generated and compiled catalog); Trusted Publishing OIDC and actions fixed by SHA; XML docs, symbols and SourceLink.

**Riscos that block adoption as a single production foundation today.**
1. Security by missing construction in two systemic sinks: theme values in `<style>` (I1) and icons like markup in ~15 entry points (I2). Just a consumer route a tenant configuration field there.
2. Static state of process in rail (C1) and untreated exceptions in JS import and Select (J1, C3) knock down circuits in Blazor Server, the way most consumers use it.
3. Accessibility below what the tool suggests: `tr role=button`, contrast disabled and edges, Swallowed Escape, keyboardless tooltip, rail menu with wrong roles.
4. Unrevocable GA release by push tag without revision, with ten consumers in `2.*` receiving in the act and without pre-release channel.
5. No static SSR path and no location: the library only works interactive and only speaks pt-BR.

**Recommendation.**An application Sufficit**nova**should not standardize in the SUI today as a single foundation if it requires data grid, static SSR, multiple languages or auditable accessibility compliance; in these cases MudBlazor (OSS) or Telerik/Syncfusion (commercial) are safer. For interactive internal applications in Blazor Server or WASM, in pt-BR, with forms and navigation as main load, the SUI is adopted** since** the consumer treats `Icon*`, theme and `Href` as reliable data and fixes the version instead of using `2.*`.

**Roadmap to turn production foundation**, in the order in which each step unlocks the following:
1. **P8 first on a day**: protect tags and environment, `contents: read`, delete long key, API baseline with additions, analyzers on csproj, pre-release channel. Without this, every next step reaches consumers without review.
2. **P2 and P3**: type icons and theme. They close the Critical and one of the High Injections and make the CSS fallback derived from the C#, eliminating the claro/escuro divergence and giving contrast tests.
3. **P1**: basic class of component and input. It is the change that converts six copies of each concern into one, corrects the attribute policy (I3), gives `Required`, `Name` and location to all fields, and is P6 prerequisite.
4. **P4 and P5**: overlay manager and rail coordinator. Close Escape, focus, `inert`, tooltip and static event.
5. **P6, P7, P11, P12, P9, P10** then each independent.

With P8, P2, P3, P1, P4 and P5 delivered and the API baseline redone on the new base layer, the architecture note goes up to the 7,5 range to 8 and the security one to 8; at this point, the SUI becomes recommended as a single foundation for interactive Sufficit applications, maintaining the size and budget advantage that no competitor has.

---

## Appendix A. Commands executed and results

```
dotnet build Sufficit.Blazor.UI.slnx -c Release --no-incremental -warnaserror   # 0 avisos, 0 erros
dotnet test tests/Sufficit.Blazor.UI.Tests -c Release                            # 698 aprovados
dotnet test tests/Sufficit.Blazor.UI.BrowserTests -c Release (chromium local)    # 57 aprovados, 52 pulados, 1 falha (baseline visual 1440x5380 vs 1440x5398)
node scripts/build-css.mjs --check                                                # ok; raw 55437, gzip 10212, brotli 8937
npm audit / npm outdated                                                          # 0 vulnerabilidades, nada desatualizado
dotnet list package --vulnerable --include-transitive (src, tests, samples)      # nada
curl api.nuget.org flatcontainer + registration (sufficit.blazor.ui)              # 27 versões, todas listadas
unzip -l sufficit.blazor.ui.2.26.918.1935.nupkg                                   # 63 entradas, 260,9 KB
gh api environments/production, branches/main/protection, rulesets, run list     # sem proteção; maintenance nunca rodou
```

## Appendix B. What Not Verified

- Behaviour in Blazor Hybrid/WebView (consumed by `sufficit-ai-genius`), without running environment here.
- firefox/webkit browser tests (chromium only installed locally; IC covers it).
- State of the static SSR and exact DevExpress prices (document lock fetch).
- Contrast numbers were computed from `SUIPalette.cs`, `SUITheme.cs` and CSS hexadecimals; were not measured in real rendering with anti-aliasing.

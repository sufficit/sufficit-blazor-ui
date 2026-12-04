# Sufficit.Blazor.UI analysis — 07/09/2026

Scope: repository structure, implementation of the main components and services, visual composition, themes, testing and feasibility of a showcase published in GitHub Pages. The reference to GitHub's publication was interpreted as GitHub Pages with GitHub Actions. This work is an analysis: it does not implement or publish the new window.

## Parecer

The base allows you to evolve without rewriting the library. It would keep the Razor Class Library independent, the organization by families and the unique package. The main structural change would be to separate reusable examples from execution hosts, allowing a static WebAssembly display and preserving specific Blazor Server tests.

The implementation is not yet ready to be presented as a complete catalog: there are components without demonstration, an inadequate layout composition and real gaps in themes and forms. Current tests pass, but that does not mean that all states of the components are correct.

Guidance assessment, limited to the paths inspected; is not certification of accessibility or production benchmark:

| Size | Nota / 4 | Main evidence |
| --- | --- | --- |
| Acessibilidade | 2 | existing Axe scenarios pass through; dark success snackbar has 1,74:1 contrast |
| Desempenho | 3 | Budgets pass; searches do not cancel remote work and tables have no way for large volumes |
| Responsividade/composição | 2 | Mobile tests pass; shell demo compresses elements on desktop |
| Temas | 2 | Contract and tokens exist; lacks contrast pairs and isolation between instances |
| Implementation Consistency | 2 | Controlled families and API, but ignored parameters and divergent CSS sources |
| Total | 11/20 | Usable base with significant work before public window |

The mechanical skill impeccable detector returned `[]`. Its absence of findings does not prove the correction of Razor components; the following problems were confirmed by code reading or browser inspection.

## What to preserve

- `src` library, `samples` catalog and separate tests: the main division is already good.
- Families Actions, Forms, Layout, Navigation, DataDisplay, Feedback and Overlays: there is no justification for reorganizing everything.
- Ausência de dependência de framework visual externo.
- `ISUITheme` contract, with palette, typography and layout, configurable by DI and parameter.
- Global minified CSS and isolated styles, with JavaScript modules placed and loaded on demand.
- Public API tests, lifecycle, keyboard, accessibility, subpath, asset sizes and visual regression.
- Documented consumer versioning and migration policy.

## Priority findings

### 1. [P1 — display requirement] The current catalog depends on server

Local: `samples/Sufficit.Blazor.UI.Catalog/Program.cs:14`, `Components/App.razor:20` e `.github/workflows/build.yml`.

The host records `AddInteractiveServerComponents` and renders the routes to `InteractiveServer`. The workflow compiles, tests and publishes the package, but does not contain site deployment in Pages. Copying your `wwwroot` does not produce a functional interactive display.

Recommendation: Create host **Blazor WebAssemblly standalone** with local demonstrative data, reusing the actual components. The published result is static, although components perform interactively in the browser. Configure base path, `_content` assets, isolated CSS and behavior while updating internal URLs. For a project hosted in the default URL of Pages, the prefix will be `/sufficit-blazor-ui/`; own domain may require `/`.

GitHub Actions should compile the CSS, publish the host, validate the static output under this prefix and deliver the artifact to Pages. It is not enough to add `InteractiveWebAssembly` to the current host and copy files, because the server dependency needs to be removed from the published application.

References: [Blazor WebAssembly in GitHub Pages](https://learn.microsoft.com/en-us/aspnet/core/blazor/host-and-deploy/webassembly/github-pages?view=aspnetcore-10.0), [workflows of Pages](https://docs.github.com/en/pages/getting-started-with-github-pages/using-custom-workflows-with-github-pages) publication.

### 2. [P1 — temas/acessibilidade] Dark snackbar with insufficient contrast

Local: `src/styles/sui-components.css:1316` e `samples/Sufficit.Blazor.UI.Catalog/Components/Pages/Home.razor:324`.

Reproduction: Open the catalog, switch to dark theme and click on “Show snackbar”. The computed style is `rgb(255,255,255)` text on `rgb(74,222,128)` background. Calculated Contrast: **1,74:1**. The white is fixed to `--_sn-fg`; the background comes from the token Success, which becomes clear in the dark theme.

Impact: the message becomes difficult to read. Recommendation: Separate texto/acento colors from filled surfaces and add pairs such as Success/OnSuccess, Error/OnError and Warning/OnWarning, or specific superfície/contraste pairs for feedback. Also apply to other components that combine semantic background with fixed white text. Add tests with open snackbar on each theme.

The minimum for normal text is 4,5:1: [WCAG 2.2, 1.4.3](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html) criterion.

### 3. [P1 — forms] Incomplete integration with EditContext

Location: `src/Components/Forms/SUITextField.razor:83` and `:182`; `SUIDateField.razor.cs:19`; other `Forms` fields.

`ValueExpression` is exposed in some fields but not used. The family does not contain integration with `EditContext`, `FieldIdentifier` or `NotifyFieldChanged`. Update `ValueChanged` changes the model, but does not in itself provide modified field tracking and validation during editing. The validation of the model on upload may continue to work; the problem is the integration by field.

In addition, `catch` of `SUITextField.SetValue` encompasses both consumer conversion and callback. An exception of callback is also silently discarded.

Recommendation: Shared field contract with optional EditContext support, validation messages and parsing appropriate to tipo/cultura. Preserve use outside EditForm. Restrict the capture of exceptions to expected conversion failures and do not hide callback errors. Test field change, upload, cleanup, parsing error and failed callbacks.

Reference: [model EditForm/EditContext](https://learn.microsoft.com/en-us/aspnet/core/blazor/forms/binding?view=aspnetcore-10.0).

### 4. [P1 — composition] The layout demo teaches an inadequate composition

Local: `samples/Sufficit.Blazor.UI.Catalog/Components/Pages/Home.razor:241`; `src/styles/sui-components.css:890` e `:998`.

The example puts AppBar, Drawer, Grid, Divider and Stack as direct children of the SUILayout. On the desktop, `.sui-layout` switches to `flex-direction: row`, distributing all side by side. In 1440px viewport, the inspection measured bar with 105px, grid with 205px and stack with 49px; the block occupied 1032px of height. The visual result compresses the texts and leaves a large empty area.

Recommendation: explicitly represent top bar, navegação/conteúdo line and flexible main area. The `.sui-layout__main` class exists, but the example does not use it. Document the correct composition and evaluate `Header`, `Navigation` and `MainContent` slots, or a main content component with preserved compatibility. The demonstration thumbnail needs its own dimensions instead of automatically inheriting entire screen height.

### 5. [P2 — layout] SUIStack ignores Style and does not correctly define Spacing=0

Local: `src/Components/Layout/SUIStack.razor:3`, `:31`, `:45`.

The `Style` parameter exists, but HTML only receives `GapStyle`. `Spacing=0` generates `var(--sui-space-0)`, token absent from foundations and provider. Under standard conditions, the invalid gap may look zero; the contract is still incorrect and may let another gap statement prevail.

Recommendation: combine styles with documented precedence and explicitly generate `gap:0` to zero. This also benefits `SUISection`, which offers `ContentSpacing=0`.

### 6. [P2 — themes] Defaults and derived tokens have no single source

Local: `src/Themes/SUIPalette.cs:11`, `:31`; `src/styles/sui-foundations.css:16`; `src/Themes/SUIThemeProvider.razor`.

The default C# is blue (`#2563eb`), while the CSS without providing amber/orange (`#ee6321`). `PrimarySoft` contains literal blue: changing only `Primary` does not update the soft hue. There are also tokens present only in CSS, such as `--sui-fs-field` and z-index levels, without corresponding properties in the typed contract.

Recommendation: Set a canonical origin of tokens, align defaults and derive PrimarySoft from `var(--sui-color-primary)`. Decide which tokens are customizable by contract and which ones remain internal. Provide complete claros/escuros presets; `IsDark` does not build a dark palette automatically.

### 7. [P2 — future requirement] Simultaneous themes are not isolated

Local: `src/Themes/SUIThemeProvider.razor:128` e `docs/components/REFERENCE-THEMES-PROVIDER.md`.

Each instance publishes CSS in `:root,.sui-root[data-sui-theme]`. Therefore, two instances affect the same roots; The last rule wins. The documentation requires one instance per application, so this is a documented limitation, not a regression.

Impact: prevents reliable side-by-side comparison between brands or light/dark using multiple providers in the same document.

Recommendation: for the first window, a global theme selector; for simultaneous comparison, iframe for example or provider with scope identifier and associated portal hosts. Do not implement comparison simply nesting current providers. claro/escuro/sistema preference and persistence can initially live in the showcase host.

### 8. [P2 — ease of use] The catalog does not cover the entire library or explains the API

Local: `samples/Sufficit.Blazor.UI.Catalog/Components/Pages/Home.razor` e `docs/components`.

68 files of Razor components were found in `src`, excluding `_Imports` and including the provider. Seven components have no demonstration identified in the samples: SUICheckbox, SUIDecisionDialog, SUIPagination, SUIPendingChangesBar, SUIProgressSteps, SUISection and SUIStat. SUIConfirmDialog is indirectly demonstrated via service, so it did not enter this list.

Home concentrates 340 lines and mix showcase, test states and specific data. The current navigation is by family anchors, without individual documentation along with the example.

Recommendation: Record of examples and one page per component, with real name, purpose, parameters, default values, events, copyable code and states. Use this record also for menu, search and coverage check. Separate stress fixtures from the presentation pages. Document recurring compositions: form with actions, list with filters, empty state and confirmation dialog.

### 9. [P2 — maintenance] CSS concentrate and old divergent copies

Local: `src/styles/sui-components.css`, `src/wwwroot/styles` e `scripts/build-css.mjs`.

The main file has 1420 lines. Four `wwwroot/styles` copies differ from sources of the same name: card, components, entry, and foundations. The script generates only `wwwroot/sufficit-ui.css`; Don't sync those copies. The current public entrypoint is consistent and passed validation.

Recommendation: keep a single tree of authorship, divide rules by responsibility and generate the public bundle. Check consumers before removing old assets; if they are still necessary for compatibility, generate them automatically and validate the equivalence in the IC.

The global bundle has 53.625 bytes, 9.922 gzip and 8.659 Brotli. The gzip limit is 10.000 bytes: only 78 bytes remain. This requires caution with new rules, but does not prove slow. Global bundle size is not the total transferred by the app: the isolated CSS and runtime also count.

### 10. [P2 — desempenho/lifecycle] Searches and notifications need more complete cancellation

Local: `src/Components/Forms/SUIAutocomplete.razor.cs:16`, `:191`; `src/Components/Feedback/SUISnackbarHost.razor:25`.

Autocomplete already has debounce and discards old results, but SearchFunc does not receive CancelationToken: a request already initiated continues to consume resources. Snackbar uses `async void`, Task.Run by entry and uncancelled delays in Availability; changes the collection out of action sent to dispatcher.

Recommendation: Add cancelable search overload preserving the existing API. In the notification host, perform dispatcher mutations, cancel tasks by discarding the component and limitar/organizar concurrent messages. Do not assign numerical gains before measuring with real use.

### 11. [P2 — performance] Table needs a documented path to larger volumes

Local: `src/Components/DataDisplay/SUITable.razor:17` e `:28`.

The table does `Any()` and then lists the items, does not use line key and renders all incoming records. This is suitable for small pages, but does not offer identity stability or volume limitation for large lists.

Recommendation: stable key parameter for lines; orient external pagination using SUIPagination; consider paginated provider or optional virtualization when there is measured demand. Preserve the simple table and not turn all uses into a complex grid.

### 12. [P2 — validation] Strong but incomplete coverage in states and contracts

Location: `tests/Sufficit.Blazor.UI.BrowserTests/AccessibilityBrowserTests.cs:196`, `CatalogBrowserTests.Baselines.cs` and component testing.

Axe only blocks serious/critical violations in the exercised states. Baselines compare the current appearance, including the problematic layout composition. Tests of names, lines and strings do not replace behavior tests.

Recommendation: matrix component × state × theme, including visible snackbar, open menus and dialogues, keyboard and errors. Check theme isolation when implemented, Style/Spacing, EditForm integration and actual static output in subpath. In the WASM window, re-evaluate runtime budgets: the limits of the Server catalog do not represent your initial download cost.

## Suggested architecture for the display

Keep `src` as a library. Extract examples for a small demonstration RCL, consumed by two hosts: Server catalog for such contracts and WebAssembly display for static publication. Do not duplicate examples between hosts. This separation is useful here because the library meets different execution modes; It's not a recommendation to divide each family into a package.

The window would have:

1. Introduction with installation, DI configuration and loading of both CSS types.
2. Family navigation and component search.
3. Single page with real preview, variants, states, API and copyable code.
4. Theme area with presets, claro/escuro/sistema, density and edition of permitted tokens; C# configuration export.
5. Ready-to-use compositions of consumers.
6. Documented package version and legacy parameters migration guide.

A pre-generated HTML page would be an alternative to purely visual documentation and lower initial load; WASM's recommendation stems from the need to experience events and behavior of real components. If indexing and first load become central requirements, evaluate pre-generated documentation with interactive demos loaded on demand.

## Recommended execution order

1. Fix snackbar/contraste, field integration and shell composition; include tests of the cases found.
2. Fix Style/Spacing, align tokens and set presets and theme contract.
3. Extract examples and complete coverage; build navigation and pages per component.
4. Create WASM host, measure initial load and validate static artifact at root and subpath.
5. Add post by GitHub Actions/Pages and perform final revision of the display.
6. Evolve cancellation, tables and simultaneous scopes as real use.

For specific interface passes: `$impeccable harden` in states and forms, `$impeccable colorize` in contrast pairs, `$impeccable layout` in catalog composition, `$impeccable adapt` in responsive navigation, and `$impeccable polish` in completion of implementation.

## Validation performed

- `dotnet build Sufficit.Blazor.UI.slnx --configuration Release -warnaserror`: passed without errors or warnings.
- Release component tests: **379 passed**.
- Testes Chromium em Release: **45 passaram**, incluindo as baselines, axe, performance e subpath.
- `npm run check:css`: passed, updated bundle and respected budgets.
- desktop/mobile screenshots inspection, shell computed CSS reading and dark snackbar playback.
- Impeccable detector: no reported occurrence.

Firefox, WebKit, Lighthouse and package validation were not executed in this analysis. There was no measurement of mobile network, load test, external consumer testing or publication. Existing tests exercise the host Server; compatibility of the future WASM catalogue should still be validated.

Temporary artifacts and logs: `/tmp/sufficit-blazor-ui-review`. The library code, tests, workflow and catalog remained unchanged during the analysis.

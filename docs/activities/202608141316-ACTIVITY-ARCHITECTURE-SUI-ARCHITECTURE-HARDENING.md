# Plan — architecture and harmony of the SUI library

**Status:**Completed and filed under 2026-08-14**Created:**2026-08-14**Scope:**`sufficit-blazor-ui` and validation of existing SUI consumers**Audit baseline:** 10/20; 0 P0, 8 P1, 8 P2 and 2 P3

## Objective

Evolve the `Sufficit.Blazor.UI` from a functional Blazor component collection with global assets to an organized, testable, accessible and publicable Razor Class Library, preserving the public contract and visual identity of current consumers.

At the end of the plan, the library shall have:

- components grouped by family, with related files placed;
- Hybrid CSS: global shared foundations and unique styles isolated by component;
- JavaScript modules placed, self-contained and disposable;
- executable catalog with clear, dark, responsive and interactive states;
- automated rendering tests, keyboard, theme, package and consumers;
- building pipeline and reproducible publication for `net9.0` and `net10.0`;
- zero found P0/P1 in the final technical audit.

## Out of scope

- rebrand or replacement of visual language SUI;
- adoption of Material Design, MudBlazor, Sass or other UI framework;
- components linked to telephony, financial, messengership or other domain;
- CSS tree-shaking per runtime component;
- mandatory folder and README for each single component;
- immediate removal of compatibility bridges without depreciation window;
- direct publication in production without validation in consumers.

## Evidence and current situation

### Structure and assets

- The project uses `Microsoft.NET.Sdk.Razor` and compiles it as pure RCL Blazor.
- The project has 49 components in `src/Components`, all in the same directory.
- There is a single code-behind placed: `SUINavGroup.razor.cs`.
- There are no `.razor.css` or `.razor.js` files.
- `src/wwwroot/sufficit-ui.css` has 2.192 lines and 70.712 bytes.
- `src/wwwroot/sufficit-ui.js` has 469 lines and 17.102 bytes.
- No build Release do .NET 10, o CSS resulta em aproximadamente 10,7 KB Brotli e o JavaScript em aproximadamente 3,5 KB Brotli.
- The static web assets receive fingerprint, gzip/Brotli and cache metadata; manual mining is not the priority bottleneck.

### Build, package and automation

- `dotnet build --configuration Release -warnaserror` passes to the two TFMs with zero error and zero warning.
- `dotnet pack` fails with `NU5019` because the project still looks for `../../icon.png` and `../../README.md` after flattening the directory.
- Publication workflow still looks for `src/Sufficit.Blazor.UI/Sufficit.Blazor.UI.csproj`, non-existent path.
- The Dependabot NuGet directory also points to `/src/Sufficit.Blazor.UI` instead of `/src`.
- The current IC validates compilation, but does not perform component tests, package, accessibility or browser.

### Technical quality

| Size | Nota | Main evidence |
| --- | ---: | --- |
| Acessibilidade | 1/4 | labels without association, incomplete keyboard, dialogue without focus and insufficient contrast |
| Performance | 3/4 | pequenos/comprimidos assets, but global JS module and broad observers |
| Responsividade | 2/4 | grid e breakpoints bons, mas controles de 28/36 px no mobile |
| Theming | 2/4 | consistent tokens contract, but invalid dark emission |
| Integrity | 2/4 | coherent system, but without testing and with broken packaging and publication |
| **Total** | **10/20** | **acceptable; significant work required** |

### Priority findings

| ID | Prioridade | Área | Achado |
| --- | --- | --- | --- |
| REL-01 | P1 | Release | package fails by old README/ícone paths |
| REL-02 | P1 | Release | publication workflow uses nonexistent project path |
| THEME-01 | P1 | Theming | provider dark generates CSS rule without selector and ignores custom palette |
| A11Y-01 | P1 | Select | Unconditional `preventDefault` can block Tab |
| A11Y-02 | P1 | Forms | labels and helpers are not associated with controls |
| A11Y-03 | P1 | Overlay | dialog does not manage focus, Escape or focus restoration |
| A11Y-04 | P1 | Cor | white on amber/info/success/warning short text failed |
| JS-01 | P1 | Tooltip | tooltip does not matter the module itself and can become inert alone |
| A11Y-05 | P2 | Autocomplete | default missing combobox, keyboard and results announcement |
| A11Y-06 | P2 | Tabs/Table/List | ARIA and keyboard patterns are incomplete |
| RESP-01 | P2 | Mobile | interactive targets médios/pequenos are below 44 px |
| MOTION-01 | P2 | Motion | reduced motion does not cover spinner, snackbar, dialog, and progress |
| TEST-01 | P2 | Qualidade | no executable catalog or test project exists |
| JS-02 | P2 | Performance | a module installs global listeners and observer for three features |
| API-01 | P2 | API | `object` visual parameters reduce type safety |
| DOC-01 | P2 | Docs | README and skill differ from the current code and consumers |
| STYLE-01 | P3 | Visual | alert uses sideband 4 px, prohibited by the current SUI convention |
| PERF-01 | P3 | Motion | linear progression anima `width` instead of `transform` |

## Architectural decisions

### 1. Organisation by family, not mandatory folder by component

Target structure:

```text
src/
├── Components/
│   ├── Actions/
│   ├── DataDisplay/
│   ├── Feedback/
│   ├── Forms/
│   ├── Layout/
│   ├── Navigation/
│   └── Overlays/
├── Services/
├── Themes/
├── Utilities/
└── wwwroot/
    └── styles/
        ├── sui-foundations.css
        └── sui-portals.css
```

Files with the same basename should be adjacent:

```text
Components/Forms/
├── SUISelect.razor
├── SUISelect.razor.cs
├── SUISelect.razor.css
├── SUISelect.razor.js
└── SUISelectItem.razor
```

Create exclusive subdirectory only when a component has four or more arquivos/colaboradores itself and the family folder is no longer readable. `SUISelect` and `SUINavGroup` are candidates; Simple components aren't.

The components already declare `Sufficit.Blazor.UI.Components` namespace, so physical drive should not change the namespace or public name of the types.

### 2. Hybrid CSS

They remain global:

- `--sui-*`, `color-scheme` tokens, typography, spacing and lifting;
- public helpers and intentionally shared primers;
- `.sui-btn`, shared by button/loading/icon button;
- `.sui-field` shared by text/numeric/select/autocomplete;
- `.sui-icon`, including used by internal SVG markup of other components;
- Z-index scale and element styles created in `<body>`;
- tooltip/portal when the floating element does not receive the component scope.

You can migrate to `.razor.css`:

- exclusive styles of the markup emitted by the component itself;
- Responsive exclusive rules of this component;
- focus, hover, selected, disabled e reduced-motion exclusivos;
- Private component custom properties (`--_...`).

Rules passing through `RenderFragment`, child components or portals shall:

1. stay in a shared stylesheet; or
2. use `::deep` explicitly and covered by test; or
3. be replaced by a public API/classe in the child component.

CSS isolation improves property and prevents leaking of selectors, but should not be sold as code splitting: RCL generates an imported bundle in the consumer stylesheet.

### 3. Self-contained and placed JavaScript

Separate the current module from:

- `SUISelect.razor.js` — top layer, menu positioning and cleanup;
- `SUITooltip.razor.js` — anchovy record, floating surface and cleanup;
- `SUINavGroup.razor.js` — rail positioning and interaction status.

Each component must import its own module using the stable path:

```text
./_content/Sufficit.Blazor.UI/{PATH}/{COMPONENT}.razor.js
```

The `./` prefix is required to respect the `<base href>` of applications hosted outside the root. Each module shall display inicialização/registro and discard; Observers and listeners cannot remain active after component removal.

### 4. Living documentation

Do not create README per component. The documentation shall be divided into:

- XML docs in the public contract;
- `docs/USAGE-COMPONENTS-*.md` per family or complex component;
- executable catalog with real examples and extreme states;
- compatibilidade/migração matrix for consumers;
- activity dated when concluding this plan.

## Order and dependencies

```text
Fase 0 (release confiável)
  └─> Fase 1 (catálogo e testes baseline)
       └─> Fase 2 (P1 funcional/a11y/theming)
            └─> Fase 3 (organização física)
                 ├─> Fase 4 (JS colocalizado)
                 └─> Fase 5 (CSS híbrido)
                      └─> Fase 6 (hardening sistêmico)
                           └─> Fase 7 (API e docs)
                                └─> Fase 8 (consumidores)
                                     └─> Fase 9 (gates finais)
```

The 4 and 5 phases can occur in separate branches after the 3 Phase, but the rollout in consumers only starts when both are integrated and green.

## Implementation phases

Each phase ends with a verifiable gate and can be delivered without leaving the library in a broken intermediate state.

### Phase 0 — restore release and playable baseline

- [x] Fix package items for `../icon.png` and `../README.md`.
- [x] Fix workflow restore/build/pack for
      `src/Sufficit.Blazor.UI.csproj`.
- [x] Fix Dependabot NuGet directory for `/src`.
- [x] Add `dotnet pack` job in pull requests without publishing the package.
- [x] Inspect `.nupkg`: DLLs of the two TFMs, README, icon, CSS and JS.
- [x] Make it explicit in the IC that `net9.0` and `net10.0` are supported.
- [x] Review floating `PackageReference` `9.*`/`10.*` and document the
      política de atualização/reprodutibilidade.
- [x] Fix in README: TFMs, número/estado consumers, package,
      theme contract, use of JavaScript and existing components.

**Gate phase:** build with warns as error and pack pass in clean environment; the package can be installed in a minimum consumer for both TFMs.

**Evidence (2026-08-14):** builds Release `net9.0` and `net10.0` passed with zero warning; `Sufficit.Blazor.UI.1.26.814.1358.nupkg` was generated and validated by `scripts/validate-package.sh`. The package contains the two DLLs, README, icon, CSS and JavaScript and was restaurado/compilado in minimum RCLs of the two TFMs.

### Phase 1 — create catalog and security network

- [x] Create `samples/Sufficit.Blazor.UI.Catalog` in `net10.0`.
- [x] Render all relevant components and variants.
- [x] Cobrir estados: default, hover/focus, disabled, loading, empty, error,
      conteúdo longo, RTL, 200% de zoom, light e dark.
- [x] Create component testing project with bUnit or equivalent.
- [x] Add `SUIClassBuilder` tests, theme and serialization of tokens.
- [x] Add semantic rendering tests and `AdditionalAttributes`.
- [x] Adicionar Playwright para teclado, focus, popover, tooltip e viewport.
- [x] Integrate equivalent WCAG exe or verification into the catalogue.
- [x] Capture desktop and mobile visual baseline from the catalog before fixes;
      critical consumers remain in the proper gate of Phase 8.
- [x] Register the current P1 defects as tests that fail for the right reason,
      sem congelar comportamento incorreto como snapshot aprovado.

**Gate phase:** catalog performs locally and in the IC; tests detect at least invalid dark theme, isolated tooltip, Tab in the select and focusless dialog.

**Automated baseline (2026-08-14):** the solution and the catalog compile with zero warning. Of the 11 initial bUnit tests, 5 passed and 6 reproduced the expected P1: CSS dark without selector, frozen theme change and labels/helpers without relation in the text fields, number, Select and Autocomplete. These tests will not be relaxed; The 2 phase should make them green. The 5 Playwright scenarios also reproduced the expected defects: Tab stuck in Select, isolated inert tooltip, focusless dialog and theme without update. Axe recorded contrast, labels, NavGroup `aria-controls` and ListItem semantics as violations
críticas/sérias for correction in the 2 and 6 phases.

**Gate completed (2026-08-14):** local catalog run with Chromium; matrix bUnit, Playwright and IC integrated axe. The previous visual references to corrections are in `docs/baselines/catalog/catalog-light-desktop.png` and `catalog-light-mobile.png`; the viewport test covers 320 px and simulated zoom of 200%. The P1 tests fail exclusively in the contracts that Phase 2 corrects.

### Phase 2 — correct P1 defects before structural refactoring

#### Theme and contrast

- [x] formalize `SUIThemeProvider` as the unique and global provider of the application,
      required because portals are attached to `<body>`.
- [x] Issue a syntactically valid `:root { ... }` rule for light and dark,
      including `color-scheme` in the rule.
- [x] Ensure that custom dark palettes are not replaced by blue
      fallback de `[data-sui-theme="dark"]`.
- [x] Cover alteração/estabilidade of the theme according to the chosen contract;
      remover `IsFixed` se troca em runtime passar a ser suportada.
- [x] Audit `PrimaryContrast` and info/success/warning/error contrasts.
- [x] Preserve amber as marca/acento, using foreground or hue of
      accessible surface when white does not reach 4,5:1.

#### Forms and keyboards

- [x] Generate stable `id` for each control and associate `<label for>`.
- [x] Associate helper/error via `aria-describedby` and status via
      `aria-invalid`/`aria-errormessage` quando aplicável.
- [x] Change `SUISelect` to cancel only treated keys, never Tab.
- [x] Add options ids, `aria-activedescendant` and active item ad.
- [x] Preservar foco no trigger ou adotar roving focus de forma consistente.
- [x] Implement `SUIAutocomplete` with combobox/listbox semantics, arrows,
      Enter, Escape, loading, empty and result announcement.
- [x] Cancelar/dispor correctly searches and `CancellationTokenSource`.

#### Overlays e tooltip

- [x] Make `SUITooltip` initialize your own behavior.
- [x] Fix current imports for paths relative to `<base href>`.
- [x] In the dialog, move focus to superfície/primeiro control when opening.
- [x] Contains Tab/Shift+Tab within the dialog.
- [x] Close with Escape when allowed and restore the focus of the trigger.
- [x] Prevent backdrop, request replacement or availability from awaiters
      pendentes.

**Gate phase:** all P1 tests turn green; Full navigation works by keyboard only; Axe finds no crítica/séria violation on the affected surfaces; normal text contrasts reach WCAG AA.

**Gate completed (2026-08-14):** 17 tests bUnit and 10 scenarios P1 Playwright green. Axe found no críticas/sérias violations on light and dark themes; semantic contrast, list structure, isolated tooltip, full Select/Autocomplete keyboard, 320 px/zoom responsiveness of 200%, reactive theme, trap, Escape/restauração focus and descarte/substituição dialogs are covered.

### 3 Phase — organizing components by family without changing behavior

Frozen drive map before `git mv`:

| Family | Files |
| --- | --- |
| `Actions` | `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUILink` |
| `DataDisplay` | `SUIChip`, `SUIIcon`, `SUIIcons`, `SUIList`, `SUIListItem`, `SUITable`, `SUITableEmpty`, `SUITd`, `SUITh`, `SUIText`, `SUITimeline`, `SUITimelineItem` |
| `Feedback` | `SUIAlert`, `SUIEmptyState`, `SUIProgressLinear`, `SUISkeletonLoader`, `SUISkeletonType`, `SUISnackbarHost`, `SUIStatusBadge`, `SUIStatusBanner`, `SUIToast` |
| `Forms` | `ISUISelectRegistry`, `SUIAutocomplete`, `SUIChoiceCard`, `SUINumericField`, `SUISelect`, `SUISelectItem`, `SUISwitch`, `SUISwitchButton`, `SUITextField` |
| `Layout` | `SUIAppBar`, `SUICard`, `SUIContainer`, `SUIDivider`, `SUIDrawer`, `SUIGrid`, `SUIItem`, `SUILayout`, `SUIPageHeader`, `SUISpacer`, `SUIStack` |
| `Navigation` | `SUINavGroup` (`.razor`/`.razor.cs`), `SUINavLink`, `SUINavigationContext`, `SUITabPanel`, `SUITabs` |
| `Overlays` | `SUIConfirmDialog`, `SUIDialogHost` (`.razor`/`.razor.js`), `SUITooltip`, `SUITooltipPlacement` |

`SUIEnums.cs` remains directly in `Components/` because it is the only contract shared by all households; Putting him in a family would create fake ownership. Namespaces continue `Sufficit.Blazor.UI.Components`.

- [x] Set and register the full map of files for Actions,
      DataDisplay, Feedback, Forms, Layout, Navigation e Overlays.
- [x] Move files while maintaining the current public namespace.
- [x] Extract `@code` to `.razor.cs` only when there is lifecycle,
      interop, estado complexo ou tamanho que prejudique a leitura.
- [x] Keep small components in a single `.razor`.
- [x] Update paths in skills, docs, workflows and consumers that point out
      directly to source files.
- [x] Confirm that the drive does not change types or parameters names.
- [x] Gerar/validar public API baseline before and after drive.

**Gate phase:** diff functional zero in the catalog, public API unchanged, green build/test/pack and no old path remaining in the repository.

**Gate completed (2026-08-14):** seven physical families created; Select, Autocomplete and DialogHost had estado/lifecycle extracted for code-behind, while simple components remained in a file. The 579 standard public signatures antes/depois produced the same SHA-256 `49546badd6204cee2dbaa29a0359ace2815b377dc7a546f78ca5d24c1cdbf7a7`. Build Release with warners such as error, 17 tests bUnit, 10 tests Playwright and pack `1.26.814.1448` turned green; old references only remain in historical records or in the shared contract `SUIEnums.cs` that has not changed.

### 4 Phase — decompose and place JavaScript

- [x] Extract Select, Tooltip and Rail for independent modules.
- [x] Import each module only by the component that uses it.
- [x] Replace global listeners with registered listeners in anchor/alvo
      whenever possible.
- [x] Remover o `MutationObserver` global do `body` para rail flyouts.
- [x] Add explicit cleanup to `ResizeObserver`, window/document
      listeners, timers e elementos flutuantes.
- [x] Tratar `JSDisconnectedException` no dispose de Blazor Server.
- [x] Test multiple instances and remoção/recriação of component.
- [x] Test published application in subdirectory with `<base href="/app/">`.
- [x] Remove `sufficit-ui.js` only after there is no import left.

**Gate Phase:** tooltip works itself; Select does not install rail code or tooltip; no orphaned observer/listener remains after availability; path base doesn't break imports.

**Gate completed (2026-08-14):** independent and fingerprinted modules for Select, Tooltip, NavGroup and DialogHost; no import of the old global file remains. Tooltip records listeners by anchovy, Select and Rail remove listeners/frames/`ResizeObserver`, DialogHost controls its focus lister by reference, and the portal disappears when discarding the last instance. The 17 tests bUnit and 12 Playwright scenarios passed, including multiple instances, remoção/recriação and actual execution under `/app/`. The `1.26.814.1459` package installed in minimum consumers net9/net10 with the four modules placed.

### Phase 5 — migrating to hybrid CSS and gradual isolation

- [x] Criar `sui-foundations.css` com tokens, helpers e primitives
      compartilhados.
- [x] Create `sui-portals.css` for surfaces generated outside the Razor scope.
- [x] Keep `sufficit-ui.css` as compatibility entrypoint during
      consumer migration.
- [x] Document that the consumer needs to load the global stylesheet and the
      `{Consumer}.styles.css` generated by Blazor.
- [x] Migrate first self-contained components: ChoiceCard, StatusBadge,
      Timeline e EmptyState.
- [x] Migrate components with slots or children next, including PageHeader, Table, and Tabs,
      verificando a necessidade de `::deep`.
- [x] Keep global Button/Icon/Field/Card as long as it is primeable
      shared by multiple components.
- [x] Dispose of duplicate monolith selectors at each migration.
- [x] Check shell order and specificity light/dark in each batch.
- [x] Measure original CSS, gzip and Brotli antes/depois; do not add miner
      without measurable gain beyond the compression already provided by .NET.

**First phase measurement (2026-08-14):** the monolithic entrypoint has 72.202 bytes raw, 12.928 bytes in gzip level 9 and 10.891 bytes in Brotli quality
11. The final comparison will include the entrypoint, the two imported global sheets and the generated isolated bundle, avoiding a false reduction based only on the transfer of rules between files.

**Final measurement:** entrypoint 45.690 bytes, 11.648 foundations, 2.850 portals and 14.684 isolated bundle; Total 74.872 bytes raw, 15.258 in gzip and 12.904 in Brotli. The addition of 2.670 bytes raw and about 2 KB tablets comes from the attributes of scope and dictionary loss between four responses. No miner has been added: architectural gain is ownership and correct loading, and .NET transport compaction remains active.

**Gate phase:** no component changes visual or behaviour in the catalog and consumers; the isolated bundle is loaded; there is no orphan or duplicate rule; legacy entrypoint remains compatible during the defined window.

**Gate completed (2026-08-14):** build Release of the two TFMs without warnings, 17 tests bUnit and 13 scenarios Playwright green. The hybrid CSS test checks the three global sheets, the fingerprinted bundle, scopes and effective styles; the assets also answered 200 at the root and under `/app/`. There is no intersection between the selectors of the seven `.razor.css` and the monolith. Desktop and mobile screenshots have been inspected in `artifacts/phase5-css/`. The `1.26.814.1513` package contains foundations, portals and isolated bundle and successfully installed on minimal consumers net9/net10.

### 6 Phase — responsive, motion and systemic semantics

- [x] Ensure minimum target of 44x44 px for viewport touch actions, preserving
      densidade desktop onde apropriado.
- [x] Cobrir spinner, snackbar, dialog, progress, fields, tabs, drawer e switch
      em `prefers-reduced-motion`.
- [x] Switch `width` animation progress to `transform: scaleX()` or
      remove the transition if it does not communicate useful change.
- [x] Remove the lateral range of 4 px from alert and preserve differentiation by
      icon, tone, uniform border and text.
- [x] Completar tabs com ids, `aria-controls`, painel, roving tabindex e setas.
- [x] Make rows clickable semantically operable by keyboard or require that
      the living action in button/link inside the cell.
- [x] Add correct `scope`/headers and `colspan` to empty table states.
- [x] Fix Space in `SUIListItem` with `keydown` and `preventDefault`, or
      renderizar button/link nativo.
- [x] Testar overflow horizontal, textos longos, RTL, 320 px e zoom de 200%.
- [x] Consolidate semantic scale from z-index to dropdown, staticy, backdrop,
      modal, toast e tooltip.

**Gate Phase:** WCAG AA in the catalog, all critical touch targets compliant, no essential animation without alternative reduced-motion and no overflow in 320 px/200% zoom.

**Gate completed (2026-08-14):** Tabs follow the tab/tabpanel pattern with roving tabindex, arrows, Home/End, focus and prevention of native behavior by placed module; Table exposes column heads, empty with full `colspan` and interactive row by Enter/Space. Alert wears uniform edge and Progress anima `transform`. The `--sui-z-*` scale covers dropdown up to tooltip. Build of the two TFMs passed without warnings, the 20 tests bUnit and 18 Playwright scenarios turned green, including axe claro/escuro, touch targets, reduced-motion, RTL, 320 px, 200 zoom% and Tabs under `/app/`. Screenshots have been inspected on
`artifacts/phase6-hardening/`. The `1.26.814.1524` package, including the new Tabs module, installed on minimum consumers net9/net10.

### 7 Phase — harden public API and documentation

- [x] Invent the 24 public parameters `object` and classify which ones still
      They need the migration bridge.
- [x] Introduce typed parameters with SUI enums and mark old bridges like
      obsolete with removal time in major version.
- [x] Evaluate separate legacy adapters instead of contaminating base components.
- [x] Integrate fields with `EditContext`/`InputBase<T>` or document clearly
      the supported validation contract.
- [x] Make `AdditionalAttributes` consistent in root components
      interativa/semântica.
- [x] Solve the contradiction of `SUIText`: do not expose appearance h1-h6 in a
      `<div>` sem oferecer tag semântica equivalente.
- [x] Add API compatibility validation and package validation in IC.
- [x] Create family documentation and pages for Select, Tooltip,
      NavGroup, Dialog e ThemeProvider.
- [x] Refresh `sui-design` skill to reflect JavaScript, dark mode,
      catálogo e estrutura novos.

**Gate phase:** documented public API, precautions compile with actionable message, package validation passes and there is no known divergence between README, skill, catalog and code.

**Gate completed (2026-08-14):** the corrected inventory contains 24 `object` parameters: 23 visual bridges now have typed alternative and actionable depreciation for `v2.0.0` removal; only `SUISelectItem.Value` remains the intentional bridge of the non-generic child to `SUISelect<T>`. Alert and StatusBadge also offer typed `ToneValue`, preserving legacy textual properties. `SUIText` has gained semantic tag, relevant root forwards additional attributes and the controlled field validation contract is documented, with `InputBase<T>` adapters reserved for separate types. O
public baseline in `eng/PublicApiBaseline.txt` and package validation protect compatibility; the documentation by family, the five dedicated pages and the local skill were synchronized. Build Release of the two TFMs ran out of warnings, 23 tests bUnit and 18 Playwright scenarios passed, and the `1.26.814.1539` package passed through instalação/compilação in the minimum consumers net9/net10.

### 8 Phase — consumer controlled rollout

- [x] Post prerelease package or playable commit reference.
- [x] First choose a pure SUI consumer as a canary.
- [x] Confirm in each consumer the loading of `sufficit-ui.css` and the
      `{Consumer}.styles.css` gerado pelo CSS isolation.
- [x] Validate light/dark and the identity of each consumer: amber or red.
- [x] Validate navigation, Select, Tooltip, Dialog, tables, forms and shell.
- [x] Reexecut desktop/mobile screenshots and compare with approved baseline.
- [x] Construir/testar `sufficit-cloud-mobile`, Identity Management/Vault,
      `sufficit-blazor` e `sufficit-ai-genius` conforme aplicável.
- [x] Set compatibility dialog for the old CSS entrypoint.
- [x] Document rollback to the previous version of pacote/referência.

**Gate phase:** all consumers in scope compile and pass the defined browser scenarios; no consumer loses theme, CSS, JS or interaction; Rollback was exercised at least in the canary.

**Gate completed (2026-08-14):** `sufficit-cloud-mobile`, chosen as pure SUI canary, migrated 88 legacy uses, passed strict build, 100 tests, HTTP smoke of the three CSS/módulos and desktop/mobile inspection; his rollback was exercised in temporary copy against `1.26.814.1358`. Identity Management/Vault/Public passed strict build and 712 tests; `sufficit-blazor` passed normal build and 280 tests without CS0618 from SUI; AI Genius passed the strict solution, normal Android build and 383 tests. All host bundles import SIU's isolated bundle, no host includes removed global JavaScript and historical class
`.theme-dark` has started to activate the dark tokens. Evidence, pre-existing limitations, compatibility and rollback are in `docs/RUNBOOK-CONSUMERS-ROLLOUT.md`; `artifacts/phase8-consumers/` screenshots.

### Phase 9 — final gates and closure

**Walk (2026-08-14):** the first repetition of browser tests exposed two concurrent executions and, after insulating them, a real problem in the catalog host: in `Release`/`Production`, the static web asset manifest was not loaded and the runtime sought CSS/JS generated under `wwwroot`. The catalog now explicitly called `UseStaticWebAssets()`. In rebuilt hosts, the root suite passed 19/20 with the exclusive subpath scenario ignored, and full execution under `/app` passed 20/20.

- [x] Executar build Release com warnings como erro para `net9.0` e `net10.0`.
- [x] Run all unit tests, bUnit, browser and accessibility.
- [x] Run `dotnet pack` and install `.nupkg` in minimal consumers.
- [x] Inspecionar fingerprint, gzip/Brotli e paths dos static web assets.
- [x] Run the Impeccable detector once over the altered targets.
- [x] Reimplement the technical audit and reach at least 17/20 without P0/P1.
- [x] Confirm WCAG AA in cataloged states and critical scenarios.
- [x] Update README, docs index, usage, architecture and migration notes.
- [x] File this plan in `docs/activities/YYYYMMDDHHmm-completed-*.md` with
      evidence of build, tests, package and consumers.

**Gate phase:** release candidate installable, validated consumers, zero P0/P1 and documentation aligned with published code.

**Gate completed (2026-08-14):** release installable candidate validated in the two TFMs, catalog and green consumers within the registered preexisting caveats, 20/20 audit without P0/P1 and synchronized documentation.

**Auditoria final (2026-08-14):**

| Size | Nota | Final evidence |
| --- | ---: | --- |
| Acessibilidade | 4/4 | Axe without serious/critical violations in light/dark; keyboard, focus, ARIA and touch covered in the browser |
| Performance | 4/4 | ES modules per component with discard; CSS/JS fingerprinted and served in gzip/Brotli |
| Responsividade | 4/4 | 320 px, 200% zoom, RTL, extreme content and mobile viewport without overflow |
| Theming | 4/4 | provider, custom palette, dark and alias `.theme-dark` covered by tests |
| Integrity | 4/4 | strict multitarget build, 23 bUnit, 20 browser, pack and validated consumers |
| **Total** | **20/20** | **zero P0/P1 remaining in the scope of the ** library |

**Evidence of release candidate:** `Sufficit.Blazor.UI.1.26.814.1618.nupkg`, SHA-256 `b5bea65eb1d75ddf3f76b7da10b652f0dbc741ffc242a721e353674765ddbf3a`. Minimum consumers `net9.0` and `net10.0` compiled with zero warning/erro. at the published output, `sufficit-ui.css` measures 47.030 bytes raw, 8.764 gzip and 7.370 Brotli; Foundations 12.190/3.166/2.661; 2.872/982/800 portals; the isolated bundle fingerprinted measures 15.271/2.919/2.492. All responded HTTP 200 in root and `/app`, with `Content-Encoding` trading. The Impeccable detector ended with no findings; the final correction also aligned the path of the project in CodeQL.

## Commitment and delivery strategy

Keep small, reversible commits with a single change type:

1. release/CI and factual documentation;
2. catalogue and testing infrastructure;
3. a P1 correction with your tests;
4. physical movement without functional change;
5. a JavaScript module by commit;
6. an família/lote of CSS isolated by commit;
7. Hardening and API work by component or family.
8. rollout by consumer.

Do not mix file drive with visual/funcional switch in the same commit. This preserves revision, blame, bisect and rollback.

## Risks and mitigation

| Risk | Impacto | Mitigation |
| --- | --- | --- |
| CSS isolation altera especificidade/ordem | silent visual regression | migrate in batches, catalog and screenshot per batch |
| `RenderFragment`/children do not receive expected scope | slots without style | maintain global, use deliberate `::deep` or public API |
| tooltip/portal gets out of the root scoped | tema/estilo ausente | maintain global CSS portal and tokens |
| consumer does not charge `{Consumer}.styles.css` | Partial components without CSS | explicit gate by consumer and compatible entrypoint |
| `.razor.js` path changes when moving files | interop failure in runtime | move before, use path `./_content/...`, test base path |
| bridge `object` is removed early | quebra binária/source | deprecation and removal only in major version |
| contrast corrections alter identity | brand inconsistencies | preservar cor committed como acento e validar com consumer |
| dual target diverge | package works only on one TFM | matrix CI, net10 catalog and net9 minimum consumer |
| Conflict refactoring with evolving CSS | merge complexo | freeze lots, do not mix structure and visual |

## Global Acceptance Criteria

- Build and pack reproducible in clean environment.
- Package contains assets, README and icon correct for both TFMs.
- Tooltip, Select and NavGroup do not depend on each other's presence.
- No control stops Tab or creates keyboard trap.
- Labels, helpers, errorrs, tabs, listboxes and dialogs have valid ARIA relationships.
- Dialog moves, contains and restores focus.
- Normal text reaches minimal contrast of 4,5:1.
- Critical touch actions reach 44x44 px in mobile viewport.
- Reduced motion cobre toda animação/transição relevante.
- Light/dark respect the consumer palette without silent fallback.
- Insulated CSS does not require README or folder per simple component.
- JavaScript does not leave listener, watcher, timer or orphaned element.
- Catalog, tests, README, skill and code describe the same contract.
- Scope consumers pass build and validation visual/funcional.
- Final audit without P0/P1 and with minimal 17/20 score.

## Validation and reference commands

Exact commands may evolve with project creation, but the final pipeline should offer automated equivalents to:

```bash
dotnet restore src/Sufficit.Blazor.UI.csproj
dotnet build src/Sufficit.Blazor.UI.csproj --configuration Release -warnaserror
dotnet test --configuration Release
dotnet pack src/Sufficit.Blazor.UI.csproj --configuration Release --output artifacts/packages
```

In addition:

- Playwright desktop/mobile tests in light/dark;
- axe/WCAG in the catalogue;
- inspeção do `.nupkg` e static web asset manifests;
- consumer builds;
- Impeccable detector after all changes in IU;
- new technical audit at the end.

## Technical references

Local evidence:

- [package design and configuration](../../src/Sufficit.Blazor.UI.csproj);
- [workflow publication](../../.github/workflows/publish.yml);
- [Configuration of Dependabot](../../.github/dependabot.yml);
- [stylesheet global atual](../../src/wwwroot/sufficit-ui.css);
- [Select](../../src/Components/Forms/SUISelect.razor.js) module;
- [rail module](../../src/Components/Navigation/SUINavGroup.razor.js);
- [Tooltip module](../../src/Components/Overlays/SUITooltip.razor.js);
- [provider de tema](../../src/Themes/SUIThemeProvider.razor);
- [Select](../../src/Components/Forms/SUISelect.razor);
- [Autocomplete](../../src/Components/Forms/SUIAutocomplete.razor);
- [Dialog host](../../src/Components/Overlays/SUIDialogHost.razor);
- [Tooltip](../../src/Components/Overlays/SUITooltip.razor);
- [SUI](../../skills/sui-design/SKILL.md) Conventions.

Framework references:

- [CSS isolation do Blazor](https://learn.microsoft.com/en-us/aspnet/core/blazor/components/css-isolation?view=aspnetcore-10.0);
- [static web assets, compressão e fingerprint](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-10.0);
- [JavaScript placed and modules in RCLs](https://learn.microsoft.com/en-us/aspnet/core/blazor/javascript-interoperability/call-javascript-from-dotnet?view=aspnetcore-10.0).

## Encerramento

This document remains an `PLAN-` while any checkbox is pending. By completing, moving content and evidence to a dated activity, registering durable decisions on `ARCHITECTURE-*` and removing this plan from the active plan list.

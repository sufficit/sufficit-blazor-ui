# Plan — next stage of SUI engineering

**Status:**Finished**Created:**2026-08-14**Scope:**`sufficit-blazor-ui`, its internal skill and the consumer still pending**Objective:** transform the results of architectural matching into repeatable release, form, distribution, compatibility and adoption contracts.

## Background and decisions

The previous matching completed the separation by families, the hybrid CSS, the JavaScript modules placed, the catalog and accessibility tests. This step does not remake that architecture; closes operational risks and makes practices that today depend on documentation or skill guidance verifiable part of the library.

Decisions of this implementation:

- maintain components grouped by family; do not create a folder or README for each component without real need;
- maintain modular authorial CSS and CSS isolation; do not introduce Sass;
- preserve binária/source compatibility in the v1 series;
- Concentrate `InputBase<T>` removals and adapters on an explicitly planned v2;
- maintain `sufficit-ui.css` as a stable public entrypoint;
- publish only SemVer versions from tag and only after all mandatory gates;
- maintain the independent infrastructure design skill of a consumer.

## Fases e gates

| Fase | Entrega | Gate | Estado |
| --- | --- | --- | --- |
| 0 | Active plan and registered baseline | scope and revisable decisions | **Completed** |
| 1 | Deterministic release | tag SemVer; build, testes, browser e pacote verdes antes do push NuGet | **Completed** |
| 2 | Official form layout | Primitive SUI, catalog, bUnit, Playwright, docs and skill aligned | **Completed** |
| 3 | Qualidade visual/browser | baseline comparison, Chromium/Firefox/WebKit and forced-colors | **Completed** |
| 4 | Executable Package Smoke | `.nupkg` installed app responds in `/` and under `PathBase` | **Completed** |
| 5 | CSS Distribution | entrypoint sem `@import` em runtime, minificado e com budget | **Completed** |
| 6 | Contrato v2 e TFMs | net9/net10 documented break, migration and calendar scope | **Completed** |
| 7 | Skill decoupled | validated skill design; runbook operating moved to the correct owner | **Completed** |
| 8 | Last consumer | `Sufficit.Identity.UI` avaliado/migrado with own gates | **Completed** |
| 9 | Fechamento | solution, package, browsers and green consumers; archived plan | **Completed** |

## Detailed implementation

### Phase 1 — version and publication

- [x] remove clock-based versioning;
- [x] derive the published version of `vMAJOR.MINOR.PATCH[-prerelease]` tags;
- [x] produce IC package with local deterministic and non-publicable version;
- [x] make the NuGet job depend on multitarget build, bUnit, browser/axe and package validation;
- [x] prevent automatic publication by mere `push` in `main`;
- [x] register release and changelog policy.

### Phase 2 — forms

- [x] create official responsive grid primer with built-in `data-sui-align-row`;
- [x] ensure `min-width: 0`, top alignment, equivalent label reserve and mobile stacking;
- [x] migrate the catalog to consume the primer by removing the local correction;
- [x] add bUnit contracts and geometric Playwright;
- [x] update documentation and the `sui-design` skill.

### Phase 3 — visual and browsers

- [x] compare screenshots with versioned baselines and explicit tolerance;
- [x] execute the functional contracts in Chromium, Firefox and WebKit;
- [x] cover light/dark, desktop/mobile and `forced-colors: active`;
- [x] maintain fault artifacts for diagnosis.

### Phase 4 — package installed

- [x] create net9/net10 temporary Blazor Web Apps from `.nupkg`;
- [x] render at least one SUI component;
- [x] start hosts and check marketup, global CSS, CSS isolation and modules;
- [x] repeat under `PathBase` without killing processes by textual default.

### Phase 5 — distributed CSS

- [x] preserve separate source files;
- [x] resolve imports on build/pack and deliver a single global entrypoint;
- [x] minify only the distributed artifact;
- [x] aplicar budget de bytes bruto/gzip/Brotli no CI;
- [x] keep sourcemap or clear diagnostic path when supported.

### Fase 6 — v2 e frameworks

- [x] inventory obsolete bridges and produce migration checklist/codemod;
- [x] specify optional `InputBase<T>` adapters without changing controlled fields;
- [x] set the date of withdrawal of `net9.0`, the support of which ends in 2026-11-10;
- [x] validate the decision against the actual consumer matrix.

### Fase 7 — skill interna

- [x] maintain in `sui-design` only reusable frontend rules Blazor/SUI;
- [x] move runbook `eveo-apps` to repositório/skill operating owner;
- [x] eliminate the consumer-specific topology of the distribution of this skill;
- [x] validate metadata, references and alignment script.

### Fase 8 — consumer pendente

- [x] reassess `Sufficit.Identity.UI` and its framework/tema limits;
- [x] migrate only if there is no blocking product decision;
- [x] executar build, testes e smoke de assets do consumer;
- [x] update the [adoption record of SUI](202612040352-ACTIVITY-CONSUMERS-CONSUMER-MIGRATION.md) components with real evidence.

## Evidence and Diary

### 2026-08-14 — baseline

- branch `main`, commit `c5e302e`;
- worktree clean before this implementation;
- current global entrypoint: 47.030 bytes and 1.433 lines, with two `@import`;
- seven isolated CSS sheets: 13.541 bytes of source;
- Current screenshots are captured but not yet compared to baseline;
- Current CI browser installs Chromium only;
- validation of the current `.nupkg` compiles RCLs, not an executable application;
- current publication occurs in independent workflow every `push` in `main`;
- single consumer registered as pending: public `Sufficit.Identity.UI`.

### 2026-08-14 — 1 phase completed

- `Version` local fixed at `0.0.0-local`; assembly identity v1 stable;
- `vMAJOR.MINOR.PATCH[-prerelease]` tag is the only source of publicable version;
- separate workflow publishing all `push` in `main` has been removed;
- job NuGet now depends on `pack`, bUnit and browser/axe and revalidates the exact artifact before push;
- `CHANGELOG.md` and `docs/RUNBOOK-RELEASE-PACKAGE-PUBLICATION.md` added;
- YAML parseado and `1.27.0-test.1` package validated in net9 and net10 minimum consumers, with zero warns and zero errors.

### 2026-08-14 — 2 phase completed

- `SUIFormGrid` added with 1–4 columns, tokenized spacing, 1–3 reserve label lines, `44rem` stacking and forward HTML attributes;
- CSS isolation generates deep selectors from the covered root, reaching the child fields without requiring CSS from the consumer;
- catalogue migrated from local `.catalog__form-grid` correction to primeive;
- form and skill documentation began to recommend the public API before the manual CSS;
- 25 tests bUnit passed; build five projects finished without warnings; the Geometric Gate Playwright passed; the auditor's skill and JavaScript were validated.

### 2026-08-14 — 3 phase completed

- visual test now compares pixels with 24 channel threshold and maximum tolerance of 0,5%, also failing in any dimension change;
- four committed baselines: light/dark in 1440×1000 and 390×844;
- `forced-colors: active` received explicit borders and focus with system colors;
- CI uses Chromium, Firefox and WebKit matrix and preserves screenshots/logs when there is failure;
- local execution: Chromium 22/22; Firefox 20/20 + 2 intentional skips; WebKit 20/20 + 2 intentional skips; Zero warns.

### 2026-08-14 — 4 phase completed

- `validate-package.sh` maintains the CRL consumers and adds Blazor Web Interactive Apps installed exclusively from the local `.nupkg`;
- net9 and net10 compile with warns as error and start at both root and `/app`;
- Smoke Confirms `SUIFormGrid`/fields/button HTML, CSS Global, Host Fingerprinted Link, Import and CSS Bundle Content isolation from RCL and Select Placed Module;
- processes are registered by PID and explicitly closed in cleanup;
- `1.27.0-test.7` package passed through the eight scenarios: two RCLs and four apps executions (two TFMs × raiz/PathBase), without warns or errors.

### 2026-08-14 — 5 phase completed

- Foundations, portals and global rules remain separate in `src/styles`;
- Lightning CSS resolves imports only in the build and generates the only public `src/wwwroot/sufficit-ui.css` asset, no duplicate copyrights in the package;
- minified artifact: 46.069 bytes gross, 8.830 gzip and 7.719 Brotli, below the 52.000/9.500/8.000 budgets;
- `npm ci` is playable by lockfile; Dependabot covers the tool; CI fails if the committed entrypoint is stale or above the budget;
- `1.27.0-test.8` package, five-project build, raiz/PathBase smoke, resource contract and visual regression passed without wars.

### 2026-08-14 — 6 phase completed

- `ARCHITECTURE-VERSIONING-AND-TFM.md` fixa SemVer, garantias da v1, política de framework e review do API baseline;
- `PLAN-SUI-V2.md` inventory 23 bridges `object` + two `string`, preserves `SUISelectItem.Value` and specifies separate `InputBase<T>` adapters;
- v2 stable was conditioned to date not earlier than 2026-11-11, new scan, prerelease in the canary and gates of all consumers;
- local scan confirmed production consumers in net10/net10-android; the cloud-mobile inherits net10 from `Directory.Build.props`; net9 was only in the v1 contract and in the temporary tuxes.

### 2026-08-14 — 7 phase completed

- `skills/sui-design` now describes only reusable UI decisions, components, forms, accessibility and visual validation;
- the publication procedure `eveo-apps` was moved to `sufficit-cloud-mobile/docs/RUNBOOK-PRODUCTION-RELEASE.md` and referenced by the README of the operational repository;
- references to topology, deploy and consumer publication were removed from the skill distributed with the library;
- `quick_validate.py` and syntactic verification of the alignment auditor passed without errors.

### 2026-08-14 — 8 phase completed

- the public UI was already in `net10.0`, with direct reference to SUI, global stylesheet and `SUISelect` in the culture selector; the previous inventory was outdated;
- the bundle `Sufficit.Identity.Server.styles.css` has been loaded by the three surfaces and imports the CSS isolation of the SUI into the compiled artifact;
- public forms preserve their own authentication design, avoiding a rewrite without functional overlap; new aligned compositions begin to use the `SUIFormGrid` contract documented in the library and skill;
- `dotnet build Sufficit.Identity.sln -c Release -warnaserror` completed with zero warnings/erros and the 712 consumer tests passed.

### 2026-08-14 — 9 phase completed

- bundle CSS playable in 46.069 bytes gross, 8.830 gzip and 7.719 Brotli;
- solution with five projects compiled in Release and warnings as error;
- 25 tests bUnit passed;
- `1.27.0-test.9` package was installed in RCLs and executable applications net9 and net10, at the root and under `/app`, with markup, CSS global/isolation and JS module responding;
- Chromium passed 22/22; Firefox and WebKit passed 20/20 each, with two intentional skips by engine for baseline and forced-colors exclusive to Chromium;
- desktop/light and mobile/dark catch inspection found no cut, overflow or misalignment; the final anti-standard detector returned empty;
- skill, auditor JavaScript, workflows YAML e diff whitespace foram validados;
- no external publication was executed.

## Riscos e rollback

- Workflow changes will be checked by YAML inspection and local execution of commands that do not depend on secrets; the actual publication will not be fired.
- The form primer is additive. The old markup remains supported.
- The CSS distribution will maintain the same public URL; in case of regression, the previous artifact can be restored without changing consumers.
- No obsolete bridge will be removed before the planned major.
- Consumer changes will be isolated and validated in the repository itself.

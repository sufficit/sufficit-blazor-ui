# Sufficit.Blazor.UI library evaluation — 2026-09-11

Independent revision of the `main` (`2a32690`) repository, asked to answer three questions: what state the library is in, what evidence shows wrong and what updates are worth the effort. Everything that is here has been checked locally or in the public API of GitHub/NuGet on the date of the evaluation; nothing was inferred from documentation without conference.

## Executive summary

**General Note: 7,8 / 10.**Internal engineering is above average: library without third party visual dependency, 67 components with consistent prefix, tokenized CSS, placed JavaScript modules, three test layers that fail build, release by tag with OIDC and published static display. The main problem is not in the code: it is in the** distribution**. The calendar version scheme (`1.yy.MMdd.HHmm`) loses to the Legacy-Free versions still listed in NuGet, so most consumers today receive an August package with 89 commits and 18 thousand delay lines. As long as it's not.
resolved, every correction made here does not reach the person who asked for it.

| Área | Nota | Short justification |
| --- | --- | --- |
| Architecture and code | 9 | Families, own enums, `SUIClassBuilder`, listeners disposal, file size budgets with debt list that only shrinks |
| Tests and gates | 8 | 605 bUnit + 106 browser tests on 3 engines + Lighthouse; loses point by 22 components without bUnit and by unlathed budgets that generate intermittent failure |
| Distribution and versioning | 4 | Calendar version is smaller than listed 1.28.0/2.2.1; `1.*` and `2.*` solve obsolete packages; listing blocked by credential |
| Documentation | 7 | Lots of documentation and good name convention, but README 51 list of 67 components and `docs/components` does not cover 36 |
| Repository hygiene | 6 | 16 worktrees and 15 branches already integrated into `main` still alive (removed in 2026-09-11); change of uncommitted CSS; `[Obsolete]` messages point to a "v2.0.0" that has already been published with other meaning |
| Empacotamento | 6 | No XML docs, no símbolos/SourceLink, obsolete `PackageIconUrl`; exact and deterministic version are positive points |

## State verified

| Verification | Result |
| --- | --- |
| `dotnet build src -c Release -warnaserror` | 0 warnings, 0 errors |
| `dotnet test tests/Sufficit.Blazor.UI.Tests` | 605 approved, 0 failures, 271 ms |
| `npm run check:css` | bundle sincronizado: raw 54.751, gzip 10.098, brotli 8.840 bytes |
| CI `main` (Build, Component showcase, CodeQL) | green on last push (`2a32690`) |
| Dependabot alerts open | 0 |
| PRs and open issues | 0 e 0 |
| `.razor` components in `src/Components` | 67, plus `SUIThemeProvider` in `src/Themes` (68 in README) |
| JavaScript Modules Placed | 10 |
| Copyright (`.cs`, `.razor`, `.css`, `.js`, without `wwwroot`) | 12.822 |
| Types with `[Obsolete]` bridges | 10 components |
| Last published corporate package | `1.26.908.2020` (2026-09-08) |
| Commits em `main` desde a tag `v2.2.1` | 89 (336 files, +18.337/-3.903) |

### Consumers found in `/mnt/sufficit`

| Repositório | Reference | What solves today |
| --- | --- | --- |
| sufficit-identity | `1.26.908.2020` (CPM) | correto |
| sufficit-fleet | `1.26.908.2020` | correto |
| sufficit-cloud-mobile-google-accounts | `[1.26.814.1643,2.0.0)` | **1.28.0** (SemVer legado de 17/08) |
| sufficit-blazor (client, server) | `1.*` | **1.28.0** |
| sufficit-background | `1.*` | **1.28.0** |
| sufficit-network-control | `1.*` | **1.28.0** |
| sufficit-services-run | `1.*` | **1.28.0** |
| sufficit-ai/web | `2.2.1` | **2.2.1** (30/08) |
| sufficit-ai-genius (UI, Desktop, Mobile) | `2.*` | **2.2.1** |
| sufficit-checkout, sufficit-telephony-panel, sufficit-cloud-mobile | `ProjectReference` or legacy path | depende do checkout local |

Nine production paths solve a package without September fixes (field helper, button alignment, `Soft` variant, `SUISelect` scroll fix on WebKit, `SUISwitch` contrast). README itself still teaches `Version="1.*"`, which today delivers the wrong package.

## Strengths

- **Real third-party independence.** There is no package or sold source of visual framework; a contract test guarantees this and the Lighthouse requires zero third-party requests.
- **Gates that bite.** Lines per file, bundle bytes, runtime transfer, public API (`PublicApiBaseline.txt` with 1.586 lines) and name convention. Debit lists can only shrink, and there is a test that fails if a list entry ceases to be offensive.
- **Accessibility treated as requirement.** axe in three engines, light/dark, mobile/desktop, forced-colors, RTL, 200% zoom, targets of 44 px, focus trap.
- **Deterministic Release.** Tag → Exact Artefact Validation → Installation in RCL and temporary app at the root and under `PathBase` → OIDC → Publication. No static key.
- **Operational documentation.** Release and Page Runbooks, Consumer Migration Plan with Gates, 36 activities completed archived with timestamp.
- **Vitrine published** in GitHub Pages with search, copyable examples and theme editor.

## Achados

### Critics

**C1. The calendar version loses to the listed Legadas SemVer.** `1.26.908.2020 < 1.27.0 < 1.28.0 < 2.0.0 < 2.1.1 < 2.2.1`. While `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1`, and `2.2.1` are listed, every floating range (`1.*`, `2.*`, `[1.26.814.1643,2.0.0)`) resolves for August. The `.worktrees/sufficit-versioning/PLAN-sufficit-versioning.md` plan records that the `maintenance.yml` list received HTTP 403 (key without permission *Unlist*) and that none of the five were unlisted. Confirmed today in the NuGet log API: the five continue `listed=true`.

Consequence: the `1.26.*` line never wins `1.28.0` until 2029, and the `2.*` line will never get anything. This is not a documentation debit; It's a silent breach of delivery for nine projects.

**Deslist does not solve the floating range.** Checked in 2026-09-11 with `dotnet restore` (SDK 10) against public packages whose highest version of a line is deslisted: `Dapper` `1.*` resolved `1.60.9` (unlisted), `MediatR` `8.*` resolved `8.2.0` (unlisted), `Refit` `6.*` resolved `6.5.1` (unlisted). NuGet.org's policy confirms: "unlisted packages may still be discovered in package restore using floating versions". NuGet.org does not delete versions on request from the owner outside of policy violation. Therefore `1.*` will only work again when the calendar version exceeds `1.28.0` (year 2029),
when the scheme changes, or if NuGet support agrees to delete all five.

In 2026-09-11 the Git `v1.27.0`, `v1.28.0`, `v2.0.0`, `v2.1.1`, `v2.2.0` and `v2.2.1` tags were removed from the repository; IC already rejects SemVer tags.

### Altos

**A1. `[Obsolete]` messages promise "in v2.0.0" removal.** The ten `object`/`string` bridges (`SUIButton.Color`, `SUIAlert.Severity`, etc.) say they will be removed on `v2.0.0`. This version has already been published in 27/08 * with * bridges, and the current scheme has no major. Consumer reading the notice concludes that it is already safe or that the removal will not happen. `PLAN-SUI-V2.md` also carries the name "v2" that collides with the published SemVer series.

**A2. Worktrees and orphaned branches.** 16 worktrees in `.worktrees/` (plus one `prunable` in `/tmp`) and 15 local branches, all with `0 ahead` of `main`, i.e. already integrated by squash/rebase. Three have only untraceable files (`packages.lock.json`, `Directory.*.props` isolation and the versioning plan). Each worktree loads its own `bin/`, `obj/` and `node_modules/`.

**A3. Unlaundered budgets generate intermittent faults in CI.** Comments on `AssetBudgetTests` document 233 B (JS Brotli) and 276 B (CSS alone). In 11/09 to 20:49 the Chromium job failed in `Catalog_MatchesCommittedVisualBaselines` and in the CSS transfer budget (97.014 > 96.256 bytes); a re-run at 20:54 passed without code change. In 10/09 and 11/09 14:38 component tests failed in `AllJsModulesTogether_FitTheTransferBudget` and `ScopedComponentCss_StaysSmall`. The budget fulfills its role as a ceiling, but without margins it becomes noise and trains the team to re-round instead of investigating.

### Medium

**M1. README and `docs/components` outdated.** The README family table omits 16 components: `SUIAvatar`, `SUICardActions`, `SUICardContent`, `SUICardHeader`, `SUICheckbox`, `SUICopyToClipboard`, `SUIDateField`, `SUIDecisionDialog`, `SUIFilterScope`, `SUIFilterTree`, `SUIPagination`, `SUIPendingChangesBar`, `SUIProgressCircular`, `SUIProgressSteps`, `SUISection`, `SUITableSortLabel`. `docs/components` does not mention 36 of 67 (whole layout, cards, timeline, tabs, toasts, decision dialogs, filters, progress). The "68 components" of the README include the `SUIThemeProvider`, which lives in `src/Themes`; The count is right, only the table is incomplete.

**M2. 22 components without any bUnit test.** `SUISwitchButton`, `SUIGrid`, `SUIContainer`, `SUISpacer`, `SUIAppBar`, `SUILink`, `SUIList`, `SUIListItem`, `SUIStat`, `SUITableSortLabel`, `SUITimeline`, `SUITableEmpty`, `SUITd`, `SUITooltip`, `SUIDecisionDialog`, `SUINavGroup`, `SUIStatusBanner`, `SUISnackbarHost`, `SUIProgressCircular`, `SUISkeletonLoader`, `SUIToast`, `SUIEmptyState`. Several are indirectly covered by browser tests, but the surrender contract, forwarded attributes and ARIA runs out of quick guard.

**M3. Package without developer metadata.** `.csproj` does not generate XML docs (`GenerateDocumentationFile`), does not publish symbols (`.snupkg`), does not configure SourceLink (`PublishRepositoryUrl`, `EmbedUntrackedSources`) and uses `PackageIconUrl`, obsolete since NuGet 5.3. `ContinuousIntegrationBuild` only comes through the IC command line. The `/// <summary>` already written on the components do not reach the IntelliSense of the consumer.

**M4. `SUIThemeProvider` issues `<style>` inline.** Any consumer with `Content-Security-Policy: style-src 'self'` needs to open `'unsafe-inline'` or the theme is not applied. There is no path to nonce or alternative by attribute.

### Baixos

**B1. Uncommitted change** in `src/styles/sui-shared-autocomplete.css` (`display: flex` on icon) with bundle already regenerated and synchronized. Passes `check:css`, but has no owner or commit.

**B2. Dependencies slightly delayed.** `Microsoft.AspNetCore.Components` is in `10.0.11`; `10.0.12` is already in NuGet. `Microsoft.NET.Test.Sdk` differs between test projects (`17.14.0` and `17.14.1`). Dependabot should do it on Monday, but the internal divergence is manual.

**B3. `PLAN-SUI-V2.md` with stable "not before 2026-11-11"** and framework checklist already completed. The active plan mixes items made and pending; the convention of `docs/README.md` itself asks for "only pending items".

**B4. `FileSizeBudgetTests.Debt` freezes `CatalogBrowserTests.cs` on 976 lines** with comment recognizing that there is no slack. Next assertion forces you to go up again or divide the class.

**B5. `SUICopyToClipboard.razor.js`** uses `document.execCommand("copy")` as fallback. It is the correct behavior for unsafe contexts, but the API is marked as obsolete; it is worth recording the motive in the module itself.

## Proposed updates

Ordered by impact on the person who consumes the library. Each item has completion gate to turn `PLAN-` or `activities/` after.

### P0 — Distribution (resolve before any other publication)

1. **Choose as `1.*` resolves the right package.** Decision of the package owner, because unlisting is not enough (see C1). Alternatives:
   - **annual range** `1.26.*` in consumers now, `1.27.*` in January
     2027, `1.28.*` in 2028, and `1.*` from 2029 onward. This preserves the
     corporate; costs one edition per year for each consumer.
   - **(b) NuGet** support to delete `1.27.0`, `1.28.0`,
     `2.0.0`, `2.1.1` and `2.2.1` as accidental publication. No warranty; if
     accepted, `1.*` works without further changes.
   - **(c) change the ** schema of this package to something that orders above
     `1.28.0` within Major 1 (e.g. `1.yyMM.dd.HHmm`).
     always, but take off the standard `1.yy.MMdd.HHmm` shared with
     `Sufficit.Identity.Core`.
   Recommendation: (a) immediately and (b) in parallel; (c) only if the owner accepts two schemes in the organization. **Decision (2026-09-11, package owner): Major variant 2, `2.yy.MMdd.HHmm`.** Maintains corporate format, orders above `2.2.1` and `2.*` always solves the calendar. applied in csproj, `release_version.py`, tests, workflows and docs; consumers migrate to `Version="2.*"`. First line release: `v2.26.911.2250` tag, all green gates (CSS, .NET 10, pack, bUnit, Chromium/Firefox/WebKit, Lighthouse, publish). Consumers updated to `2.*` on the same day: sufficit-blazor (client and
   server), sufficit-background, sufficit-network-control, sufficit-services-run, sufficit-ai/web, sufficit-fleet, sufficit-cloud-mobile-google-accounts (ramo de feature; `main` desse repositório usa só `ProjectReference`) e sufficit-identity (`Directory.Packages.props` + lock files). Genius já estava em `2.*`.
2. **Delist the five versions WithoutView legacyed anyway.** Takes it from the search, prevents new adoption and makes it clear in the catalog which line is alive. Requires *Unlist* scope key in `NUGET_API_KEY` (Trusted Publishing's OIDC key only has push scope). Gate: `listed=false` in the five; the twelve calendar packages remain listed.
3. **Migrate all consumers to the 1.x.** Genius (`2.*`), AI Web (`2.2.1`) and Cloud Mobile Google Accounts (`[…,2.0.0)`) line to the range chosen in the 1 item; Blazor, Background, Network Control and Services Run adjust from `1.*` to the same range; Identity and Fleet can maintain exact version or adhere. Gate: no `.csproj` in `/mnt/sufficit` reference `2.*` or `2.2.1`; each consumer compiles and passes the own tests with `1.26.9xx`.
4. **Correct README.** Swap `Version="1.*"` for the range chosen and explain in a sentence why pure `1.*` does not serve up to 2029. Gate: README, `docs/RUNBOOK-CONSUMERS-ROLLOUT.md` and the release runbook aligned.

### P1 — Hygiene and reliable signals

5. **Limpar worktrees and integrated branches.** Written in 2026-09-11 (commit `553e441`): 16 worktrees and 15 removed branches, version plan filed in `docs/activities/`, `Directory.Build.props` and `Directory.Packages.props` empty at the root isolate the build of a brother checkout of Identity. The "remove worktree" step when integrating is missing in the `RUNBOOK-RELEASE-PACKAGE-PUBLICATION.md`.
6. **Rewrite `[Obsolete]`.** messages Switch "will be removed in v2.0.0" for a target date from the Sufficit calendar ("removed from 1.26.11xx") and rename `PLAN-SUI-V2.md` to `PLAN-API-CLEANUP.md`, with the plan containing only the pending. Gate: no v2.0.0 text in `src/`; `PublicApiBaseline.txt` regenerated with review.
7. **Give minimum clearance to budgets.** Set explicit rule: ceiling = measured value × 1,03 rounded to KiB, ratchet only down on dedicated commit. Record the value measured in the test along with the ceiling. Gate: the four budget tests with clearance ≥ 3 % and no intermittent failure in ten consecutive IC executions.
8. **Commit or discard** the pending change of autocomplete (B1) after visually confirming the icon in Showcase. Gate: `git status` clear.

### P2 — Documentation and coverage

9. **Generate the README table from the code.** Extender `scripts/generate-catalog.py` (already exists) to emit the family table and add test that compares README with `src/Components`. Gate: green `ReadmeCatalog_MatchesComponents` test; Count "67" derivative, not typed.
10. **Cover 36 missing components in `docs/components`.** One file per family already exists; Sections are missing. Prioritize layout (`SUILayout`, `SUIAppBar`, `SUIDrawer`, `SUIGrid`, `SUIContainer`) because they are the ones that every new consumer uses first. Gate: Convention test requiring mention of each public component in `docs/components`.
11. **bUnit minimum for 22 components without test.** A contract test
    by component: renders, forwards attributes, applies class and, when there are
    ARIA, expose the paper. Reuse the pattern of existing tests. Gate:
    Convention test that fails for public component without test file.

### P3 — Packaging and hatching

12. **Packaging Metadata.** Add `GenerateDocumentationFile`,
    `IncludeSymbols` + `SymbolPackageFormat=snupkg`, `PublishRepositoryUrl`,
    `EmbedUntrackedSources`, `ContinuousIntegrationBuild` condicionado a
    `GITHUB_ACTIONS`, and exchange `PackageIconUrl` for `PackageIcon` only.
    Publicar o `.snupkg` no mesmo passo do `build.yml`. Gate:
    `validate-package.sh` verifica `lib/net10.0/Sufficit.Blazor.UI.xml` e o
    symbol; `dotnet build` continues with zero warnings (`/// <summary>`
    faltantes viram CS1591 e precisam ser escritos ou suprimidos com critério).
13. **Support CSP in `SUIThemeProvider`.** Accept `Nonce` parameter that is
    issued on `<style>` and document the alternative of publishing tokens by
    `style` attribute no wrapper para quem bloqueia `style-src` inline.
    Gate on a bUnit check for the `nonce` attribute and a showcase example.
14. **Align dependencies.** Accept Bump for `10.0.12` and unify
    `Microsoft.NET.Test.Sdk` in both test projects. Gate: Green CI.

### P4 — Evolution of API (after P0 and P1)

15. **Execute API** cleaning plan (formerly "v2"): remove 23 bridges
    `object` and 2 `string` bridges, rename `NavAccordionScope`, `SUIItem.xs..xl`, and
    `SUIAlert.CloseIconClicked`, and empty `LegacyParameterNames`. Proceed after
    all consumers compile without `CS0618` in the exact version. Gate:
    the nine gates already listed in `PLAN-SUI-V2.md`. The changelog must include a
    migration and rollback version.

## Estimated effort

| Block | Effort | Dependence |
| --- | --- | --- |
| P0 (itens 1–4) | 1 day after decision of item 1; 2 key waiting item with *Unlist* | decision of the owner of the package |
| P1 (itens 5–8) | half day (item 5 already done) | nenhuma |
| P2 (itens 9–11) | 2 to 3 days | nenhuma |
| P3 (itens 12–14) | 1 dia | item 12 can generate CS1591 in volume |
| P4 (item 15) | 2 more canary days in consumers | P0 completed |

## Method

- README, PRODUCT, CHANGELOG, `docs/`, `.csproj`, workflows, `scripts/`, convention tests and component samples.
- Build Release with `-warnaserror`, complete bUnit suite and `check:css`.
- Query `gh run list`, jobs logs that failed in 10 and 11/09, PRs, issues and Dependabot alerts.
- Query the NuGet registry API for `listed` versions and status.
- `/mnt/sufficit` scan by reference to `Sufficit.Blazor.UI` in `.csproj` and `.props`.
- Counting of components, modules, lines, tests and crossing with README, `docs/components` and `tests/Sufficit.Blazor.UI.Tests`.

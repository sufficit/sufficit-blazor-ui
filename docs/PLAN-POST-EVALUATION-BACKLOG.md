# Plan: backlog left by the 2026-12-01 evaluation work

**State:** B1 and B2 completed. B3 is complete for Vestigium and awaiting
an owner decision for the archived EventsPanel repository. B4–B12 remain
pending in table order.

Context, in reading order:

1. [EVALUATION-2026-12-01-claude-fable-5-2.md](evaluations/EVALUATION-2026-12-01-claude-fable-5-2.md)
   — the evaluation (6.9/10), with five detailed appendices next to it.
2. [202612021505-evaluation-20261201-followup.md](activities/202612021505-evaluation-20261201-followup.md)
   — everything done on 2026-12-01 and 2026-12-02, item by item, with
   evidence, limits and the items closed as not adopted with their reasons.
3. [USAGE-RENDER-MODES.md](USAGE-RENDER-MODES.md) — what is proven per render mode.
4. [PLAN-MAJOR3-BREAKING-WINDOW.md](PLAN-MAJOR3-BREAKING-WINDOW.md) — no longer
   a single breaking release; see B4.

Last release: `v2.26.1202.1812` (main at `2a569f9`, CI green on Build with
three browsers, CodeQL and Component showcase).

## How this library changes now

- **Expand, migrate, contract.** No big-bang major. A new API goes in beside
  the old one, consumers migrate, and the old one is removed when a scan of
  every repository under `/mnt/sufficit` (including the `.wt-*` workspaces of
  other sessions) finds no use.
- **Eleven repositories compile against this checkout** through a project
  reference to `../sufficit-blazor-ui/src`. A behaviour change on main reaches
  them without a release. Before changing behaviour, run
  `dotnet test tests/Sufficit.Blazor.Tests.csproj` in `sufficit-blazor`
  (2,756 tests, a few seconds of run time). A test that awaits something that
  never comes hangs silently; find it with
  `--blame-hang --blame-hang-timeout 60s --blame-hang-dump-type none`.
- **Consecutive pushes to main cancel the previous CI run.** Wait for a run to
  finish before pushing again when a full result is needed.
- **Release:** tag from a green main (`python3 scripts/release_version.py`,
  [RUNBOOK-RELEASE.md](RUNBOOK-RELEASE.md)). The push prints "creations being
  restricted" and still succeeds for a repository admin (ruleset `Release
  tags`). NuGet.org can take from three to forty minutes to list a version.
  Move `PackageValidationBaselineVersion` only after the nuspec answers 200,
  and run `dotnet restore --no-cache --force` before packing locally.

## Items

| # | Item | What is known | Done when |
|---|---|---|---|
| B1 | Compile and test the other consumers against current main | Done. Sibling validation passed after correcting the Genius test; see [consumer validation](#b1-consumer-validation) | Each builds and its tests pass; verify Identity locks in package mode after testing |
| B2 | Move `sufficit-ai-genius` off `2.26.1127.2159-rc.3` | Done in [Genius 1884866d](https://github.com/sufficit/sufficit-ai-genius/commit/1884866d). UI, Desktop and Mobile resolve the stable package; see [validation](#b2-stable-genius-package) | The three references are on a stable version or `2.*` and the Genius suite passes |
| B3 | Remove the last third-party UI framework | Vestigium migrated. EventsPanel is archived and awaits disposition; see [B3 evidence](#b3-viewer-migration-and-archived-eventspanel) | No `Mud*` tag and no MudBlazor package reference in either, or an explicit owner decision on the archived target |
| B4 | Rewrite `PLAN-MAJOR3-BREAKING-WINDOW.md` for what it has become | Its two inventories are executed and marked as such. What is left in it are two open decisions: the typography defaults of `SUIDrawer`, `SUIPagination`, `SUIStat` and `SUITableEmpty`, and the future of the Material type family. `BreakingWindowContractTests` reads this file by name and by exact sentences | The plan is renamed or split so its title matches its content, and the contract test follows |
| B5 | Finished plans still filed as plans | `PLAN-LIBRARY-REVIEW-FOLLOWUP.md` states that no item is open; `PLAN-MENU-DISPOSAL.md` lists every step as concluded. They belong to other sessions and were not touched | Their owners, or the owner of the repository, confirm and move them to `activities/` |
| B6 | Watch the WebKit axe contrast flake | Two of four WebKit runs failed on 2026-12-01 on a contrast value no theme defines. Since `StyleSettle.WaitForSettledStylesAsync` went in, every CI and publish run was green on WebKit with no rerun (more than ten). It never reproduced locally, before or after | Still green after a few more weeks; if it returns, the failing colour pair is in the job log |
| B7 | Flaky test in `sufficit-blazor` | `NativeUserEntitlementsTableTests.TimeoutIsUnavailableUntilARetryReturnsAConfirmedEmptyResult` uses a 20 ms timeout; it failed once in a full run and passed alone three times. Not related to SUI as far as was checked | It no longer depends on a 20 ms race |
| B8 | Browser test with two real dialogs | Stacking is covered by bUnit (state kept underneath, Escape closes only the top, `inert`). The catalog has no trigger that opens a dialog from a dialog, so no browser test exercises focus return between layers | A catalog example opens a confirmation from a dialog and a Playwright test checks focus and Escape on the three engines |
| B9 | Accessibility conformance report per release | The evaluation found that only two competitors publish one. axe runs on three engines and two themes in every release already | A WCAG 2.2 AA report is generated from those runs and published with the showcase |
| B10 | Automatic bump of `PackageValidationBaselineVersion` | It was moved by hand after each of the six releases of this work | The release procedure or workflow moves it once the version is listed |
| B11 | Dependabot pull requests | Open on 2026-12-02: see `gh pr list` | Reviewed and merged or closed |
| B12 | Measure again | The 6.9/10 is from before the two days of fixes | A new run of [EVALUATION-PROMPT.md](EVALUATION-PROMPT.md) is saved under `evaluations/` |

## B1 consumer validation

SUI revision `acccf2e`, .NET SDK 10.0.302, Release builds, 2026-12-02.
Each build used the sibling SUI project. Counts are for the consumer tests.

| Consumer | Tested commit | Build | Tests passed | Skipped |
|---|---|---|---:|---:|
| Checkout | `8a1b868` | Pass | 283 | 0 |
| Background | `3c51ab8` | Pass | 49 | 0 |
| Network Control | `b668677` | Pass | 31 | 0 |
| Fleet | `da00313` | Pass | 4,222 | 0 |
| Fleet Hermes MCP worktree | `26be93b` | Pass | 3,765 | 0 |
| Identity | `00776a5a` | Pass | 2,336 | 20 |
| AI | `bf2cc291` | Pass | 2,686 | 16 |
| AI Genius (initial run) | `21f7be65` | Pass | 7,000 (1 failed) | 5 |
| AI Genius (after fix) | `1884866d` | Pass | 7,023 | 5 |

Genius built its Linux solution in Release and its Android head in Debug.
The initial solution test run had one failure. Running
`ChatGeneratedImageExportTests.Right_click_and_actions_button_open_the_same_menu`
alone against the same Release build reproduced it. The bUnit test sets up
the JS module at `SUIContextMenu.ModulePath` and expects one invocation of
`open`. The component imports the module with an assembly-version query
string; the mock registered for the bare path saw zero invocations.
Genius [commit fe2ee761](https://github.com/sufficit/sufficit-ai-genius/commit/fe2ee761)
updated the mock to recognize the versioned import. The isolated test then
passed against both the sibling project and the stable package.

The SUI starting revision matched remote main; CodeQL, Build (including
Chromium, Firefox and WebKit) and Component showcase completed successfully.
[Build](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/46974334103),
[CodeQL](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/46974334190),
[Component showcase](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/46974334101).

Identity ran the solution tests and the isolated MFA browser chain using
the CI selection and an ephemeral MariaDB 10.4.34. The other live-deployment
browser tests were outside this run. In the isolated Identity checkout,
both package-mode restores passed (first `--force-evaluate`, then
`--locked-mode`, both with `-p:SufficitUseLocalSui=false`). Five direct
and two centrally pinned transitive SUI lock entries resolved to
`2.26.1202.1812` with content hashes; zero project entries remained.

AI built the API and ran both web (61 passed) and integration tests
(2,625 passed, 16 skipped) using the integration filter from its CI.
The live-provider and external-database cases excluded by that filter
are outside these counts.

Fleet history identifies the eighth checkout as a former worktree of Fleet.
The test used an isolated checkout at the recorded revision.
[Fleet worktree record](https://github.com/sufficit/sufficit-fleet/commit/ec799a4)
and [merge record](https://github.com/sufficit/sufficit-fleet/commit/fb24770).

## B2 stable Genius package

At Genius `1884866d`, `scripts/ci-local.sh` completed in an isolated
checkout in package mode. The five .NET test assemblies reported 7,023
passed and 5 skipped; all 148 JavaScript tests passed. The Release solution
and Debug Android target compiled. The assets files for the UI, desktop
and mobile projects each identify `Sufficit.Blazor.UI/2.26.1202.1812` as
a package. On the same commit, the sibling Release solution and Debug
Android builds passed, the same five test assemblies reported 7,023 passed
and 5 skipped, and all three restore graphs contained SUI as a project.
The desktop and Android builds establish compilation; device execution
was outside B2. [Genius CI for the delivered commit](https://github.com/sufficit/sufficit-ai-genius/actions/runs/46986747208).

## B3 viewer migration and archived EventsPanel

[Vestigium fc03f24](https://github.com/sufficit/sufficit-vestigium/commit/fc03f24)
removed the last MudBlazor cards, theme provider, assets, service and package.
The comparison in Chromium used the two actual fallback Razor branches with
fixture nodes at 390 and 800 px. The cards retained their text, note role,
196 px width, 8 px padding and 8 px header gap. Release publish succeeded;
the output contained no MudBlazor artifacts. All 120 Vestigium tests and
three deploy-script tests passed. The shared Blazor suite passed 2,761 tests
with 23 skipped after a concurrent sibling Base update supplied the missing
`NativeAudioSettings.AllCustomers` member.

[EventsPanel components](https://github.com/sufficit/sufficit-telephony-eventspanel-components)
is archived on GitHub at `583f30c`. A case-insensitive scan of all
`*.csproj` files under `/mnt/sufficit`, including hidden and ignored
worktrees, found the project name only in its own project. This does not
cover external NuGet consumers. Its [publish workflow](https://github.com/sufficit/sufficit-telephony-eventspanel-components/blob/583f30c/.github/workflows/publish.yml)
publishes packages on pushes to main. The repository remains archived and
unchanged pending the owner's decision on excluding it from B3 or reactivating it.

## Closed as not adopted

These were evaluated and deliberately not done; the reasons are in the
activity record. Reopen only with a new fact: an MCP server over the component
manifest, a generic `SUIInputBase<T>`, native `<dialog>` for the dialog host,
a single-source design-token pipeline, the 56 Portuguese parameter defaults
reading `SUITexts`, an `InteractiveAuto` sample, required reviewers on the
`production` environment, and renaming `ColorValue`/`SizeValue`/
`VariantValue`/`ToneValue` (7,845 usages).

## Limits

- This backlog was written by the session that did the work, from its own
  records; nobody else reviewed it.
- The usage counts are from scans on 2026-12-02 and move every day.

# Plan: backlog left by the 2026-12-01 evaluation work

**State:** proposed on 2026-12-02. Nothing here is authorized or started; the
owner picks what to do. Each item says what is known, how it was measured and
how to check it is done.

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
| B1 | Compile and test the other consumers against current main | After the alias and overload removals only `sufficit-blazor` was built and tested (2,756 passed); `sufficit-cloud-mobile` web and `sufficit-telephony-panel` were compiled. Not built: `sufficit-identity`, `sufficit-ai`, `sufficit-ai-genius`, `sufficit-fleet`, `sufficit-fleet-hermes-mcp`, `sufficit-checkout`, `sufficit-background`, `sufficit-network-control`. Zero usage of what was removed rests on a source scan | Each builds and its tests pass. For `sufficit-identity` follow `AGENTS.md` here: a restore in sibling mode rewrites the lock files and they must be regenerated in package mode before any commit |
| B2 | Move `sufficit-ai-genius` off `2.26.1127.2159-rc.3` | Three project files pin that pre-release (the stable line has passed it five times). Genius releases only from its main checkout, under its own validation | The three references are on a stable version or `2.*` and the Genius suite passes |
| B3 | Remove the last third-party UI framework | `sufficit-telephony-eventspanel-components` (109 `Mud*` usages) and `sufficit-vestigium` (7) still use MudBlazor; every other repository is on SUI | No `Mud*` tag and no MudBlazor package reference in either |
| B4 | Rewrite `PLAN-MAJOR3-BREAKING-WINDOW.md` for what it has become | Its two inventories are executed and marked as such. What is left in it are two open decisions: the typography defaults of `SUIDrawer`, `SUIPagination`, `SUIStat` and `SUITableEmpty`, and the future of the Material type family. `BreakingWindowContractTests` reads this file by name and by exact sentences | The plan is renamed or split so its title matches its content, and the contract test follows |
| B5 | Finished plans still filed as plans | `PLAN-LIBRARY-REVIEW-FOLLOWUP.md` states that no item is open; `PLAN-MENU-DISPOSAL.md` lists every step as concluded. They belong to other sessions and were not touched | Their owners, or the owner of the repository, confirm and move them to `activities/` |
| B6 | Watch the WebKit axe contrast flake | Two of four WebKit runs failed on 2026-12-01 on a contrast value no theme defines. Since `StyleSettle.WaitForSettledStylesAsync` went in, every CI and publish run was green on WebKit with no rerun (more than ten). It never reproduced locally, before or after | Still green after a few more weeks; if it returns, the failing colour pair is in the job log |
| B7 | Flaky test in `sufficit-blazor` | `NativeUserEntitlementsTableTests.TimeoutIsUnavailableUntilARetryReturnsAConfirmedEmptyResult` uses a 20 ms timeout; it failed once in a full run and passed alone three times. Not related to SUI as far as was checked | It no longer depends on a 20 ms race |
| B8 | Browser test with two real dialogs | Stacking is covered by bUnit (state kept underneath, Escape closes only the top, `inert`). The catalog has no trigger that opens a dialog from a dialog, so no browser test exercises focus return between layers | A catalog example opens a confirmation from a dialog and a Playwright test checks focus and Escape on the three engines |
| B9 | Accessibility conformance report per release | The evaluation found that only two competitors publish one. axe runs on three engines and two themes in every release already | A WCAG 2.2 AA report is generated from those runs and published with the showcase |
| B10 | Automatic bump of `PackageValidationBaselineVersion` | It was moved by hand after each of the six releases of this work | The release procedure or workflow moves it once the version is listed |
| B11 | Dependabot pull requests | Open on 2026-12-02: see `gh pr list` | Reviewed and merged or closed |
| B12 | Measure again | The 6.9/10 is from before the two days of fixes | A new run of [EVALUATION-PROMPT.md](EVALUATION-PROMPT.md) is saved under `evaluations/` |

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

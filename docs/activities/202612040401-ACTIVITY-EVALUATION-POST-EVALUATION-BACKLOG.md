# Post-evaluation backlog follow-up

**Closed:** 2026-12-04. All twelve items are closed. The maintainer brought
the B6 review forward and accepted the first-attempt CI evidence available
on December 4.

Context, in reading order:

1. [EVALUATION-2026-12-01-claude-fable-5-2.md](../evaluations/EVALUATION-LIBRARY-2026-12-01-CLAUDE-FABLE-5-2.md)
   — the evaluation (6.9/10), with five detailed appendices next to it.
2. [202612021505-ACTIVITY-EVALUATION-EVALUATION-20261201-FOLLOWUP.md](../activities/202612021505-ACTIVITY-EVALUATION-EVALUATION-20261201-FOLLOWUP.md)
   — everything done on 2026-12-01 and 2026-12-02, item by item, with
   evidence, limits and the items closed as not adopted with their reasons.
3. [USAGE-RENDER-MODES.md](../USAGE-RENDERING-RENDER-MODES.md) — what is proven per render mode.
4. [The typography follow-up](../activities/202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md) — no longer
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
  [RUNBOOK-RELEASE.md](../RUNBOOK-RELEASE-PACKAGE-PUBLICATION.md)). The push prints "creations being
  restricted" and still succeeds for a repository admin (ruleset `Release
  tags`). NuGet.org can take from three to forty minutes to list a version.
  Move `PackageValidationBaselineVersion` only after the nuspec answers 200,
  and run `dotnet restore --no-cache --force` before packing locally.

## Items

| # | Item | What is known | Done when |
|---|---|---|---|
| B1 | Compile and test the other consumers against current main | Done. Sibling validation passed after correcting the Genius test; see [consumer validation](#b1-consumer-validation) | Each builds and its tests pass; verify Identity locks in package mode after testing |
| B2 | Move `sufficit-ai-genius` off `2.26.1127.2159-rc.3` | Done in [Genius 1884866d](https://github.com/sufficit/sufficit-ai-genius/commit/1884866d). UI, Desktop and Mobile resolve the stable package; see [validation](#b2-stable-genius-package) | The three references are on a stable version or `2.*` and the Genius suite passes |
| B3 | Remove the last third-party UI framework | Done. Vestigium migrated and the current telephony panel already uses SUI; see [B3 evidence](#b3-viewer-migration-and-archived-eventspanel) | Active targets use SUI; retired components are out of scope |
| B4 | Name the remaining typography decisions | Done. The typography plan links the completed migrations and its contract checks the four components and the Material-family decision. | Plan and contract agree |
| B5 | Archive completed plans | Done. Owner confirmed closure; [library review](../activities/202609200000-ACTIVITY-EVALUATION-LIBRARY-REVIEW-FOLLOWUP.md) and [menu disposal](../activities/202610231558-ACTIVITY-OVERLAYS-MENU-DISPOSAL.md) retain validation and delivery evidence. | Records and links verified |
| B6 | Observe intermittent WebKit contrast failures | Closed on 2026-12-04 after auditing the first attempts since the style-settling fix. See the [final WebKit review](#final-webkit-review) | Completed CI evidence reviewed |
| B7 | Flaky test in `sufficit-blazor` | `NativeUserEntitlementsTableTests.TimeoutIsUnavailableUntilARetryReturnsAConfirmedEmptyResult` now separates an immediately expiring first request from the retry. Done in [20d9d3bf](https://github.com/sufficit/sufficit-blazor/commit/20d9d3bf); 2,760 passed and 23 skipped | It no longer depends on a 20 ms race |
| B8 | Browser test with two real dialogs | Stacking is covered by bUnit (state kept underneath, Escape closes only the top, `inert`). Done. The stacked-dialog catalog route exercises two Escape presses and focus restoration to both openers. Firefox failed the inner restoration before the fix. Both focus tests passed on Chromium, Firefox and WebKit | A catalog example opens a confirmation from a dialog and a Playwright test checks focus and Escape on the three engines |
| B9 | Accessibility conformance report per release | Generated the [stable release report](https://sufficit.github.io/sufficit-blazor-ui/accessibility/2.26.1202.1812.html) from six scans of the exact tagged catalog. Each had zero violations and three rules needing review. Publish gates now retain the evidence for release finalization | A WCAG 2.2 AA report is generated from those runs and published with the showcase |
| B10 | Automatic bump of `PackageValidationBaselineVersion` | The release finalization command verifies the listed registration and nuspec before advancing the baseline for a newer stable version. Verified against the listed release and covered by regression tests | The release procedure or workflow moves it once the version is listed |
| B11 | Dependabot pull requests | Reviewed all six. Integrated #73 (paired .NET 10 servicing), #77 and #78 (collector), and #79 (CodeQL action). Closed #74 as a subset of #73 and #75 because its .NET 11 DevServer mismatches the .NET 10 showcase. Release build: zero warnings; component suite: 1,501 passed | Reviewed and merged or closed |
| B12 | Measure again | Done. [Independent December 2 evaluation](../evaluations/EVALUATION-LIBRARY-2026-12-02-GPT-6-CODEX.md): 7.7/10 at `8f0919d`, up from 6.9/10. Includes source review, market comparison, browser runs, limitations and prioritized fixes | A new run of [EVALUATION-PROMPT.md](../EVALUATION-LIBRARY-PROMPT.md) is saved under `evaluations/` |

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

The owner confirmed that the archived EventsPanel components are retired.
The current [telephony panel](https://github.com/sufficit/sufficit-telephony-panel)
already references the SUI project directly. Vestigium completed the migration
for B3; the legacy repository requires no work.

## B6 observation log

On 2026-12-02 at 22:05 São Paulo time, the first-attempt jobs API showed
23 successful WebKit jobs and one canceled job across 24 Build pushes to
main since `2ba46ca`. All six tag-triggered Publish runs passed their WebKit
job on attempt one. Every audited revision contained the fix. No run had
been retried. The [canceled Build](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/46990719405)
is excluded from the pass count. The [latest completed WebKit job](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47001029425/job/143894319412)
passed. This interim sample covers December 1–2; the December 23 checkpoint
was still open.

The maintainer's persistent systemd user timer `sui-b6-review.timer` was
originally scheduled for December 23 at 18:00 São Paulo time. Its December 2 dry run
verified 24 successful Build jobs, six successful Publish jobs and one
canceled Build job on attempt one. It also verified the archive and its
links in a temporary clone. The [latest Build WebKit job](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47008769819/job/143921574574)
passed. The scheduled service would have required a successful main WebKit job
from December 23 or later before it archives the plan and pushes to main.
An adverse or ambiguous result would have left B6 open for investigation.


On 2026-12-03, the first-attempt audit counted 35 successful main Build
WebKit jobs and eight successful tag-triggered Publish WebKit jobs since
the style-settling fix. Two Build WebKit jobs were canceled. In the latest
[canceled job](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47148498762/job/144404322354),
the 25-minute limit expired during browser installation. Playwright and axe
were skipped. Three additional Build runs stopped at the component-test
gate, so the browser matrix did not run. The audit records these separately
from WebKit results and flags WebKit failures for investigation. The
[latest successful main WebKit job](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47142099587/job/144381286408)
passed on December 3. The preview verified the archive and its links in a
temporary clone, and the December 23 checkpoint was still scheduled.

On 2026-12-04, the first-attempt jobs API showed six successful main Build
WebKit jobs and three canceled WebKit jobs in the jobs sampled
since midnight São Paulo time. There were no tag-triggered Publish runs in
that interval. Two cancellations occurred during browser installation,
before Playwright and axe started. The third interrupted the Playwright and
axe step, leaving no completed assertion result. The
[latest completed WebKit job](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47284825448/job/144879475107)
passed Playwright and axe. The December 23 timer was verified as enabled
and scheduled for 18:00 São Paulo time.

## Final WebKit review

The December 4 audit checked the first attempt of each main Build and
tag-triggered Publish run since the [style-settling fix](https://github.com/sufficit/sufficit-blazor-ui/commit/2ba46ca).
Every audited revision contains the fix. No run in the sample had been
retried. The original failure involved two of four WebKit runs on December 1
and could not be reproduced locally.

- 45 main Build jobs and 8 tag-triggered Publish jobs completed
  WebKit Playwright and axe checks successfully. No completed WebKit job
  reported a contrast failure.
- 7 main Build WebKit jobs were canceled. 5 stopped during browser
  installation and 2 stopped during Playwright and axe.
- 3 main Build runs stopped at the component-test gate before WebKit.
- [Most recent WebKit pass](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47285655079/job/144882540449),
  at 07:05 UTC on December 4.

The observation closes on the available evidence. Build and Publish continue
to run the WebKit and axe checks. If the intermittent failure returns, use the
first-attempt job log to identify the reported color pair and investigate.
The one-time December 23 timer was disabled after the early review.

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

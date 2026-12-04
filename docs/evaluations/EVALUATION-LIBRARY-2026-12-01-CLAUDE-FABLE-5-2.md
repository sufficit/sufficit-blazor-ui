# Independent evaluation: Sufficit.Blazor.UI (SUI)

- **Date:** 2026-12-01
- **Revision:** `01f6953` (main), latest stable tag `v2.26.1123.1457`, latest pre-release `v2.26.1127.2159-rc.3`
- **Model:** claude-fable-5-2 (five parallel sub-audits, findings re-read in source by the lead before scoring)
- **Method:** the rules of [EVALUATION-LIBRARY-PROMPT.md](../EVALUATION-LIBRARY-PROMPT.md). Source code is the only source of truth for the library; project documentation was not used as evidence. Third-party documentation was read only for the market comparison.
- **Previous evaluations:** [2026-09-19](EVALUATION-LIBRARY-2026-09-19-CLAUDE-FABLE-5-1.md) (5.4/10) and [2026-10-04](EVALUATION-CONSUMERS-2026-10-04-GENIUS.md) (7.5/10).

## Detailed reports (appendices)

This file is the consolidated verdict. Every finding, with file and line, scenario and remedy, lives in the appendices:

| Appendix | Content |
|---|---|
| [APPENDIX-SECURITY-THREAT-REVIEW.md](2026-12-01-appendices/APPENDIX-SECURITY-THREAT-REVIEW.md) | Injection surfaces, JS interop trust boundary, supply chain, defaults (14 findings, strengths list) |
| [APPENDIX-ACCESSIBILITY-COMPONENT-CORRECTNESS.md](2026-12-01-appendices/APPENDIX-ACCESSIBILITY-COMPONENT-CORRECTNESS.md) | Component correctness and WCAG 2.2 AA / APG audit, per-component matrix |
| [APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md](2026-12-01-appendices/APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md) | Architecture, theming, CSS, JS, API guards, packaging, tests, feature gap list |
| [APPENDIX-MARKET-OPEN-SOURCE.md](2026-12-01-appendices/APPENDIX-MARKET-OPEN-SOURCE.md) | Open-source Blazor libraries, observed 2026-12-01, with sources |
| [APPENDIX-MARKET-COMMERCIAL-AND-HEADLESS.md](2026-12-01-appendices/APPENDIX-MARKET-COMMERCIAL-AND-HEADLESS.md) | Commercial suites, headless libraries, token systems, web platform Baseline status, with sources |

## 1. Executive summary

**Overall score: 6.9 / 10** (5.4 on 2026-09-19 by the same method).

SUI closed the structural problems that defined the September evaluation. There is now a shared component base, a validated theme writer, a validated icon sink, a strict-CSP path proven in a browser, a pre-release channel and a two-way public API baseline. No Critical finding remains and no script-execution path exists that does not require the consumer to feed attacker data into a markup-typed parameter.

What holds the score down has changed in nature. It is no longer missing layers; it is:

1. **One process-wide static event** in the navigation rail that crosses Blazor Server circuits. It was the September finding C1 and is still open.
2. **Release governance**: any `v*` tag publishes to NuGet.org with no review, and most consumers float on `2.*`.
3. **A cluster of accessibility defects that the automated gates do not catch** (accessible names, a blank-tab case, non-text contrast, tooltip dismissal).
4. **Three missing product capabilities**: localization, static SSR and a data grid beyond sort and paging.
5. **No agent-facing surface** (MCP server, `llms.txt`), which became standard across the market during 2026.

Measured facts on this revision:

| Fact | Value |
|---|---|
| Local build | 0 warnings, 0 errors |
| Unit and bUnit suite | 1,280 passed, 0 failed, 7 s |
| CI on main | green (Build, CodeQL, Component showcase) |
| Public components | 86 (141 exported types, 927 public properties) |
| Global CSS bundle | 64,849 B raw, about 11.8 KB gzip |
| JS | 17 lazy colocated ES modules, 1,668 lines, no globals |
| Dependencies | `Microsoft.AspNetCore.Components` and `.Web` 10.0.14 only |
| Adoption | about 20,000 component usages in 16 repositories |
| Third-party UI left in the workspace | MudBlazor in `sufficit-telephony-eventspanel-components` (109 usages) and `sufficit-vestigium` (7) |
| Consumer version references | 8 on `2.*`, 4 pinned to a stable build, 3 pinned to `rc.3` |

## 2. What changed since 2026-09-19

| September item | State now | Evidence |
|---|---|---|
| P1 component base | Done. Only `SUIValidatedField` and `SUIThemeProvider` do not inherit it. `SUIInputBase<T>` was not introduced: the field shell is still duplicated in 7 controls. | APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md §1 |
| P2 icon sink | Done as validation, not as a typed value. One bypass remains (finding S3 below). | `src/Components/DataDisplay/SUIIconMarkup.cs` |
| P3 theme writer | Done. All 87 tokens validated, nonce supported. Tokens are still untyped strings and the default palette is maintained in four places. | `src/Themes/SUIThemeCssWriter.cs:70-92` |
| P4 overlay manager | Not done. Placement is implemented 8 times in JS; dialogs use a z-index `div`, popovers use the top layer; dialogs do not stack. | APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md §1, APPENDIX-ACCESSIBILITY-COMPONENT-CORRECTNESS.md |
| P5 rail coordinator | **Not done.** The static event is still there. | `src/Components/Navigation/SUINavGroup.Rail.cs:42` |
| P6 render-mode strategy | Partial. Hidden form proxies and `name` exist; no static SSR tests, the switch does not work without a re-render. | `src/styles/sui-shared-switch.css:34-36` |
| P7 typed dialog API | Partial. Race fixed, queue before host subscription. A second dialog still destroys the first. | `src/Components/Overlays/SUIDialogHost.razor.cs:83-87` |
| P8 release governance | Code part done. Repository settings not done: 0 rulesets, `production` environment with 0 protection rules, no required review on main. | `gh api` on 2026-12-01 |
| P9 CSS consolidation | Partial. Still no `@layer`; `:root { overflow-wrap: anywhere }` still leaks. | `src/styles/sui-foundations.css:215` |
| P10 localization, `TimeProvider` | Not done. | APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md §10 |
| P11 table | Mostly done (`aria-sort`, virtualization, stacked mode). | APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md §9 |

## 3. Findings that matter most

Severity is the lead's rating after re-reading the code. "Runtime unverified" means the code path was read but not executed in a browser.

### 3.1 Security and delivery

| Id | Severity | Finding | Where |
|---|---|---|---|
| S1 | High | Any `v*` tag publishes to NuGet.org. The `production` environment has no protection rules, there are no rulesets or tag protection, and the workflow comes from the tagged commit, so its own gates are removable. Requires repository write access. | `.github/workflows/publish.yml:12-13` |
| S2 | High | `private static event Action<SUINavGroup>? RailFlyoutOpened` is shared by every circuit of a Blazor Server process. One user opening a rail flyout runs `OnAnotherRailFlyoutOpened` on other users' components and mutates their fields outside their dispatcher. Not a data leak; a cross-user behavioral coupling and a thread-safety defect. | `src/Components/Navigation/SUINavGroup.Rail.cs:42,54,85-95` |
| S3 | Medium | The icon validator blocks `url(` only inside `style`. `mask="url(https://…)"` or `fill="url(//…)"` pass, and `&` is not rejected, so an entity-encoded `url(` passes the style check. Result is a remote fetch, not script. The comment claiming no remote fetch is possible is false, and the hostile-fragment test list has no such case. | `src/Components/DataDisplay/SUIIconMarkup.cs:228-252` |
| S4 | Medium | Nine components call JS from `OnAfterRenderAsync` without a guard, and two modules dereference a root that can be null after navigation. A navigation race can end the circuit. `SUIMenu`, `SUIPopup`, `SUIContextMenu` and `SUITabs` already do this correctly. Runtime unverified. | `SUITooltip.razor:180-192`, `SUIDialogHost.razor.cs:46-70`, `SUIDrawer.razor.cs:80-96`, `SUISlidingTabs.razor:146-162`, `SUITable.razor.cs:166-181` |
| S5 | Low | `SUILoadingButton` renders `target` without `rel` and keeps `href` while disabled or loading. | `src/Components/Actions/SUILoadingButton.razor:26-30` |
| S6 | Low | `PackageValidationBaselineVersion` is `2.26.918.1935`, ten weeks behind the latest stable tag. | `src/Sufficit.Blazor.UI.csproj:62` |
| S7 | Low | No NuGet lock file, floating SDK and Node versions, unlocked `npx lighthouse` tree. | `.github/workflows/build.yml:459` |

Verified solid: no `innerHTML`, `eval`, network call, storage or `window` global in any module; every `DotNetObjectReference` disposed; all 17 `DisposeAsync` tolerate a dead circuit; services scoped; actions pinned by SHA; OIDC publishing with no stored secret; generated CSS byte-verified against sources; the package is installed into a generated app and exercised over HTTP before push.

### 3.2 Correctness

| Id | Severity | Finding | Where |
|---|---|---|---|
| C1 | High | Rail trigger: `pointerenter` opens, `focusin` opens, `click` toggles. On touch a tap is expected to end closed. Runtime unverified. | `src/Components/Navigation/SUINavGroup.razor:10-19` |
| C2 | High | Autocomplete: typing new text without choosing an item leaves the previous `Value` (and the hidden form input) while the box shows the new text. Only an empty query clears the value. | `src/Components/Forms/SUIAutocomplete.razor.cs:224-238` |
| C3 | High (static SSR) | The switch thumb is driven by `.sui-switch--on`, not `:checked`, so it does not move without a re-render. The checkbox already uses `:checked`. | `src/styles/sui-shared-switch.css:34-36` |
| C4 | Medium | A second dialog completes the first with `null` and replaces it. Selecting text and releasing on the backdrop dismisses. No scroll lock. | `src/Components/Overlays/SUIDialogHost.razor.cs:83-87` |
| C5 | Medium | Without a `SUIDialogHost` on the page `ConfirmAsync` never completes; without a snackbar host messages are dropped; an unknown icon name draws a circle. All silent. | `src/Services/SUIDialogService.cs:68-73`, `SUIIcon.razor:115` |
| C6 | Medium | `SUISelect` converts text item values on select but does not match them for display, so the trigger shows the placeholder. | `src/Components/Forms/SUISelect.razor.cs:159-161` |
| C7 | Medium | A nullable numeric `SUITextField` cannot be cleared; `datetime-local` renders blank. | `SUITextField.razor.cs:319-323`, `SUITextField.Temporal.cs:8-12` |
| C8 | Medium | `SUITabs` writes its own `ActiveIndex` parameter, so a one-way value snaps back on parent re-render. Eight components write their own parameters. | `src/Components/Navigation/SUITabs.razor:66,112` |
| C9 | Medium | An out-of-range page shows an empty table while the pager displays a clamped page. | `SUIDataTable.razor.cs:79-104`, `SUIPagination.razor:111` |
| C10 | Medium | "Today" in the date field is the server clock, not the user's. | `src/Components/Forms/SUIDateField.razor.cs:114` |
| C11 | Medium | `--sui-primary` is used and defined nowhere (artwork gradient stop); `--sui-shadow` likewise in the popup. Ten tokens are referenced without a definition. Visual effect unverified. | `src/styles/sui-artwork.css:29`, `SUIPopup.razor.css:15` |

Verified solid: no `async void`, no timers, exactly one static mutable member in the library (S2); stale-response and cancellation handling correct in autocomplete, data table and async validators; invariant culture throughout numeric, date and form values.

### 3.3 Accessibility (WCAG 2.2 AA, APG)

| Id | Severity | Finding | Where |
|---|---|---|---|
| A1 | High | A clickable chip sets `aria-label="Selecionar"` on its button, replacing the visible chip text for assistive technology (2.5.3 Label in Name, 4.1.2). 510 chip usages across consumers. | `src/Components/DataDisplay/SUIChip.razor:9,64` |
| A2 | High | The date field trigger is labelled by the label element only, so the selected date is not part of its accessible name. | `src/Components/Forms/SUIDateField.razor:21-22` |
| A3 | High | Sliding tabs hide every label on coarse pointers and under 600 px, including tabs that have no icon, which leaves blank tabs. | `src/Components/Navigation/SUISlidingTabs.razor.css:124-128` |
| A4 | Medium | Light-theme control border `#cbd5e1` on `#ffffff` is 1.48:1 (1.4.11 requires 3:1). Open since September. | `src/styles/sui-foundations.css:62` |
| A5 | Medium | Tooltip cannot be dismissed with Escape and cannot be hovered (1.4.13). Open since September. | `src/Components/Overlays/SUITooltip.razor.js:213-284` |
| A6 | Medium | Choice card focus ring is 1.55:1. | `src/Components/Forms/SUIChoiceCard.razor.css:60-63` |
| A7 | Low | The field shell diverged: `role="alert"` on the error in some controls and not in others. | `SUICheckbox.razor:43` vs `SUITextField.razor:110` |

Verified solid: label, `aria-describedby`, `aria-invalid` and `aria-errormessage` wiring consistent across fields; tabs and the date grid follow the APG keyboard model; reduced motion handled centrally; 44 px coarse-pointer targets; notifications pause on hover and focus; shipped text palettes pass AA.

The pattern worth noting: axe and Lighthouse 1.0 are both green on this revision, and A1 to A6 pass straight through them. Automated gates measure presence of names and roles, not whether the name is the right one.

### 3.4 Architecture and tests

| Id | Severity | Finding | Where |
|---|---|---|---|
| T1 | High | The 76 `ShowcaseBrowserTests` are ignored unless `SUI_SHOWCASE_URL` is set. Only `pages.yml` sets it, on Chromium. `publish.yml` gates on `build.yml` alone, so half the browser suite does not gate a release. | `tests/Sufficit.Blazor.UI.BrowserTests/ShowcaseBrowserTests.cs:15-17` |
| T2 | Medium | Theme tokens are published on `:root,.sui-root[data-sui-theme]`, so a nested or scoped provider overwrites the whole document. | `src/Themes/SUIThemeCssWriter.cs:44` |
| T3 | Medium | No localization system: about 70 pt-BR parameter defaults, 3 English ones, and literals that cannot be overridden. | `SUISnackbarHost.razor:14`, `SUIAlert.razor:16`, `SUIConfirmDialog.razor:10-11`, `SUICopyToClipboard.razor:94-105`, `SUITableSortLabel.razor:57-65` |
| T4 | Medium | The XML documentation gate does not see Razor `@code` blocks: roughly 256 public members are undocumented (regex estimate). | `src/Sufficit.Blazor.UI.csproj:64` |
| T5 | Medium | Parameter naming is split (`ColorValue`/`ToneValue` vs `Color`/`Tone`) and a test forbids the natural names. Closed sets are still strings in `SUIDrawer`, `SUIAppBar`, `SUIContainer`. | `PublicApiCompatibilityTests.cs:11-52` |
| T6 | Low | The file budget allows 450 lines; the workspace rule is 400. `SUISelect.razor.cs` is 422 and `SUIAutocomplete.razor.cs` is 413. Seven files hold several types. | `src/Components/Forms/` |
| T7 | Low | No trimming or AOT annotations. No static SSR, Auto render-mode or RTL tests. No coverage collection. `scripts/tests/tabs-interop.test.mjs` is never run. | APPENDIX-ARCHITECTURE-LIBRARY-DESIGN.md §8 |

## 4. Market comparison (observed 2026-12-01)

Sources for every number are in the two market appendices.

### 4.1 Open source

| Library | Latest stable | License | Stars | NuGet downloads | Main CSS (raw) | Static SSR | Agent tooling |
|---|---|---|---|---|---|---|---|
| MudBlazor | 9.14.0 | MIT | 10,677 | 44.1 M | 623 KB | not supported | `AGENTS.md` only |
| Radzen | 13.4.1 | MIT, paid Pro | 4,394 | 23.9 M | about 820 KB per theme | interactive required | `llms.txt`, paid MCP |
| Fluent UI Blazor v5 | 5.1.0 | MIT | 4,862 | 4.9 M | 172 KB plus 447 KB JS | interactive required | MCP, skills |
| Blazorise | 2.4.4 | commercial, source available | 3,538 | 7.5 M | 30 KB plus about 300 KB provider | interactive required | MCP |
| Ant Design Blazor | 1.6.2 (June) | MIT | 6,185 | 2.9 M | 551 KB | unverified | MCP |
| BootstrapBlazor | 11.2.0 | Apache-2.0 | 4,982 | 6.0 M | 558 KB | unverified | `llms.txt` |
| bit BlazorUI | 10.7.0 | MIT | 1,383 | 0.75 M | 1,327 KB | claims prerender | MCP |
| Blazor Blueprint | 4.2.0 | Apache-2.0 | 710 | 0.22 M | 163 KB | interactive required | MCP, `llms.txt` |
| **SUI** | 2.26.1123.1457 | MIT | 0 | internal | **65 KB** | partial, untested | **none** |

### 4.2 Commercial

| Suite | Version | Price per developer per year | Components (vendor claim) | Notes |
|---|---|---|---|---|
| Telerik | 16.0.0 | $749 to $1,249 | 120+ | VPAT per release, MCP and WebMCP, no static SSR |
| Syncfusion | 35.x | $1,199 (free community license under limits) | 145+ | Weekly patches, MIT toolkit of about 17 controls |
| DevExpress | 26.1.6 | $1,099.99 | 70+ | RTL only as preview |
| Infragistics | n/a | $1,399 to $2,399 | 90+ | MIT lite package with 50+ controls |

### 4.3 What the market tells us

- **Agent tooling is standard.** Nine of the open-source libraries reviewed and all four commercial suites ship an MCP server, `llms.txt` or agent skills. SUI ships none, while its largest "user" in practice is AI agents writing Sufficit screens.
- **Static SSR is unsolved everywhere.** No established library claims full support. This is the one axis where a small library can be ahead of the field.
- **Platform-native overlays are a differentiator.** `<dialog>`, `@layer`, container queries, `:has()` and `light-dark()` are Baseline widely available. Popover, `@starting-style`, invoker commands and `@scope` are newly available. Anchor positioning still needs a JS fallback (sources disagree on its status).
- **Accessibility evidence is thin.** Only Radzen and Telerik publish a conformance report. Newcomers compete on axe gates in CI, which SUI already has.
- **Attrition is real.** Blazorise left open source, LumexUI was archived, Ant Design Blazor has had no stable release since June. Owning the library removes that risk.
- **Vendors moved the free line.** Basic controls are now MIT from Infragistics and Syncfusion; paid value is grid, pivot, scheduler, document editors and AI components. Competing on heavy data components is not worth it.

### 4.4 Ranking

For a general-purpose application that needs a full data grid, charts, a scheduler or several languages today: MudBlazor, Radzen and the commercial suites rank above SUI on completeness.

For Sufficit's own applications: SUI ranks first on bundle size (4 to 20 times smaller than every self-contained competitor measured), on delivery gates (no reviewed library combines bUnit, Playwright on three engines, visual baselines, a two-way API baseline and a packaged-consumer smoke test), on strict-CSP support and on supply-chain posture. It ranks last on agent tooling and near the bottom on localization.

## 5. Scores

| Dimension | 2026-09-19 | 2026-12-01 | Justification |
|---|---|---|---|
| Security | 5.0 | **7.5** | Both systemic sinks closed, strict CSP proven, no Critical. Held down by ungated publishing (S1), the cross-circuit static event (S2) and the icon `url(` bypass (S3). |
| Architecture | 5.5 | **7.0** | Component base in place, deprecation debt inventoried and frozen by tests. Field shell and overlay behavior still duplicated, tokens untyped and `:root`-scoped, no localization abstraction. |
| Code quality | 6.0 | **7.5** | Warnings as errors locally and in CI, 1,280 fast tests, correct async and disposal patterns. About 256 undocumented members hidden from the gate, files over the 400-line rule. |
| Accessibility | 5.0 | **6.5** | Strong tooling and solid field wiring. Three High defects in accessible names and labels, two September contrast and tooltip findings still open. |
| Feature completeness | 5.0 | **6.0** | 86 components; upload, context menu, virtualization and audio player added. Grid beyond sort and paging, tree view, date range, multi-select, slider and breadcrumbs absent. |
| Consumer experience | 6.0 | **6.5** | Pre-release channel, compiled catalog examples. Silent setup failures, split parameter naming, pt-BR only, no agent surface. |
| Production readiness | 5.5 | **7.5** | 16 repositories and about 20,000 usages in production, green CI, packaged smoke test. Half the browser suite does not gate release; stale package validation baseline. |
| **Overall** | **5.4** | **6.9** | Simple mean. |

## 6. Architecture improvements, by impact

**I1. Scoped rail coordinator (closes S2).** Replace the static event with a cascaded `SUINavRailScope` owned by the root rail (or a scoped service registered in `AddSufficitUI`). Each group registers with the scope; opening one closes the others through the scope, on the circuit's own dispatcher. Add an architecture test that fails on any `static event` or static mutable field in `src/`. Lands in `src/Components/Navigation/SUINavGroup.Rail.cs`. Small change, no API break.

**I2. Release gate in repository settings (closes S1, T1, S6).** Tag ruleset restricting `v*` creation, required reviewers on the `production` environment, and `publish.yml` depending on the showcase browser job in addition to `build.yml`. Bump `PackageValidationBaselineVersion` automatically in the release script. Operational, except for wiring the showcase suite into the release gate.

**I3. `SUIFieldShell` and `SUIInputBase<T>` (closes A7, C7, part of C2 and C6).** Extract label, helper, error (`role="alert"`), `Optional`, `WarningText`, required marker and id composition from the 7 controls into one component and one base. This is the unfinished half of the September P1.

**I4. Overlay layer on platform primitives (closes C4, A5, S4, enables static SSR).** One `sui-overlay.js` and one scoped `SUIOverlayStack`: dialogs on native `<dialog>` (stacking, focus trap, scroll lock and Escape come from the platform), popovers on the Popover API with `@starting-style`, anchor positioning with the existing JS as fallback, a single guarded interop helper that every component uses. Removes 8 placement implementations. Trade-off: the largest refactor on this list and a visual recapture.

**I5. Accessible-name contract tests (closes A1, A2, A3 and the class behind them).** A bUnit and Playwright contract that computes the accessible name of every interactive component in the catalog and asserts that it contains the visible text. Then fix the three components. This is the gate axe does not provide.

**I6. Token pipeline with a single source (closes T2, C11).** One token file in DTCG format, built into the CSS `:root` block, the C# palette defaults and the dark fallback. A test that fails on any `var(--sui-*)` with no definition. Publish provider tokens on the wrapper only and copy `data-sui-theme` to portals. Raise the control border token to 3:1 (A4, A6).

**I7. `ISUILocalizer` (closes T3).** One service with a pt-BR default resource and override through `IStringLocalizer`; every literal and parameter default goes through it; a test forbids string literals in user-visible positions. Inject `TimeProvider` and take the browser offset for the date field (C10).

**I8. Loud setup failures (closes C5).** `ShowAsync` and `ConfirmAsync` throw or log after a short grace period when no host subscribed; unknown icon names log once in Development and render a visible placeholder; snackbar and toast services do the same.

**I9. Agent surface generated from what already exists.** The repository already has a compiled catalog (`catalog.json`), a public API baseline and XML docs. Generate `llms.txt` and a component manifest from them at build time, publish them with the showcase, and expose them through an MCP server (or a skill in `sufficit-ai-skills`). Given that agents write most Sufficit screens, this is likely the highest return per hour on this list.

**I10. Render-mode matrix.** `HtmlRenderer` tests for static SSR on every form control, `:checked`-driven switch (C3), an Auto sample, and a published table stating which components work without interactivity.

## 7. Insights and opportunities

1. **The library won the internal adoption race.** MudBlazor is gone from all but two repositories. The remaining 116 usages are a small, finite migration that removes the last third-party UI dependency from the workspace.
2. **Usage is extremely concentrated.** Ten components account for most of the 20,000 usages (`SUIButton` 2,970, `SUIText` 2,254, `SUIStack` 1,202, table cells, `SUIAlert`, `SUIItem`, `SUITextField`). A defect or an improvement in those ten reaches every screen; `SUIPopover`, `SUIArtwork`, `SUIFilterScope` and `SUIActionGroup` have one or two usages each and are candidates for removal or consolidation in the major 3 window.
3. **`SUIChip` (510 usages) carries the worst accessibility defect.** One line in one file fixes a High finding everywhere.
4. **Three consumers are pinned to `rc.3`.** The pre-release channel is being used as a delivery channel. Either promote `rc.3` to stable or the channel loses its meaning.
5. **Static SSR is an open field.** No competitor has it. SUI's forms already post through native elements; the remaining work is bounded (I4, I10) and would be a real differentiator for landing and public pages.
6. **A conformance report is cheap here.** The axe and Playwright runs already exist per release; generating a WCAG 2.2 AA report from them puts SUI level with Telerik and Radzen on evidence, which customers increasingly ask for.
7. **Do not chase the data-component race.** Grid filtering and column selection are worth adding because consumers build them by hand today; pivot, scheduler, charts and rich text are better bought or embedded when a product needs them.
8. **The automated gates created a blind spot.** Lighthouse 1.0 and green axe coexist with three High accessibility defects. The next investment in testing should be contract tests on semantics (I5), not more of the same tooling.
9. **The remaining September risk is one line.** S2 has been known for ten weeks and is the only static mutable event in the library. It is the cheapest High finding to close.

## 8. Verdict

**Strengths.** Smallest bundle in the market by a wide margin; zero third-party UI dependencies; validated theme and icon sinks with a browser-proven strict-CSP path; lazy per-component JS with no globals; delivery gates no reviewed competitor matches; OIDC publishing with pinned actions; proven in 16 production repositories.

**Risks that still matter.**
1. Cross-circuit static event in the rail (S2).
2. Ungated publishing to consumers floating on `2.*`, with half the browser suite outside the gate (S1, T1).
3. Accessible-name defects in widely used components (A1 to A3) and two unresolved 1.4.11 and 1.4.13 failures (A4, A5).
4. pt-BR only and interactive only.

**Recommendation.** A new Sufficit application should standardize on SUI. That was not the recommendation in September; the two systemic injection sinks and the missing component base that blocked it are closed, and the remaining risks are bounded and individually small. The exceptions are unchanged: an application that needs a full data grid, charts, a scheduler or a second language today should embed a third-party component for that part rather than wait.

**Roadmap, in the order each step unlocks the next.**
1. **This week, small:** I1 (rail scope), the `SUIChip` label (A1), the control border token (A4), the icon `url(` rule and its tests (S3), `rel` on `SUILoadingButton` (S5), the undefined-token test (C11).
2. **Owner action:** I2 repository settings, and promote or retire `rc.3`.
3. **Next:** I5 accessible-name contract, I8 loud setup failures, I9 agent surface.
4. **Major 3 window:** I3 field shell, I4 overlay layer, I6 token pipeline, I7 localization, I10 render-mode matrix, together with the 23 `[Obsolete]` bridges already planned in [the typography follow-up](../activities/202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md).

With steps 1 to 3 delivered the overall score reaches about 7.5; with the major 3 window, about 8.5, at which point SUI is ahead of the open-source field on every axis except component count.

## Appendix A. Commands run

| Command | Result |
|---|---|
| `dotnet build Sufficit.Blazor.UI.slnx -c Debug` | 0 warnings, 0 errors |
| `dotnet test tests/Sufficit.Blazor.UI.Tests --no-build` | 1,280 passed, 0 failed |
| `gh run list` | main green on Build, CodeQL, Component showcase |
| `gh api repos/sufficit/sufficit-blazor-ui/rulesets` | 0 rulesets |
| `gh api .../environments` | `production`: 0 protection rules |
| `gh api .../branches/main/protection` | no required reviews, `enforce_admins` false |
| NuGet flat container | 46 versions, latest `2.26.1127.2159-rc.3` |
| Usage scan of `.razor` files in `/mnt/sufficit` | about 20,000 `<SUI*` usages in 16 repositories |

## Appendix B. Not verified

- Browser test suites were not run locally (they are green in CI on this revision).
- Findings marked "runtime unverified" were read in code and not reproduced in a browser or with assistive technology: C1, S4, C11, and the remote fetch in S3.
- Themes, Artwork, part of Layout and about a dozen passive display components were not audited for correctness.
- The undocumented-member count in T4 is a regular-expression estimate.
- Market: WebAssembly AOT support per vendor, DevExpress static SSR, Syncfusion's Blazor VPAT, component counts (vendor claims), and whether the European Accessibility Act covers pure B2B applications.
- The advisory check on dependencies was a web search, not an audit-tool run.

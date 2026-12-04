# Open-source Blazor component libraries: market state, December 2026

Observation date for every number in this report: **2026-12-01** (UTC), unless a different date is given.

## How to read this report

- **[API]** = read directly from the GitHub REST API or the NuGet API on 2026-12-01 (stars, releases, commit counts, download totals, publish dates).
- **[PKG]** = measured by me from the latest stable `.nupkg` downloaded from nuget.org (target frameworks, `staticwebassets/` file sizes, declared license and dependencies). Sizes are raw bytes rounded down to KB; "gz" is my own gzip level-9 measurement, not a vendor figure.
- **[REPO]** = read from a file in the repository's default branch (README, csproj, docs sources, file tree).
- **[SITE]** = read from the vendor's website on 2026-12-01. Vendor claims are reported as claims.
- **[PRIOR]** = my prior knowledge, not re-verified today. Treat as weaker.
- **unverified** = I looked and could not confirm, or did not have a readable primary source.

Limits that matter:

- `mudblazor.com` and `www.fluentui-blazor.net` are client-rendered and returned no readable text to the fetcher. For those two libraries I used the repository docs sources instead.
- NuGet "total downloads" are per package ID and are not comparable across libraries that split into many packages (Blazorise, bit, Blazor Blueprint, Havit).
- Component counts are not comparable across vendors: each counts differently (sub-components, providers, utilities). I give the vendor claim and, where I could, a repo-derived count, and say which is which.
- Design kits (Figma) were not verified for any library. Every Figma statement below is **unverified**.
- GitHub code search was used for the CSS anchor-positioning check; it covers default branches only and can miss files.

---

## 1. Comparison table

Stars, downloads and versions: [API]/[PKG], 2026-12-01. "Commits 3 mo" = commits on the default branch since 2026-09-01 [API].

| Library | Latest stable (published) | TFMs in package | License | Stars | NuGet downloads (main pkg) | Commits 3 mo | Vendor component claim | Main CSS shipped (raw / gz) | Main JS shipped | Static SSR stance | AI assist | Tests seen in repo |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| MudBlazor | 9.14.0 (2026-11-16) | net8/9/10/11 | MIT | 10,677 | 44,118,173 | 389 | not stated in README; 137 `Mud*.razor` files in lib [REPO] | 623 KB / 65 KB | 73 KB | "Static rendering is not supported" [REPO] | `AGENTS.md`; MCP is a community extension, no llms.txt | NUnit component tests (bUnit use is [PRIOR], not confirmed in files read), analyzer tests, benchmarks |
| Radzen Blazor | 13.4.1 (2026-11-30) | net9/10/11 | MIT (paid Pro tooling) | 4,394 | 23,888,760 | 717 | 155+ | ~820 KB / ~90 KB per theme file | `Radzen.Blazor.js` (all JS 590 KB incl. extras) | interactive features need an interactive render mode [SITE] | llms.txt (57 KB), hosted MCP (paid, trial) | bUnit + xUnit, trim test projects |
| Fluent UI Blazor | 5.1.0 (2026-11-16) | net8/9/10/11 | MIT | 4,862 | 4,947,254 | 209 | 142+ (MCP docs) | 172 KB / 19 KB | 447 KB / 107 KB (web components module) | "requires interactive rendering" [REPO] | MCP server, AI skills, `AGENTS.md`, AI contribution policy | bUnit + Verify (542 HTML snapshots), Playwright integration |
| Blazorise | 2.4.4 (2026-11-30) | net8/9/10/11 | Source-available, commercial (not OSS) | 3,538 | 7,511,188 | 183 | 90+ core | core 30 KB / 4 KB + provider ~270-308 KB | 668 KB total incl. vendors | interactive render mode required [REPO] | MCP server project in repo, `AGENTS.md` | bUnit, Playwright (NUnit) E2E, analyzer tests |
| Ant Design Blazor | 1.6.2 (2026-06-16) | netstandard2.1, net5-net10 | MIT | 6,185 | 2,948,064 | 44 | not stated; 75 component folders [REPO] | 551 KB / 70 KB (min) | 96 KB | render mode required for interactivity [REPO] | MCP (`AntDesign.Docs.MCP`, via `dnx`) | bUnit-style tests + JS tests |
| Havit Blazor | 4.32.0 (2026-11-25) | net10/11 | MIT (paid Premium blocks/MCP) | 605 | 814,092 | 101 | not stated; 77 `Hx*` in README [REPO] | Bootstrap 238 KB / 30 KB (min) + own | 37 KB | unverified | MCP (Premium), `AGENTS.md`, `.claude/CLAUDE.md` | bUnit + xUnit v3; Playwright only for the AppInsights package |
| BootstrapBlazor | 11.2.0 (2026-12-01) | net6-net11 | Apache-2.0 | 4,982 | 5,969,791 | 240 | not stated; 135 component folders [REPO] | 558 KB / 78 KB | 78 KB bundle + ES modules | unverified | llms.txt (39 KB, Chinese), `AGENTS.md` | bUnit + xUnit, codecov badge |
| Blazor Bootstrap | 4.1.0 (2026-11-26) | net8/9/10/11 | Apache-2.0 | 1,248 | 2,930,354 | 102 | 62 rows in README table [REPO] | 74 KB + 31 KB scoped (needs Bootstrap) | 144 KB + 103 KB editor + pdf.js 1.3 MB | unverified | llms.txt (22 KB) | **no test project found** |
| bit BlazorUI | 10.7.0 (2026-10-25); 11.0.0-pre-26 | net8/9/10 (v11: net10/11) | MIT | 1,383 (monorepo) | 748,318 | 1,172 (monorepo) | "90+" README vs 165 on site | 1,327 KB / 146 KB | 235 KB / 65 KB | renders under static pre-rendering (vendor claim) | MCP at site `/mcp`, analyzers, `CLAUDE.md` | bUnit + MSTest, trimming test projects, MCP tests |
| Blazor Blueprint | 4.2.0 (2026-11-07) | net10 only | Apache-2.0 | 710 | 220,021 | 244 | 149 components, 38 primitives | 163 KB / 24 KB (prebuilt Tailwind, `bb:` prefix) | ES modules; ECharts 1 MB and Quill bundled | interactive render mode required [REPO] | MCP (npm) + llms.txt | bUnit + Verify, public-API baseline, Playwright (Server/WASM/Auto) |
| NeoUI (blazor-shadcn-ui) | 4.5.5 (2026-11-21) | net10 only | MIT | 69 | 22,425 | 75 | 137+ | 169 KB / 24 KB | 389 KB total | unverified | `CLAUDE.md` | browser test hosts, compatibility tests |
| Lumeo | 5.17.0 (2026-11-22) | net8/10 | MIT | 24 | 46,070 | 307 | 169 | 106 KB + 358 KB utilities | 401 KB / 113 KB | unverified | MCP (npm), skills, PublicAPI files | claims 9,100+ tests; PublicAPI analyzers |
| TabBlazor | 0.6.0 stable is stale; 1.7.86-beta (2026-11-25) | net10 (beta) | MIT | 568 | 126,966 | 151 | not stated | Tabler CSS 377 KB (stale stable pkg) | small | unverified | `CLAUDE.md`, `AGENTS.md` | bUnit + xUnit, Playwright e2e config |
| LumexUI | 2.4.0 (2026-06-21), **archived** | net8/9 | MIT | 525 | 27,410 | 5 | n/a | Tailwind (no CSS in pkg) | 68 KB | n/a | llms.txt | bUnit project |
| MASA Blazor | 1.11.9 (2026-01-21) | net6-net9 | MIT (per nuspec) | 1,329 | 1,306,654 | 1 | n/a | 568 KB / 67 KB | 132 KB | n/a | none seen | test project present |

Sources for the table: GitHub API (`/repos/{owner}/{repo}`, `/releases`, `/commits`), NuGet search API (`https://azuresearch-usnc.nuget.org/query?q=packageid:<id>`), NuGet flat container (`https://api.nuget.org/v3-flatcontainer/<id>/<version>/<id>.<version>.nupkg`), and the repositories and sites listed in section 6.

---

## 2. Per-library findings

### 2.1 MudBlazor

- **Version and cadence** [API]: v9.14.0 on 2026-11-16. v9.0.0 on 2026-02-19; fourteen minors in about nine months, roughly one every two to three weeks. 164 stable versions on NuGet [PKG]. Nightly builds exist [REPO].
- **.NET** [REPO][PKG]: net8.0, net9.0, net10.0, net11.0. Support table in README: 7.x ended Jan 2026, 8.x "Limited Support", 9.x "Full Support".
- **License / backing**: MIT; authors "Garderoben, Henon and Contributors" [PKG]. Community project, no company. 10,677 stars, 1,714 forks, 573 open issues [API]. 44.1 M NuGet downloads, the largest in this set [API].
- **Components**: README gives no count. Repo has 84 component folders and 137 `Mud*.razor` files in the library [REPO]. Standouts by repo/release notes: MudDataGrid (server data with CancellationToken, editing), MudChart (v9 "Chart Type Unification + 2 New Charts"), MudStepper, MudTreeView. v9 removed MudChat ("redirect to MudX") [API, v9.0.0 notes]. No scheduler or rich-text editor in core (unverified beyond the file tree).
- **Architecture** [REPO][PKG]: "written entirely in C#, no JavaScript allowed (except where absolutely necessary)". One CSS file, `MudBlazor.min.css`, 623 KB raw / 65 KB gz; one JS file, 73 KB / 18 KB gz. 131 `.scss` files in the tree. Runtime theming through `MudThemeProvider` (v9 renamed `ObserveSystemThemeChange` to `ObserveSystemDarkModeChange`). v9 moved many inputs to an internal `ParameterState` pattern and to `TimeProvider`.
- **Render modes** [REPO]: README states "Static rendering is not supported". Static SSR is covered only by a third-party package (`Extensions.MudBlazor.StaticInput`) per web search. `IsTrimmable=true` in the csproj; no `IsAotCompatible` flag found.
- **Accessibility**: no WCAG statement or VPAT found in README; **unverified** beyond that. RTL and Localization have dedicated docs pages in the repo.
- **API stability** [REPO][API]: major versions carry long breaking-change lists (v9.0.0 lists 50+ items, including "Remove all code marked obsolete/deprecated"). A Roslyn analyzer package with code fixes ships migration hints (`MUD0002`, "MigrationHints" docs page and test catalog).
- **Testing** [REPO]: NUnit (`NUnit3TestAdapter`, AwesomeAssertions, coverlet in `MudBlazor.UnitTests.csproj`); that the component tests run on bUnit is [PRIOR], I did not confirm the package reference in the files I read. 235 test files matched in the unit-test project; separate analyzer tests, generated docs tests, a benchmarks project and a "UnitTests.Viewer" app. No Playwright or image-snapshot infrastructure found in the tree.
- **AI assist**: `AGENTS.md` for contributors [REPO]. No llms.txt (404). The only MCP reference in the repo is a community extension image (`mcbodge.mudmcp`) on the extensions page.
- **2026**: v9 (Feb), .NET 11 target added. No published v10 roadmap found (**unverified**).

### 2.2 Radzen Blazor Components

- **Version and cadence** [API]: 13.4.1 on 2026-11-30. Four majors in 2026: 10.0.0 (2026-03-12), 11.0.0 (2026-06-24), 12.0.0 (2026-09-30), 13.0.0 (2026-11-10). Twelve releases between 2026-11-02 and 2026-11-30; 1,098 stable versions on NuGet. README: "we ship as soon as new features are ready".
- **.NET** [API][PKG]: net9.0, net10.0, net11.0. 13.0.0 dropped .NET 8 ("applications on .NET 8 stay on 12.2.0").
- **License / backing** [REPO][SITE]: MIT, Radzen Ltd. Free for commercial use, "no license key and no registration". Paid: Radzen Blazor Pro at $799/year and Team at $1,999/year (Studio IDE, premium themes Material 3 / Fluent / Zen, UI blocks, MCP, support with 24 h / 16 h response). 4,394 stars, 16 open issues [API]. 23.9 M downloads.
- **Components** [REPO][SITE]: "155+ native components". DataGrid, Scheduler, Gantt, PivotDataGrid, an Excel-like Spreadsheet with formulas and XLSX import/export, "30+ chart types drawn in C# as SVG with no JavaScript charting library", HTML editor, SSRS viewer. AI features on top of the grid and charts: AI Assistant, AI Highlight, Semantic Search, AI Column, Chart AI Insights; the package depends on `Microsoft.Extensions.AI` [PKG].
- **Architecture** [PKG][REPO]: each theme is a full standalone stylesheet of about 820 KB raw / 90 KB gz (`material.css`, `standard.css`, dark and `-base` variants); the package carries 16.3 MB of CSS across all themes. 130 `.scss` files. "Full CSS variable customization and a built-in theme service for runtime switching". JS: `Radzen.Blazor.js` plus extras, 590 KB in total across all JS files.
- **Render modes** [SITE]: "All interactive features of the Radzen Blazor components require interactivity"; `<RadzenComponents @rendermode="InteractiveAuto" />` for Dialog, Notification, ContextMenu and Tooltip. No list of components that work in static SSR. Trimming: `IsTrimmable=true`, `EnableTrimAnalyzer=true`, and dedicated `TrimTest` / `TrimRuntimeTest` projects [REPO].
- **Accessibility** [SITE]: the strongest written posture in this set. Claims WCAG 2.2, theme colours WCAG AA, a downloadable VPAT in ITI VPAT 2.5Rev INT format covering Section 508, EN 301 549 and WCAG; ARIA per the APG. High-contrast swatches are a premium feature. RTL is a demo option.
- **API stability**: frequent majors, each with a short breaking-change list in the release notes (13.0.0: one breaking change). An `Api.Generator` project exists [REPO]. No analyzer package found.
- **Testing** [REPO]: bUnit + xUnit, 538 `.cs` files under the test project. No Playwright or visual tests found.
- **AI assist** [SITE]: llms.txt (57 KB) with per-page `.md` endpoints; a `.well-known/mcp/server-card.json` in the demo host; cloud-hosted MCP (50 free requests over 15 days, then Pro/Team).
- **2026**: Gantt, PivotDataGrid, Spreadsheet, AI components, .NET 11 with `ValidateAsync` support.

### 2.3 Microsoft Fluent UI Blazor (v5)

- **Version and status** [API][PKG]: **v5.0.0 went stable on 2026-09-28** (NuGet 2026-09-25), 5.0.1 on 2026-10-14, 5.1.0 on 2026-11-16. v4 ended at 4.14.5 (2026-09-28). The `archive-v4` README says v4 "is no longer supported and will receive security updates only". v5 development moved from `dev-v5` to `dev`.
- **.NET** [PKG]: net8.0, net9.0, net10.0, net11.0.
- **License / backing**: MIT, authors "Microsoft" [PKG]. 4,862 stars, 46 open issues, 209 commits in three months [API]. 4.9 M downloads for the main package.
- **Components**: "142+" per the MCP docs [REPO]; 99 top-level `Fluent*.razor` components by my tree count. FluentDataGrid (with EF and OData adapters), a Charts test area in the repo, FluentLayout, FluentField, Wizard, drag-and-drop containers, ProfileMenu (5.1). No scheduler; editor **unverified**.
- **Architecture (v5 rewrite)** [REPO]:
  - Wraps the official Fluent UI Web Components (Fluent 2). The JS module is the heaviest part: `lib.module.js` 447 KB raw / 107 KB gz, loaded automatically as a library initializer. Collocated per-component scripts are written in TypeScript.
  - CSS: one bundle of 172 KB raw / 19 KB gz plus a 6 KB `reboot.css`. Scoped CSS is **disabled** (`DisableScopedCssBundling`, `ScopedCssEnabled=false`), so `::deep` selectors are no longer needed.
  - `FluentComponentBase` now requires a `LibraryConfiguration`; a root `FluentProviders` component supplies cascading values.
  - `FluentField` is the standard wrapper for label, message and hint; `FluentValidationMessage<T>` was removed. `FluentTextField` became `FluentTextInput`.
  - Theming is token-based: one Brand colour generates a 16-step ramp "that passes contrast checks", using the same algorithm as the Fluent Theme Designer; Teams light/dark themes included. v4's `DesignTokens.Reference` parameter was removed.
- **Render modes** [REPO]: "Fluent UI Blazor requires interactive rendering. Ensure your app is not using static rendering". `IsTrimmable=true`, `IsAotCompatible=true`, `EnableTrimAnalyzer=true` in the csproj, the only library here with all three.
- **Accessibility**: 5.1.0 notes list screen-reader fixes (paginator announcements, wizard step state, `aria-expanded` on grid hierarchy). No VPAT or WCAG level found for the Blazor library (**unverified**). CSS anchor positioning appears in the tooltip and menu code (code search, 5 hits).
- **API stability** [REPO]: a per-component migration guide set for v4 to v5 (Accordion, Button, DataGrid, Select, Layout, Drag and more).
- **Testing** [REPO]: bUnit with xUnit v3; 542 `.verified.razor.html` markup snapshots (Verify); a separate Playwright integration project; MCP server tests; template validation.
- **AI assist** [REPO]: first-party MCP server (official C# SDK 2.x, MCP spec 2026-07-28) with tools, resources and prompts; downloadable "AI Skills"; `AGENTS.md`, Copilot instructions; an "AI contribution policy and declaration workflow" added in 5.1.0.
- **Templates** [REPO]: `Microsoft.FluentUI.AspNetCore.Templates` (`fluentuiblazorwasm`, Aspire starter, MAUI Hybrid). Figma: **unverified**.

### 2.4 Blazorise

- **Version and cadence** [PKG][SITE]: 2.4.4 on 2026-11-30. **2.0 "Velebit" on 2026-02-11**; 2.4.0 on 2026-10-14. GitHub Releases are not used (last entry 2020); NuGet is the source of truth.
- **.NET** [PKG]: net8.0-net11.0. The 2.0 notes say .NET 8 will be dropped after its LTS ends.
- **License** [REPO][SITE]: **not open source**. README calls it "source-available"; `LICENSE.md` points to a commercial SLA PDF; the package depends on `Blazorise.Licensing`. History per vendor posts: MIT, then Apache 2.0 with a revenue threshold (2021), per-developer plans (2022), commercial licence required for all organisations (2023). Today: the **Community licence "has been retired"** (no new applications or renewals; discontinuation date not stated). Plans: Indie EUR 149/year (one project, revenue under EUR 25,000), Professional EUR 590/year per developer, Enterprise EUR 990/year per developer. Unlicensed evaluation has no time limit but some components cap displayed items.
- **Components** [SITE]: "90+ Core UI components"; DataGrid, Charts (Chart.js 4), PivotGrid, Gantt, Scheduler (unverified in this pass), RichTextEdit, Markdown, Reporting.
- **Architecture** [REPO][PKG]: provider model, one component API over Bootstrap 4/5, Tailwind CSS 4, Bulma, Material, Ant Design, Fluent 2. Core `blazorise.min.css` 30 KB / 4 KB gz plus a provider stylesheet (`blazorise.bootstrap5.min.css` 308 KB / 30 KB gz; `blazorise.tailwind.min.css` 271 KB / 39 KB gz). JS as auto-loaded ES modules; 668 KB in the core package including vendor libraries (autoNumeric 205 KB, inputmask 138 KB). Source generators (`Blazorise.Generator`) in the repo.
- **Render modes** [REPO]: pages need an interactive render mode. Static SSR and AOT: **unverified**.
- **Accessibility** [SITE]: typed `AriaInvalid` / `AriaDescribedBy` derived from validation state; consistent ARIA on accordions, modals, tabs, toasts (2.0). No WCAG level or VPAT found. RTL supported per README.
- **API stability**: 2.0 was a deliberate consistency break (`TextEdit` to `TextInput`, unified `Value`/`ValueChanged`). It shipped with `Blazorise.Analyzers` and a **migration CLI** with dry-run and backups.
- **Testing** [REPO]: bUnit + xUnit, Playwright (NUnit) E2E project, analyzer tests.
- **AI assist** [REPO]: `Blazorise.Docs.Mcp` server project, `AGENTS.md`. No llms.txt (404).

### 2.5 Ant Design Blazor

- **Version** [API][PKG]: stable 1.6.2 on 2026-06-16; a `1.6.3-dotnet11.rc3` prerelease on 2026-10-29. The NuGet "latest" including prerelease is a `2.0.0-nightly` build dated May 2025, so no v2 stable exists. 44 commits in three months, the lowest among the active majors.
- **.NET** [PKG]: netstandard2.1 and net5.0 through net10.0 in 1.6.2 (net11 in the repo csproj). README still mentions .NET Core 3.1 and IE 11.
- **License / backing**: MIT, author "James Yeung"; community project with donation appeals. 6,185 stars, 339 open issues. 2.9 M downloads.
- **Components**: 75 component folders [REPO]. Table, Tree, Transfer, Form; charts are a separate project. Follows Ant Design v4 styling; the "Ant Design v5 preparation" issue (#2870) is closed with last update 2024-08-30, and v5 styling status is **unverified**.
- **Architecture** [PKG]: Less-based CSS; `ant-design-blazor.min.css` 551 KB / 70 KB gz, plus dark, compact, aliyun and "variable" (CSS-variable) builds. JS 96 KB. Source generators project present.
- **AI assist** [REPO]: `AntDesign.Docs.MCP` (stdio, run through `dnx`, needs .NET 10+), with four tools.
- **Accessibility, static SSR, AOT**: no statements found (**unverified**).

### 2.6 Havit Blazor

- **Version** [API][PKG]: 4.32.0 on 2026-11-25; about two releases a month; 4.0.0 dates from 2023-06-05, so the 4.x major has held for 3.5 years.
- **.NET** [PKG]: net10.0 and net11.0 only.
- **License / backing** [SITE]: MIT core, "can be used in commercial projects without restrictions"; HAVIT (Czech company), led by MVP Robert Haken. **Premium** tier: UI blocks with source, priority support, enterprise project source and the **MCP server** (pricing not listed). GitHub Sponsors.
- **Components**: 77 `Hx*` entries in README [REPO]. HxGrid, HxAutosuggest, HxSearchBox, HxInputDate / DateRange, HxInputTags, HxFilterForm; "Smart" AI components package. No charts or scheduler seen.
- **Architecture** [PKG]: Bootstrap 5.3 shipped inside the package (238 KB / 30 KB gz min, LTR and RTL builds), 37 KB of JS in total. Theming is Bootstrap's.
- **Testing** [REPO]: bUnit + xUnit v3 across four test projects; Playwright only for the ApplicationInsights package.
- **AI assist**: MCP project in repo (Premium on site), `AGENTS.md`, `.claude/CLAUDE.md`, indexed on Context7 and DeepWiki [SITE]. No llms.txt (404).
- **Static SSR, accessibility statement**: **unverified** today.

### 2.7 BootstrapBlazor

- **Version** [API][PKG]: 11.2.0 on 2026-12-01. Major version follows .NET: 10.0.0 on 2025-11-12, 11.0.0 on 2026-10-08. 695 stable versions; several releases a month.
- **.NET** [PKG]: net6.0 through net11.0, the widest range here.
- **License / backing**: Apache-2.0; author Argo Zhang; .NET Foundation project badge in README. 4,982 stars, 4 open issues. 6.0 M downloads. Docs and llms.txt are Chinese-first.
- **Components**: 135 component folders in core [REPO], plus many satellite packages (UniverSheet, EmbedPdf, Html2Pdf, and device/industrial packages such as Modbus). Table is the flagship.
- **Architecture** [PKG]: `bootstrap.blazor.bundle.min.css` 558 KB / 78 KB gz (Bootstrap bundled; RTL variant), JS bundle 78 KB plus per-component ES modules; bundles Floating UI for positioning. A Sass test project exists.
- **Testing** [REPO]: bUnit + xUnit (309 `.cs` files), localization tests, docs tests, codecov badge.
- **AI assist**: llms.txt with one file per component, `AGENTS.md`, Copilot instructions.
- **Accessibility, static SSR, AOT**: **unverified**.

### 2.8 Blazor Bootstrap (vikramlearning)

- **Version** [API][PKG]: 4.1.0 on NuGet 2026-11-26 (GitHub release tag still v4.0.0, 2026-08-30). The gap from 3.5.0 (2025-11-23) to 4.0.0 was nine months.
- **.NET** [PKG]: net8.0-net11.0. 4.0.0 dropped .NET 6.
- **License / backing**: Apache-2.0, single maintainer (Vikram Reddy). 1,248 stars, 199 open issues. 2.9 M downloads.
- **Components**: 62 rows in the README table. Grid, PdfViewer, a built-in RichTextEditor "with no third-party dependency" (4.0), Sidebar, SortableList. **Charts were moved out** to `BlazorExpress.ChartJS` in 4.0, a breaking change.
- **Architecture** [PKG]: `blazor.bootstrap.css` 74 KB plus a 31 KB scoped bundle (so it does use CSS isolation); requires Bootstrap separately. JS 144 KB core, 103 KB editor, pdf.js about 1.3 MB.
- **Testing**: no test project in the repository tree. This is the clearest health gap in the established group.
- **AI assist**: llms.txt (22 KB).

### 2.9 bit BlazorUI (bit platform)

- **Version** [API][PKG]: stable 10.7.0 on 2026-10-25; 11.0.0 prereleases through `pre-26` on 2026-11-30. Roughly monthly stables.
- **.NET** [PKG][REPO]: 10.7.0 has net8/9/10; the repo targets net10/net11 for v11 and the site says ".NET 10.0 or later".
- **License / backing**: MIT, "bit platform". 1,383 stars on the monorepo; 1,172 commits in three months across the monorepo (not all BlazorUI).
- **Components**: README says "90+"; the site lists **165 in 14 categories**, of which 42 are in an "AI" category, 32 "Extras" and 6 "Legacy". Extras include DataGrid, Chart, PdfViewer, RichTextEditor, Map, FullCalendar.
- **Architecture** [PKG][SITE]: `bit.blazorui.css` 1,327 KB / 146 KB gz, the largest CSS file here; JS 235 KB / 65 KB gz plus modules. Vendor size claim: "full suite about 400 KB ... five components add about 50 KB" (appears to describe trimmed/compressed delivery; not reproduced by me). Four design systems (Fluent, Fluent 2, Material, Cupertino) driven by CSS variables; a theme factory derives palettes from one brand colour. Source generators and an analyzers project in the repo.
- **Render modes** [SITE]: components "render unchanged under WebAssembly, Server, Hybrid (MAUI), and static pre-rendering". `IsTrimmable=true`; nine trimming test projects.
- **Bheadless** [REPO]: a new **headless primitives** package from the same team. Unstyled components exposing `data-*` and ARIA state, own positioning engine ("no Popper / Floating UI dependency"), layered dismissal, focus scopes, portals. Ships `Bit.Bheadless.Testing`, a bUnit-based accessibility toolkit (ARIA rule engine, accessible-name and focus-order checks). Targets .NET 10 and 11. Version and download numbers not collected (**unverified**).
- **AI assist**: the docs site is itself the MCP endpoint (`/mcp`), with breaking-change and setup resources; `CLAUDE.md` in `src/BlazorUI`.

### 2.10 Newer entrants (shadcn-style, Tailwind, headless)

**Blazor Blueprint** (`blazorblueprintui/ui`) is the clear leader of this group.
- 710 stars; 220,021 downloads for Components; Apache-2.0; single author (Mathew Taylor) [API][PKG]. First NuGet version 2.0.0 on 2026-02-02; 3.0.0 on 2026-02-17; 4.0.0 on 2026-09-19; 4.2.0 on 2026-11-07. Three majors in under ten months, with `V3-` and `V4-MIGRATION-GUIDE.md`.
- **net10.0 only**: "v4 drops .NET 8 and .NET 9 support".
- Site claims 149 components, 38 primitives, 65 "blueprint" page templates. Scheduler, DataGrid with cell and batch editing, Gantt and pivot grid (4.1), 14 chart types on Apache ECharts, rich text on Quill.
- Two layers: `BlazorBlueprint.Primitives` (headless, 286 KB of ES-module JS including vendored Floating UI and Sortable) and `BlazorBlueprint.Components` (styled).
- Styling: **prebuilt Tailwind CSS, no Node or Tailwind setup**; every utility is prefixed `bb:` and "kept in its own cascade layer"; shadcn/tweakcn theme variables work as-is. `blazorblueprint.css` is 163 KB / 24 KB gz.
- RTL via logical properties and a `BbDirectionProvider`; all chrome strings through `IBbLocalizer`.
- Requires an interactive render mode.
- Tests: bUnit + Verify, **public-API surface baselines** (`*.ApiSurfaceMatchesBaseline.verified.txt` for Components, Primitives, PdfViewer), and a Playwright suite across Server, WebAssembly and Auto in Chromium and WebKit.
- AI: MCP server on npm (README: 15 tools, 180+ docs; site: 11 tools, 100+ docs; the two disagree) and llms.txt with a single consolidated `llms-full.txt`.
- Distribution is NuGet, not copy-paste.

**NeoUI / blazor-shadcn-ui** (`jimmyps`): 69 stars, 22,425 downloads, MIT, net10 only, 4.5.5 on 2026-11-21. Claims 137+ components. Same prebuilt-CSS idea (169 KB). README text is near-identical to Blazor Blueprint's; lineage **unverified**.

**Lumeo** (`Brain2k-0005`): 24 stars, 46,070 downloads, MIT, net8/net10, 5.17.0 on 2026-11-22 (five releases in two days around that date). Claims 169 components and 9,100+ tests. Notable practices: `PublicAPI.Shipped/Unshipped.txt` per package, a CLI with `add`, `diff` and a full **`eject`** to source, OKLCH tokens, MCP on npm, a published agent skill. Star count is very low for the claimed scope; treat maturity as unproven.

**Blaizio**: 47 stars, MIT, v0.3.7 on 2026-12-01, 407 commits in three months. The purest shadcn model: `Blaizio.Base` (headless primitives, NuGet) plus 73 styled components **copied as source by a `dotnet` CLI from a registry**; Tailwind v4 through the standalone binary (no Node); 8 styles and 16 palettes; "an axe gate in CI over every component family in light and dark"; the CLI exposes an MCP command. Download numbers not found under the ID I tried (**unverified**).

**Blazix** (`HGCollier`): 8 stars, MIT, v0.4.0 on 2026-11-26, first release 2026-11-21. Headless primitives on NuGet plus a `dnx Blazix.Cli add` copy-in flow. Honest accessibility note: aims for WCAG 2.2 AA, "hasn't been tested with screen readers ... and it hasn't been audited".

**simple/ui** (`Sysinfocus`): 192 stars, last push 2025-08-08, net8 only, NuGet 0.0.3.5 (2026-01-10). Effectively stalled.

**LumexUI**: **discontinued**. Announcement on 2026-10-10, repository archived on 2026-11-01, v2.4.0 final. 525 stars, 27,410 downloads. A Tailwind library with a single maintainer that reached v2 and still ended; relevant as a sustainability data point.

**TabBlazor** (Tabler): 568 stars, MIT, active (151 commits in three months), but the only non-prerelease on NuGet is 0.6.0 (net6); everything current is `-beta` (1.7.86-beta, 2026-11-25) and requires .NET 10. Has Playwright e2e config and bUnit tests.

**MASA Blazor**: last stable 1.11.9 on 2026-01-21, one commit since September. Dormant.

**Flowbite Blazor**: 115 stars, 0.2.6-beta (2026-01-26), 8 commits since September. Slow.

---

## 3. Cross-cutting observations

### 3.1 Styling delivery and size

Measured from the packages [PKG], main stylesheet, raw / gzip:

| Library | Main stylesheet | Notes |
|---|---|---|
| Blazorise core | 30 KB / 4 KB | plus a 270-308 KB provider stylesheet |
| Blazor Bootstrap | 74 KB + 31 KB scoped | Bootstrap not included |
| Lumeo | 106 KB | plus 358 KB of utilities |
| Blazor Blueprint | 163 KB / 24 KB | prebuilt, prefixed Tailwind |
| Fluent UI Blazor v5 | 172 KB / 19 KB | plus 447 KB of web-component JS |
| Ant Design Blazor | 551 KB / 70 KB | |
| BootstrapBlazor | 558 KB / 78 KB | Bootstrap bundled |
| MudBlazor | 623 KB / 65 KB | |
| Radzen | ~820 KB / ~90 KB | per theme |
| bit BlazorUI | 1,327 KB / 146 KB | |

A self-contained 65 KB bundle for about 86 components is smaller than every self-contained library measured here. The closest are Fluent v5 (172 KB) and Blazor Blueprint (163 KB), both at roughly 1.1-1.7 KB per claimed component, against about 0.75 KB per component for the in-house figure. This compares raw sizes only and assumes the 65 KB is unminified-or-minified raw, not gzip.

- CSS isolation is **not** the norm for libraries: Fluent v5 turned scoped CSS off on purpose; MudBlazor, Radzen, Ant, bit and Blazorise ship global stylesheets. Blazor Bootstrap and TabBlazor still ship a `.bundle.scp.css`.
- `@layer`: only Blazor Blueprint states it uses a cascade layer for its utilities. Others **unverified**.
- CSS anchor positioning: found only in Fluent v5 (tooltip, menu) and Blazorise by code search. MudBlazor, Radzen, BootstrapBlazor, bit, Blazor Blueprint, Havit and Blaizio returned zero hits; they position overlays in JS (BootstrapBlazor and Blazor Blueprint vendor Floating UI; Bheadless wrote its own engine). CSS-first popover/anchor is therefore **not yet** the baseline, it is a differentiator.

### 3.2 Render modes

No established library claims full static SSR. Written stances: MudBlazor "not supported"; Fluent v5 "requires interactive rendering"; Radzen and Blazorise and Blazor Blueprint require an interactive mode. bit claims rendering under static pre-rendering; Bheadless says primitives "render their initial, accessible markup" during prerendering and need interactivity to respond. Meanwhile the framework is moving the other way: .NET 11 added client-side validation in static SSR, `CacheView`, TempData and session parameters for static SSR, and a QuickGrid whose sort and paging work through the URL without interactivity. A library whose non-interactive components render correctly in static SSR, and that documents which ones do, is ahead of the field.

### 3.3 Accessibility

Only Radzen publishes a VPAT and names WCAG 2.2. Fluent relies on the Fluent 2 web components and ships screen-reader fixes in release notes. The newcomers compete on process instead of certificates: Blaizio gates CI on axe in light and dark; Bheadless ships an accessibility test toolkit; Blazix publishes an explicit "not audited" disclaimer. Automated axe checks in CI are becoming an expected signal.

### 3.4 API stability

- Majors tied to .NET: BootstrapBlazor (10, 11), bit (10, 11). Rapid majors: Radzen (four in 2026), Blazor Blueprint (three in 2026). Long-lived major: Havit 4.x since 2023.
- Migration tooling is now common: MudBlazor analyzers with migration hints and code fixes; Blazorise analyzers plus a migration CLI; bit analyzers; Fluent per-component migration pages; Blazor Blueprint migration guides.
- **Public-API baselines in CI** were found in only two projects, both newcomers: Blazor Blueprint (Verify snapshots of the API surface) and Lumeo (`PublicAPI.*.txt`). None of the big five has one that I could find.

### 3.5 Testing

- bUnit is referenced by every maintained library whose test project I read, except MudBlazor (not confirmed, see 2.1) and Blazor Bootstrap (no tests found).
- Playwright: Fluent v5 (integration project), Blazorise (E2E), Blazor Blueprint (three render modes, two engines), TabBlazor. Not found in MudBlazor, Radzen, BootstrapBlazor, Ant.
- Markup snapshots: Fluent v5 (542 Verify files), Blazor Blueprint.
- **Pixel-level visual regression baselines were not found in any library reviewed.** Trimming test apps: Radzen and bit.

### 3.6 AI assistance

This changed from optional to expected during 2026. First-party MCP servers: Fluent, Blazorise, Ant, Havit (Premium), Radzen (paid after trial), bit, Blazor Blueprint, Lumeo, Blaizio (CLI). llms.txt: Radzen, BootstrapBlazor, Blazor Bootstrap, Blazor Blueprint, LumexUI. Agent instruction files (`AGENTS.md` / `CLAUDE.md`) in the repo: MudBlazor, Fluent, Blazorise, Havit, BootstrapBlazor, bit, Blazor Blueprint, TabBlazor, Lumeo. MudBlazor is the notable holdout on MCP and llms.txt. Fluent added a formal AI contribution policy. Two vendors monetise the MCP server (Radzen, Havit).

### 3.7 Sustainability and licensing

- Blazorise completed its move away from open source; its free Community tier is gone.
- "MIT core plus paid tooling" is the dominant commercial pattern: Radzen (Studio, themes, MCP), Havit (blocks, MCP).
- Single-maintainer Tailwind libraries are fragile: LumexUI archived, simple/ui and Flowbite Blazor stalled. Blazor Blueprint, NeoUI, Lumeo, Blaizio and Blazix are all one-person or near one-person projects with very high commit rates, a pattern consistent with heavy AI-assisted development (my inference, not a stated fact).
- Dormant: MASA Blazor. Slowing: Ant Design Blazor (no stable since June 2026).

---

## 4. The "modern baseline" at the end of 2026

Synthesis from the evidence above. Items are grouped by how widely they are met.

**Expected (most active libraries do it):**
1. Target **net10.0 and net11.0**; net8.0 is being dropped (Radzen 13, Havit, bit 11, Blazor Blueprint 4, TabBlazor; Blazorise has announced it). Keeping net8 is now a compatibility choice, not the default.
2. Server, WebAssembly and Auto all supported, with setup documented for the Blazor Web App model.
3. CSS variables for theming, with light and dark, and a runtime theme service or provider.
4. JS delivered as ES modules auto-loaded from `_content/`, no manual script tags (Fluent, Blazorise, Bheadless, Blazor Blueprint).
5. bUnit test suite in CI.
6. RTL and string localization hooks.
7. **An MCP server and/or llms.txt**, plus an `AGENTS.md`.
8. `dotnet new` templates.
9. Migration guides for each major; increasingly analyzers with code fixes.
10. `IsTrimmable` on the library.

**Differentiating (a minority do it):**
1. Static SSR that works, with a documented per-component matrix. Nobody has this fully.
2. CSS-first overlays (Popover API, anchor positioning) instead of JS positioning. Only Fluent v5 shows it in code.
3. `IsAotCompatible` with analyzers on (Fluent only) and trimming test apps (Radzen, bit).
4. Playwright across render modes (Fluent, Blazorise, Blazor Blueprint).
5. Public-API baseline in CI (Blazor Blueprint, Lumeo).
6. Pixel visual-regression baselines (none found).
7. Accessibility evidence: a VPAT (Radzen) or an axe gate in CI (Blaizio), or an a11y test toolkit (Bheadless).
8. A headless-primitives layer under the styled components (Blazor Blueprint, bit Bheadless, Blaizio, Blazix).
9. Copy-paste / registry / "eject" distribution through a `dotnet` CLI (Blaizio, Blazix, Lumeo). Still niche in Blazor: the most adopted shadcn-style library, Blazor Blueprint, ships as NuGet.
10. Tailwind without Node: prebuilt and prefixed CSS (Blazor Blueprint, NeoUI) or the standalone Tailwind binary driven from MSBuild (Blaizio, Blazix).
11. OKLCH tokens and shadcn/tweakcn theme compatibility (Lumeo, Blazor Blueprint).
12. AI-facing components (chat, prompt, AI grid features): Radzen, bit, and Microsoft's own experimental `Microsoft.AspNetCore.Components.AI` in .NET 11.

**Framework features a library should account for** (Microsoft Learn, article dated 2026-11-18):
- .NET 10: fingerprinted static assets and JS modules, `[PersistentState]`, `InvokeConstructorAsync` / `GetValueAsync` / `SetValueAsync` JS interop, `NavigationManager.NotFound()`, source-generated validation (`AddValidation`, `[ValidatableType]`), CSP-friendly `ReconnectModal`.
- .NET 11: async form validation (`EditContext.ValidateAsync`; the synchronous `Validate` path is obsolete, which already forced changes in Radzen 13), client-side validation in static SSR, `DisplayName<TValue>`, `Virtualize` with variable heights / `AnchorMode` / `ScrollToItemAsync` and CSP-safe spacers, URL-driven QuickGrid, `CacheView`, `EnvironmentView`, `BasePath`, MathML namespace support, analyzer BL0010.

### Where the in-house library stands against this baseline

Based only on the description given (net10 RCL, about 86 components, 65 KB own CSS, CSS-variable theming, ES-module interop, no Bootstrap/Material dependency, Playwright + bUnit + visual baselines + public-API baseline in CI, NuGet trusted publishing):

- **Ahead of the field**: CSS weight; the test stack (Playwright plus bUnit plus visual baselines plus API baseline is a combination no reviewed library has in full; only Blazor Blueprint comes close, without pixel baselines); supply-chain hygiene.
- **At baseline**: CSS variables, ES modules, net10.
- **To check against the baseline** (not stated in the brief, so open questions rather than gaps): net11 target; MCP server or llms.txt; `IsTrimmable` / `IsAotCompatible`; a documented static-SSR matrix; axe in CI or an accessibility statement; RTL; analyzers or migration notes; `dotnet new` template.
- **Scope gap that is normal for a non-commercial library**: scheduler, Gantt, pivot grid, spreadsheet and a full chart suite exist mainly in Radzen, Blazorise, bit and Blazor Blueprint.

---

## 5. Key trends in 2026

1. **Fluent UI Blazor v5 shipped** (September 2026) and v4 went security-only. It is a real rewrite: new base class, providers, field wrapper, scoped CSS off, AOT-compatible.
2. **AI tooling became table stakes**: nine first-party MCP servers in this set, and two vendors charge for theirs.
3. **shadcn-style arrived in Blazor**, but as NuGet with prebuilt CSS more than as copy-paste. Blazor Blueprint went from first NuGet release to 710 stars and 220 K downloads in ten months.
4. **Headless primitives** are now a recognised layer (Blazor Blueprint Primitives, bit Bheadless, Blaizio.Base, Blazix).
5. **.NET 8 is being dropped** by the faster-moving libraries a few weeks after .NET 11 shipped.
6. **Release velocity rose sharply**: Radzen shipped four majors and near-daily releases; several newcomers show 250-400 commits per quarter from one author.
7. **Consolidation and attrition**: Blazorise is no longer open source; LumexUI was archived; MASA Blazor is dormant; Ant Design Blazor has slowed.
8. **Static SSR remains the unsolved gap**, even as the framework invests in it.
9. **Data-heavy components moved into free libraries**: Gantt, pivot grid and spreadsheet are now in Radzen (MIT) and Blazor Blueprint (Apache-2.0).

---

## 6. Sources

All accessed 2026-12-01.

**APIs (numbers)**
- GitHub REST API: `https://api.github.com/repos/<owner>/<repo>`, `/releases`, `/commits?since=2026-09-01T00:00:00Z`, `/git/trees/<branch>?recursive=1`, `/contents/<path>`, `/search/code`
- NuGet search: `https://azuresearch-usnc.nuget.org/query?q=packageid:<id>&prerelease=true`
- NuGet registration and flat container: `https://api.nuget.org/v3/registration5-gz-semver2/<id>/<version>.json`, `https://api.nuget.org/v3-flatcontainer/<id>/<version>/<id>.<version>.nupkg`

**Repositories**
- https://github.com/MudBlazor/MudBlazor (README, `AGENTS.md`, `src/MudBlazor/MudBlazor.csproj`, `src/Directory.Packages.props`, release v9.0.0)
- https://github.com/radzenhq/radzen-blazor (README, `Radzen.Blazor/Radzen.Blazor.csproj`, release v13.0.0)
- https://github.com/microsoft/fluentui-blazor (README, `AGENTS.md`, `examples/Demo/FluentUI.Demo.Client/Documentation/GetStarted/MigrationVersion5.md`, `.../Migration/MigrationGeneral.md`, `.../Mcp/Overview.md`, `.../Mcp/VersionCompatibility.md`, `.../General/Theme/Themes.md`, `.../GetStarted/Installation.md`, releases v5.0.0 and v5.1.0)
- https://github.com/microsoft/fluentui-blazor/tree/archive-v4 (README, v4 support statement)
- https://github.com/Megabit/Blazorise (README, `LICENSE.md`, `Build/Blazorise.props`, test csproj files)
- https://github.com/ant-design-blazor/ant-design-blazor (README, `docs/mcp.en-US.md`, issue #2870)
- https://github.com/havit/Havit.Blazor (README, csproj files)
- https://github.com/dotnetcore/BootstrapBlazor (README, release v11.0.0)
- https://github.com/vikramlearning/blazorbootstrap (README, release v4.0.0)
- https://github.com/bitfoundation/bitplatform (README, `src/Utilities/Bheadless/README.md`, csproj files)
- https://github.com/blazorblueprintui/ui (README, test tree)
- https://github.com/jimmyps/blazor-shadcn-ui
- https://github.com/Brain2k-0005/Lumeo
- https://github.com/blaizio/blaizio
- https://github.com/HGCollier/Blazix
- https://github.com/Sysinfocus/simple-ui
- https://github.com/LumexUI/lumexui and https://github.com/LumexUI/lumexui/discussions/315
- https://github.com/TabBlazor/TabBlazor
- https://github.com/masastack/MASA.Blazor
- https://github.com/themesberg/flowbite-blazor

**Vendor sites**
- https://blazor.radzen.com/accessibility
- https://blazor.radzen.com/get-started
- https://blazor.radzen.com/llms.txt
- https://www.radzen.com/pricing
- https://www.radzen.com/blazor-mcp
- https://blazorise.com/pricing
- https://blazorise.com/community
- https://blazorise.com/news/release-notes/200
- https://blazorise.com/news/blazorise-license-changes and https://blazorise.com/blog/2023-changes-to-blazorise-plans-and-licensing (search-result summaries only)
- https://blazorui.bitplatform.dev/
- https://havit.blazor.eu/
- https://blazorblueprintui.com/ , https://blazorblueprintui.com/compare , https://blazorblueprintui.com/llms.txt
- https://docs.blazorbootstrap.com/llms.txt
- https://www.blazor.zone/llms.txt
- https://lumexui.org/llms.txt
- 404 for llms.txt: mudblazor.com, www.fluentui-blazor.net, blazorise.com, antblazor.com, havit.blazor.eu, blazorui.bitplatform.dev, blaiz.io, tabblazor.com

**Microsoft**
- https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-11 (ms.date 2026-11-18, updated 2026-11-23; first 100,000 characters read)
- https://learn.microsoft.com/en-us/aspnet/core/release-notes/aspnetcore-10.0 (first 100,000 characters read)

**Not readable (no content returned)**
- https://mudblazor.com/getting-started/installation
- https://www.fluentui-blazor.net/MigrationV5
- https://dotnetmode.com/blog/best-blazor-ui-component-libraries-2026

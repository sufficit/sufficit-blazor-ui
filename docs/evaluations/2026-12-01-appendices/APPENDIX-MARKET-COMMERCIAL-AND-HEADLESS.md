# Market benchmark: commercial Blazor UI suites and the non-Blazor design-system baseline

Observed: 2026-12-01. Purpose: benchmark an in-house Blazor component library (.NET 10 RCL, ~86 components,
~65 KB CSS, runtime theme provider emitting CSS custom properties, ES-module interop, Playwright + bUnit +
visual baselines + public-API baseline in CI).

## Method and confidence labels

- **[read]** = read today from the cited page, or returned by a registry/API query made today
  (NuGet registration API, npm registry, `api.webstatus.dev`).
- **[search]** = taken from a web-search result summary today; the page itself was not opened. Lower confidence.
- **[prior]** = prior knowledge, not re-verified today.
- **unverified** = could not be confirmed; no value is guessed.
- Vendor pages were read through an automated page-to-text extraction; marketing pages sometimes contradict
  themselves (noted where seen). Prices are list prices in USD unless stated, before discounts.
- The DevExpress v26.1 release-notes page returned HTTP 403, so DevExpress detail is thinner than for the others.

---

## Part A. Commercial Blazor UI suites

### A.1 Summary table

| Vendor / product | Latest version (date) | Cadence | Price per developer / year | Component count (vendor claim) | Free / open tier |
|---|---|---|---|---|---|
| Telerik UI for Blazor (Progress) | 16.0.0 "2026 Q4", 2026-11-11 [read][S1][S40] | Quarterly majors plus monthly-ish minors: 14.0.0 (Q2), 14.1.0 (Jul 16), 15.1.0 (Oct 14), 16.0.0 (Nov 11) [search][S1] | $749 Lite / $849 Priority / $1,249 Ultimate support; DevCraft UI $1,149, Complete $1,299, Ultimate $1,649 [read][S2][S3] | "120+" in headline; page meta description says "110+" (self-inconsistent) [read][S2] | 30-day trial only [search][S4] |
| Syncfusion Blazor (Essential Studio) | 2026 Volume 3 = 35.1.37, 2026-09-29 [search][S7]; NuGet shows 35.2.15 as newest [read][S41] | 4 volumes/year plus roughly weekly patches (35.1.39 Oct 7, .40 Oct 13, .41 Oct 20, .42 Oct 27) [search][S7]; "Improvements and bug fixes every week" [read][S5] | UI Component Suite $1,199; single SDKs (Grid, Chart, Scheduler, ...) $959 each; PDF Viewer SDK $599; Document SDK $1,199 [read][S6] | "145+" Blazor components [read][S5]; "1,600+" across all platforms [read][S6] | Community License (free, full suite) and MIT Blazor Toolkit, see A.3 |
| DevExpress Blazor | 26.1.6 on NuGet, 2026-10-23 [read][S42]; v26.2 announced for December 2026, shipping not confirmed today [read][S11] | 2 majors/year (June, December) plus "minor updates every 4-6 weeks" [read][S10] | ASP.NET and Blazor $1,099.99 (renewal $549.99); DXperience $1,699.99 ($849.99); Universal $2,299.99 ($1,149.99) [read][S12] | "70+ native Blazor components" [read][S10] | none found (unverified) |
| Infragistics Ignite UI for Blazor | IgniteUI.Blazor 22.2.24 on NuGet, publish date unverified (registry returned a placeholder date) [read][S43] | unverified | Ignite UI $1,399; Professional $1,599; Ultimate $2,399 (10%/15% off for 2/3-year terms); Priority Support+ add-on $300/yr [read][S14] | "90+ native Blazor UI controls", "60+ charts" [read][S15]; pricing page says "100+ components" across frameworks [read][S14] | MIT subset: IgniteUI.Blazor.Lite 1.0.1 (2026-10-29), 50+ controls, plus IgniteUI.Blazor.GridLite [read][S13][S44] |
| Radzen Blazor (components MIT; Studio/Pro paid) | Radzen.Blazor 13.4.1 on NuGet [read][S45] | unverified (frequent; not measured) | Pro $799/yr (1 seat); Team $1,999/yr (3 seats) [search][S17]; live pricing page rendered blank amounts today [read][S16] | "155+ components" in premium set [read][S16]; llms.txt says "145+" [search][S18] | Components are MIT [search][S17]; Community plan "free forever" [read][S16] |
| Blazorise | 2.4.4 on NuGet [read][S46] | unverified | Indie EUR 149/yr (1 project, org revenue < EUR 25,000); Professional EUR 590/yr; Enterprise EUR 990/yr; Enterprise Plus custom [read][S19] | "90+ Core UI Components" [read][S19] | Free evaluation with no time limit, item limits on advanced components; Community license closed to new applications [read][S19] |
| ComponentOne Blazor Edition (MESCIUS) | C1.Blazor.Grid 11.0.20262.103, 2026-11-27 [read][S47] | unverified (historically 3 releases/year [prior]) | $699/dev/yr Blazor Edition; Studio Enterprise $1,299 [search][S20] (page labelling looked glitchy; treat as low confidence) | unverified | unverified |
| MudBlazor (open-source reference) | 9.14.0, 2026-11-16 [search][S21][S48]; 9.0.0 on 2026-02-19 [search][S21] | Minor every few weeks [search][S21] | Free (MIT) [prior] | unverified | No commercial add-on found; "MudX"/"MudBlazor Pro" not found in search, unverified [search][S21] |
| Microsoft Fluent UI Blazor (open-source reference) | 5.1.0, 2026-11-16 [read][S49]; RC1 Feb, RC2 Apr, RC3 May 2026 [search][S22] | unverified | Free (MIT) [prior] | unverified | Ships an MCP server package (Microsoft.FluentUI.AspNetCore.McpServer) [search][S22] |

### A.2 Capability matrix (big four)

| Dimension | Telerik | Syncfusion | DevExpress | Infragistics |
|---|---|---|---|---|
| Flagship components | Grid, Charts, Scheduler, Editor, Spreadsheet, Form, PDF Viewer; Q4 added ImageEditor [read][S1][S2] | Data Grid, Charts, Pivot Table, Scheduler, Gantt, Rich Text Editor; document SDKs (PDF, DOCX, XLSX, PPTX) sold separately [read][S5][S6] | Data Grid, Chart, Rich Text Editor, Scheduler, Pivot Table, Reporting, PDF Viewer [read][S10] | Data/Tree/Hierarchical/Pivot Grid, Charts, Dock Manager [read][S15] |
| AI end-user components | AI Prompt, Inline AI Prompt, PromptBox, LLM Kit, SmartPasteButton, Speech-to-Text Button, Chat; "DatAInsights Composer" [read][S2] | AI AssistView, Smart Paste Button, Smart TextArea, Chat UI [read][S5]; A2UI (preview) in 2026 Vol 3 [search][S7] | AI Chat, HTML Editor with AI, Rich Text Editor with AI, Semantic Search [read][S10]; v26.2 plans reasoning display and tool-approval step in AI Chat (beta) [read][S11] | Not listed on the product page (unverified) |
| AI tooling for developers | Telerik Blazor MCP Server in every tier, "up to 45% lower token usage" claim, Agentic UI Generator, AI Coding Assistant [read][S2][S3]. **WebMCP**: components expose agent tools at runtime (14.0.0 introduced it; 16.0.0 added WebMCP tools to DatePicker, Drawer, DropDownButton, Menu, PdfViewer, Popup, SplitButton, ExpansionPanel) [read][S1] | MCP Server (docs/APIs/examples) plus Agent Skills; needs API key and active license; VS Code, Cursor, JetBrains [read][S5] | Documentation MCP Server for Copilot, Cursor, Rider, Claude Code [read][S10]; AI Agent Skills repository [read][S11] | Ignite UI CLI MCP and Theming MCP servers, Agent Skills, in all plans [read][S14][S15]; a skill contributed to the .NET skills repo [read][S13] |
| Theming | ThemeBuilder (tiered: "Ultimate" bundled, "Enterprise" in DevCraft Ultimate); imports design tokens from Figma; exports SASS, CSS variables or compiled CSS; four themes [read][S2][S3] | Fluent 2, Tailwind 3, Bootstrap 5.3, Material 3 themes; Theme Studio; Figma, Sketch, Adobe XD kits [read][S5] | Fluent themes driven by public `--dxds-*` CSS variables (internal `--dxbl-*` are not API) [search][S23]; v26.2 reworks variable names with an automatic Project Converter; Material theme deferred to 2027; classic themes frozen [read][S11] | Bootstrap, Fluent, Material themes; Indigo.Design Figma kits [read][S15]; Theming MCP exposes the token library to agents [read][S15] |
| Render modes | Requires an interactive render mode; components do not respond in static SSR; JS-rendered ones (Charts, Gauges, Maps, Barcodes) do not render at all in static SSR [search][S24]. WASM AOT: unverified | "Supports all interactive render modes (Server, WebAssembly, Auto)"; static SSR not claimed [read][S5]. AOT: unverified | "Blazor Server and Blazor WebAssembly" [read][S10]; static SSR and AOT: unverified | Interactive Server / WebAssembly / Auto; "require an interactive render mode" [read][S13][S15] |
| Accessibility claims | "WCAG 2.2, WAI-ARIA and Section 508" [read][S2]; publishes an ACR/VPAT per release (one for 16.0.0 dated 2026-11-09), with at least 4.1.2 marked "Partially Supports" [search][S25]; A11y swatch fails 1.4.11 only in ColorPalette [search][S25] | Docs claim Section 508, WAI-ARIA, WCAG 2.2 with a per-component table (WCAG, 508, screen reader, RTL, contrast, mobile, keyboard) [search][S26]; main product page makes no claim [read][S5]; Blazor-specific VPAT not located (unverified) | "many" components comply with WCAG 2.2 AA, Section 508, EN 301 549; ACR published per version (ACR-DevExpress-Blazor-26.1.pdf) [search][S26][S27] | "WCAG 2.1" on product page [read][S15]; Section 508 / VPAT not mentioned (unverified) |
| Localization / RTL | Localization and globalization; RTL listed per component group [read][S2] | Localization claimed; RTL is a column in the accessibility table [read][S5][search][S26] | Localization yes [read][S10]; **RTL only arriving as CTP in v26.2, Fluent themes only, Rich Text Editor excluded** [read][S11] | Localization listed; RTL not mentioned (unverified) [read][S15] |
| Support model | Lite: 72 h, 10 incidents. Priority: 24 h, unlimited. Ultimate: adds phone and remote assistance [read][S3] | Forum, feature requests, live chat, tickets; Business Support included, other tiers unpriced on page [read][S5][S6] | Support Center, knowledge base, example library [read][S10]; SLA unverified | Standard: AI assistant first, engineer reply within 3 business days; Priority Support+ $300/yr for 24 business hours plus phone [read][S14] |
| .NET baseline | .NET 11 compatible; .NET 8/9 dropped from February 2027, minimum becomes .NET 10 [read][S1] | .NET 11 requires 35.1.46 or later [read][S5] | Minimum .NET 10 from v26.2; .NET 11 in v26.2 beta [read][S11] | .NET 8, 9, 10 [read][S15] |

### A.3 The 2026 shift: vendors open-sourcing a "lite" tier

| Event | Date | Facts | Source |
|---|---|---|---|
| Infragistics open-sources Ignite UI subset | Announced 2025-12-16 (all frameworks); Blazor post on the .NET blog 2026-10-27 | 50+ Blazor controls, MIT, `IgniteUI.Blazor.Lite` + `IgniteUI.Blazor.GridLite`; worked with the Blazor team on performance, accessibility, security, trimmability; contributed Blazor analyzers for .NET 11 | [read][S13]; [search][S28] |
| Syncfusion Toolkit for Blazor | Blog 2026-05-22, press release 2026-09-23, v2.0 October 2026, .NET blog 2026-10-29 | ~17 controls (Charts, Button, Calendar, date/time pickers, text inputs, Checkbox, Radio, Numeric, Switch, File Upload, Dialog, Tooltip, Spinner), MIT, no license key, `Syncfusion.Blazor.Toolkit` 2.0.1; `SfThemeRoot` injects theme styles at runtime; Fluent, Dark, High Contrast, forced-colors | [read][S8][S50]; [search][S9] |
| Syncfusion Community License | current | Free full suite if < $1M annual gross revenue, <= 5 developers, <= 10 employees, <= $3M outside capital ever | [read][S29] |
| Blazorise closes its Community license | current | No new applications or renewals; replaced by paid Indie tier | [read][S19] |
| Radzen retires Professional/Enterprise | October 2025 | Replaced by Pro and Team | [search][S17] |

Reading: the free tier of the commercial vendors now overlaps directly with what an in-house library covers
(inputs, pickers, dialog, tooltip, basic chart). The paid differentiation has moved to heavy data components
(grid, pivot, scheduler, gantt, document editors), AI components, and agent tooling.

---

## Part B. Baseline outside Blazor

### B.1 Headless / primitive libraries

| Library | Latest version (date, registry) | State in 2026 | Source |
|---|---|---|---|
| Base UI (`@base-ui/react`) | 1.9.0, 2026-10-09 | 1.0.0 on 2025-12-11 with 35 components; 37 now (Drawer, OTP Field added); roughly monthly minors; MUI names it a major 2026 focus | [read][S30][S51]; [search][S31] |
| Radix Primitives (`radix-ui`) | 1.8.1, 2026-10-12 | Still releasing (changelog entries Jun 6, Jun 30, Jul 6, Jul 20 2026); mostly fixes; no new primitive in 2026 (last additions were OTP and password-toggle fields in 2025); per-primitive subpath imports added | [read][S32][S51] |
| Headless UI (`@headlessui/react`) | 2.2.10, 2026-04-07 | Slow cadence; no release since April | [read][S51] |
| React Aria Components | 1.22.1, 2026-10-09 | Active | [read][S51] |
| Ark UI (`@ark-ui/react`) / Zag (`@zag-js/core`) | 5.40.1 (2026-11-23) / 1.49.0 (2026-11-22) | Very active; framework-agnostic state machines with React/Vue/Solid adapters | [read][S51]; architecture [search][S33] |
| Reka UI (Vue) / Bits UI (Svelte) | 2.12.0 (2026-11-27) / 2.22.0 (2026-11-21) | Active ports of the same primitive model | [read][S51] |

Takeaway: the "behavior layer" (focus management, dismissal, roving tabindex, typeahead, collision-aware
positioning) is now a separately versioned product in every major ecosystem, and the styled layer is thin.
Blazor has no equivalent of comparable standing (unverified: no systematic search for Blazor headless
libraries was done in this pass).

### B.2 shadcn/ui distribution model (2026)

| Item | Fact | Source |
|---|---|---|
| CLI version | `shadcn` 4.23.1, 2026-11-25 | [read][S51] |
| CLI v4 (March 2026) | `registry:base` lets a registry ship a whole design system in one payload; fonts as a registry type; skills, presets, dry run, monorepo support | [search][S34] |
| Registry tooling (May 2026) | `include` to compose several `registry.json` files; `shadcn registry validate` | [search][S34] |
| Base UI is the default (July 2026) | `npx shadcn init` selects Base UI; `-b radix` keeps Radix; Radix "remains fully supported" | [search][S34] |
| Private GitHub registries (August 2026) | CLI installs from private repos the account can read | [search][S34] |
| MCP server | Moved to MCP TypeScript SDK v2; exact release unverified | [search][S34] |

Model summary [prior, consistent with the above]: components are not a runtime dependency. A registry is a
JSON index of items (files, dependencies, CSS variables); a CLI copies source into the consumer's repo, and
the same registry is exposed to coding agents through MCP. Ownership of the code moves to the consumer.

### B.3 Token systems

| System | State | Source |
|---|---|---|
| W3C Design Tokens Community Group format | First stable version "2025.10" announced 2025-10-28 (Format, Color, Resolver modules). It is a Final Community Group Report, not a W3C Recommendation. The Resolver module defines sets, modifiers (for example theme: light/dark) and `resolutionOrder`. A living draft dated 2026-09-08 exists; no new stable version in 2026 was found. Only one CG post in 2026 (2026-06-17, "Thank you, Jina and Val"; content not read, implications unverified) | [search][S35]; [read][S36] |
| Style Dictionary | 5.8.0, 2026-11-03. v5 uses DTCG 2025.10 as base format; 5.3.0 added the structured color format, 5.5.0 the object-valued dimension type | [read][S51]; [search][S37] |
| Terrazzo (`@terrazzo/cli`) | 2.11.0, 2026-11-27; named with Style Dictionary and Tokens Studio as a reference implementation | [read][S51]; [search][S37] |
| Material 3 / M3 Expressive | Google's "Material Design 3 for Web" page: Material Web Components are in maintenance mode and "Material 3 Expressive is not implemented on Web". `@material/web` 2.5.0 published 2026-07-15 | [search][S38]; [read][S51] |
| Fluent 2 | `@fluentui/web-components` 3.2.5, 2026-11-26; Fluent UI Blazor v5 is built on Fluent UI Web Components 3.x. Fluent 2 token structure (global and alias tokens emitted as CSS custom properties) is [prior], not re-verified | [read][S51]; [search][S22] |

### B.4 Platform primitives: Baseline status

Source for every row: web-platform-dx `web-features` data via `https://api.webstatus.dev/v1/features/<id>`,
queried 2026-12-01 [read][S39]. "Newly" = Baseline newly available (all core browsers); "Widely" = 30 months
after that; "Limited" = not in all core browsers. Dates are the Baseline low/high dates.

| Primitive | feature id | Baseline | Since | Missing / notes |
|---|---|---|---|---|
| `<dialog>` | `dialog` | Widely | newly 2022-03-14, widely 2024-09-14 | |
| `@layer` | `cascade-layers` | Widely | newly 2022-03-14, widely 2024-09-14 | |
| Container queries (size) | `container-queries` | Widely | newly 2023-02-14, widely 2025-08-14 | |
| `:has()` | `has` | Widely | widely 2026-06-19 | |
| CSS nesting | `nesting` | Widely | widely 2026-06-11 | |
| `light-dark()` | `light-dark` | Widely | newly 2024-05-13, **widely 2026-11-13** | |
| Popover API | `popover` | Newly | 2025-01-27 | Widely expected about 2027-07 (30 months, computed) |
| `@starting-style` | `starting-style` | Newly | 2024-08-06 | Widely expected about 2027-02 (computed) |
| `transition-behavior` (allow-discrete) | `transition-behavior` | Newly | 2024-08-06 | |
| `@property` | `registered-custom-properties` | Newly | 2024-07-09 | Widely expected about 2027-01 (computed) |
| View transitions (same-document) | `view-transitions` | Newly | 2025-10-14 | Firefox 144 completed it |
| Invoker commands (`commandfor`/`command`) | `invoker-commands` | Newly | 2025-12-12 | Safari 26.2 completed it |
| `@scope` | `scope` | Newly | 2026-03-24 | Safari 26.4 completed it |
| Container style queries | `container-style-queries` | Newly | 2026-05-19 | Firefox 151 completed it |
| `field-sizing` | `field-sizing` | Newly | 2026-06-16 | Firefox 152 completed it |
| Scroll-driven animations | `scroll-driven-animations` | Newly | 2026-10-27 | Firefox 159 completed it |
| CSS anchor positioning | `anchor-positioning` | **Limited** (see note) | none | See note below |
| Customizable `<select>` (`appearance: base-select`) | `customizable-select` | Limited | none | Chrome/Edge 135, Safari 27; no Firefox |
| `<dialog closedby>` | `dialog-closedby` | Limited | none | Chrome 134, Firefox 141; no Safari |
| `popover="hint"` | `popover-hint` | Limited | none | Chrome 151, Firefox 153; no Safari |
| Interest invokers (`interestfor`) | `interest-invokers` | Limited | none | Chrome/Edge 149 only |
| Cross-document view transitions | `cross-document-view-transitions` | Limited | none | Chrome 126, Safari 18.2; no Firefox |

**Anchor positioning note (sources disagree; read carefully).** webstatus.dev records it today as Limited,
listing only Chrome/Edge 157 (2026-11) and Safari 27 (2026-09-14) as implementations, with no Firefox entry
[read][S39]. caniuse records partial support in Chrome/Edge 125+, Firefox 147+ and Safari 26.0-26.6, and full
support only from Safari 27, with 87.95% global usage counting partial [read][S52]. Several 2026 blog posts
state it became Baseline newly available with Firefox 147 on 2026-01-13 [search][S53]. The most likely
reconciliation is that the feature definition was widened to include later parts of the spec, but that
explanation is **unverified**. Practical conclusion: core anchoring works in all three engines, yet it cannot
be treated as Baseline today; ship it behind `@supports (anchor-name: --a)` with a JS positioning fallback.

### B.5 Accessibility standards and regulation

| Topic | Status | Source |
|---|---|---|
| WCAG 2.2 | W3C Recommendation since 2023-10-05; the conformance target all four vendors cite | [search][S54] |
| WCAG 3.0 | Still a W3C Working Draft, latest dated 2026-09-10. "does not deprecate WCAG 2"; content meeting WCAG 2.2 A and AA "is expected to meet most of the minimum conformance level"; uses "a different conformance model" | [read][S55] |
| WCAG 3.0 timeline | Candidate Recommendation targeted around end of 2027 / January 2028, Recommendation about 2029 (secondary sources) | [search][S54] |
| WCAG 2.2 as ISO standard | unverified today (ISO/IEC 40500:2025 is [prior]) | - |
| European Accessibility Act (Directive (EU) 2019/882) | Applies from 2025-06-28 [prior; the Commission page read today gives only the June 2022 transposition date]. Covers listed consumer products and services: computers/OS, smartphones, banking, e-books, e-commerce, telephony, AV media, passenger transport | [read][S56] |
| Microenterprise exemption | Service providers with < 10 employees and <= EUR 2M turnover/balance sheet; not for products | [search][S57] |
| B2B scope | One guide states B2B-only SaaS is generally outside the Act because it protects consumers; not corroborated by the other sources found. Treat as **unverified** and check the directive text and national transposition | [search][S57] |
| Technical standard | EN 301 549; one source says a September 2026 V4.1.1 aligns with WCAG 2.2 and that no harmonised standard had been cited under the Act as of 2026-10-17. unverified | [search][S57] |
| Enforcement | Penalties set per member state (cited maxima range from about EUR 60,000 to EUR 1M); sources conflict on whether fines have been issued; French court cases reported in May-June 2026. unverified in detail | [search][S57] |

Implications for a B2B web app built on an in-house library:

1. Direct legal exposure under the Act is uncertain for pure B2B and depends on whether any customer-facing
   surface (customer portal, self-service, checkout, chat) reaches consumers. That is a legal question, not
   one this report settles.
2. The indirect effect is firmer: customers in scope and public-sector buyers ask suppliers for an
   Accessibility Conformance Report. Telerik and DevExpress publish one per release [search][S25][S27], so
   procurement questionnaires now assume it exists.
3. WCAG 2.2 AA remains the right target; WCAG 3 changes nothing actionable before roughly 2028.

---

## Part C. Synthesis: what is transferable to a small in-house Blazor library

Ranked by value for effort, given what the library already has (CSS-variable theme provider, ES-module
interop, Playwright/bUnit/visual/API baselines).

| Rank | Idea | Seen in | Why it transfers | Effort | Caveat |
|---|---|---|---|---|---|
| 1 | **Platform-native overlays**: `<dialog>` for modals, Popover API for menus/tooltips/dropdowns, `@starting-style` + `transition-behavior` for enter/exit, invoker commands for open/close without interop | B.4 (all Baseline widely or newly) | Removes focus-trap, z-index, click-outside and scroll-lock JS; top layer ends stacking bugs; works in static SSR, which none of the big four manage (A.2). Largest reduction in interop surface | Medium | Keep JS positioning as fallback: anchor positioning is not Baseline (B.4 note). `closedby`, `popover="hint"`, `interestfor` are progressive enhancement only |
| 2 | **Agent-facing surface: `llms.txt` + component manifest + MCP server/skill** | All four vendors, Radzen, Fluent UI Blazor, shadcn (A.2, B.2) | Now table stakes; for an in-house library used by AI agents it is the cheapest way to stop hallucinated parameters. The public-API baseline already in CI is the natural generator input | Low-Medium | Generate from source, never hand-write; vendors gate theirs behind license keys, an internal one need not |
| 3 | **Conformance report (ACR/VPAT-style) per release, generated from tests** | Telerik and DevExpress per-version ACR; Syncfusion per-component table (A.2) | Playwright already runs; adding axe checks plus a per-component keyboard/screen-reader table yields a WCAG 2.2 AA matrix that answers procurement and EAA-driven questionnaires | Low-Medium | Automated checks cover only part of WCAG; mark manual criteria honestly ("Partially Supports" is normal even for Telerik) |
| 4 | **Token pipeline in DTCG 2025.10 format** as the single source, built with Style Dictionary 5 or Terrazzo into the CSS custom properties the theme provider emits (and into C# constants) | B.3; Telerik ThemeBuilder imports Figma tokens; DevExpress `--dxds-*` public vs `--dxbl-*` internal; Infragistics Theming MCP | Stable spec with tool support; gives Figma interchange and a machine-readable theme contract. Adopt the DevExpress split: a small documented public token set and private internal variables | Medium | Spec is a CG report, not a Recommendation; resolver module (themes/modes) is the newest part |
| 5 | **Modern CSS architecture**: `@layer` for override order, `light-dark()` for mode, container queries for component responsiveness, `@scope` where isolation is needed, `field-sizing` for auto-growing inputs | B.4 | `@layer`, container queries and `light-dark()` are Baseline widely; they shrink the bundle and make consumer overrides predictable without specificity fights | Low | `@scope` and `field-sizing` are only newly available (2026); use as enhancement |
| 6 | **Headless behavior layer separated from styling** (focus scope, roving tabindex, typeahead, dismissable layer, collection/selection state as unstyled primitives) | Base UI, Radix, React Aria, Zag (B.1); shadcn now defaults to Base UI | Makes behavior testable once in bUnit and reusable across styled components; Zag's state-machine model maps well to C# | High | Do it incrementally for the overlay/listbox family first; item 1 removes part of the need |
| 7 | **Static-SSR-first for non-interactive components** | Gap in all four vendors (A.2) | A differentiator that costs little once item 1 is done: display, layout, navigation and native-overlay components can render without a circuit | Medium | Needs a per-component render-mode matrix in docs and tests |
| 8 | **Runtime agent tools (WebMCP) on components** | Telerik 14.0.0-16.0.0 (A.2) | Lets an in-app agent open pickers, drawers and menus through declared tools instead of DOM scraping; relevant if the product has embedded agents | Medium | Single-vendor signal so far; standard maturity unverified |
| 9 | **Theme builder UI** | Telerik ThemeBuilder, Syncfusion Theme Studio (A.2) | With item 4 in place a builder is a form over the token file plus live preview | Medium-High | Low priority for one in-house brand; a documented token file plus preview page covers most of the value |
| 10 | **Registry / copy-in distribution** (shadcn model) | B.2 | Good for page templates, blocks and recipes that teams should own and edit | Low for blocks | Poor fit for the core library: an RCL on NuGet with a public-API baseline already gives versioned updates, which copy-paste gives up |

What not to copy: the breadth race. The vendors' paid value is now grid, pivot, scheduler, gantt, document
editors and reporting (A.1, A.3). At 86 components the in-house library already covers what the vendors'
free MIT tiers cover; buying or adopting one heavy data component is cheaper than building it.

Explicit gaps in this report: WebAssembly AOT support for every vendor; Infragistics release cadence and RTL;
ComponentOne detail; DevExpress v26.2 ship status and static SSR; Syncfusion Blazor VPAT; Fluent 2 token
details; ISO status of WCAG 2.2; EAA B2B scope and enforcement record. All are marked unverified above.

---

## Sources

All accessed 2026-12-01.

- [S1] Telerik UI for Blazor 16.0.0 (2026 Q4) release notes: https://www.telerik.com/support/whats-new/blazor-ui/release-history/telerik-ui-for-blazor-16-0-0-(2026-q4)
- [S2] Telerik UI for Blazor product page: https://www.telerik.com/blazor-ui
- [S3] Telerik UI for Blazor purchase page: https://www.telerik.com/purchase/blazor-ui
- [S4] Telerik accessibility docs: https://www.telerik.com/blazor-ui/documentation/accessibility/overview
- [S5] Syncfusion Blazor components page: https://www.syncfusion.com/blazor-components
- [S6] Syncfusion pricing: https://www.syncfusion.com/sales/unlimitedlicense
- [S7] Syncfusion 2026 Volume 3: https://www.syncfusion.com/blogs/post/syncfusion-essential-studio-2026-vol-3 and https://www.componentsource.com/product/syncfusion-essential-studio-for-blazor/releases
- [S8] Syncfusion Toolkit for Blazor blog: https://www.syncfusion.com/blogs/post/open-source-syncfusion-toolkit-for-blazor
- [S9] Syncfusion open-source press release and .NET blog: https://www.globenewswire.com/news-release/2026/09/23/3367769/0/en/syncfusion-releases-first-set-of-open-source-blazor-controls.html , https://devblogs.microsoft.com/dotnet/blazor-welcomes-syncfusion/ , https://visualstudiomagazine.com/articles/2026/10/29/blazor-gets-free-mit-licensed-component-toolkit-from-syncfusion.aspx
- [S10] DevExpress Blazor product page: https://www.devexpress.com/blazor/
- [S11] DevExpress Blazor year-end 2026 roadmap (v26.2): https://community.devexpress.com/Blogs/aspnet/archive/2026/09/03/blazor-year-end-2026-roadmap-v26-2.aspx
- [S12] DevExpress pricing: https://www.devexpress.com/buy/net/
- [S13] .NET blog, "Blazor welcomes Infragistics": https://devblogs.microsoft.com/dotnet/blazor-welcomes-infragistics/
- [S14] Infragistics pricing: https://www.infragistics.com/pricing
- [S15] Ignite UI for Blazor product page: https://www.infragistics.com/products/ignite-ui-blazor
- [S16] Radzen pricing: https://www.radzen.com/pricing
- [S17] Radzen editions / FAQ: https://www.radzen.com/blazor-studio/documentation/editions , https://www.radzen.com/blazor-studio/documentation/faq
- [S18] Radzen Blazor MCP: https://www.radzen.com/blazor-mcp , https://www.radzen.com/llms.txt
- [S19] Blazorise pricing: https://blazorise.com/pricing
- [S20] ComponentOne pricing: https://developer.mescius.com/componentone/pricing
- [S21] MudBlazor on NuGet and GitHub: https://www.nuget.org/packages/mudblazor , https://github.com/MudBlazor/MudBlazor
- [S22] Fluent UI Blazor v5: https://blog-dvoituron.azurewebsites.net/2026/05/19/fluentui-blazor-5-rc3 , https://www.nuget.org/packages/Microsoft.FluentUI.AspNetCore.McpServer
- [S23] DevExpress Fluent theme CSS variables: https://docs.devexpress.com/Blazor/405705/styling-and-themes/fluent-theme-customization/fluent-css-variables
- [S24] Telerik render-mode guidance: https://www.telerik.com/blazor-ui/documentation/components/rootcomponent/per-component-interactivity-location , https://github.com/telerik/blazor-docs/pull/2795/files
- [S25] Telerik compliance and ACR/VPAT: https://www.telerik.com/blazor-ui/documentation/accessibility/compliance , https://www.telerik.com/blazor-ui/documentation/assets/68d38fb593224ceccfd9ba606c6165b2/telerik-ui-for-blazor-acr-vpat.pdf
- [S26] Syncfusion Blazor accessibility docs: https://blazor.syncfusion.com/documentation/common/accessibility ; DevExpress accessibility docs: https://docs.devexpress.com/Blazor/404749/common-concepts/accessibility
- [S27] DevExpress ACR 26.1: https://www.devexpress.com/products/net/accessibility/ACR-DevExpress-Blazor-26.1.pdf
- [S28] Infragistics open-source press release: https://www.globenewswire.com/de/news-release/2025/12/16/3206274/0/en/Infragistics-Makes-Ignite-UI-Open-Source.html
- [S29] Syncfusion Community License: https://www.syncfusion.com/products/communitylicense
- [S30] Base UI releases: https://base-ui.com/react/overview/releases
- [S31] Base UI 1.0 coverage and MUI roadmap: https://www.infoq.com/news/2026/02/baseui-v1-accessible , https://mui.com/blog/2026-and-beyond/
- [S32] Radix Primitives releases: https://www.radix-ui.com/primitives/docs/overview/releases
- [S33] Headless library comparison: https://www.greatfrontend.com/blog/top-headless-ui-libraries-for-react-in-2026
- [S34] shadcn/ui changelog: https://ui.shadcn.com/docs/changelog , https://ui.shadcn.com/docs/changelog/2026-03-cli-v4 , https://ui.shadcn.com/docs/changelog/2026-05-registry-include , https://ui.shadcn.com/docs/changelog/2026-07-base-ui-default , https://github.com/shadcn-ui/ui/releases
- [S35] DTCG 2025.10: https://www.designtokens.org/tr/2025.10/ , https://www.designtokens.org/tr/drafts/resolver/ , https://w3.org/community/design-tokens/2025/10/28/design-tokens-specification-reaches-first-stable-version/
- [S36] DTCG 2026 posts: https://www.w3.org/community/design-tokens/2026
- [S37] Style Dictionary releases and adoption notes: https://github.com/amzn/style-dictionary/releases , https://help.zeroheight.com/hc/en-us/articles/48049028236187
- [S38] Material Design 3 for Web: https://m3.material.io/develop/web , https://github.com/material-components/material-web
- [S39] Web Platform Status API (one URL per feature id in B.4): https://api.webstatus.dev/v1/features/anchor-positioning (pattern `https://api.webstatus.dev/v1/features/<id>`; human view `https://webstatus.dev/features/<id>`)
- [S40] NuGet registration, Telerik.UI.for.Blazor: https://api.nuget.org/v3/registration5-gz-semver2/telerik.ui.for.blazor/index.json
- [S41] NuGet registration, Syncfusion.Blazor.Grid: https://api.nuget.org/v3/registration5-gz-semver2/syncfusion.blazor.grid/index.json
- [S42] NuGet registration, DevExpress.Blazor: https://api.nuget.org/v3/registration5-gz-semver2/devexpress.blazor/index.json
- [S43] NuGet registration, IgniteUI.Blazor: https://api.nuget.org/v3/registration5-gz-semver2/igniteui.blazor/index.json
- [S44] NuGet registration, IgniteUI.Blazor.Lite: https://api.nuget.org/v3/registration5-gz-semver2/igniteui.blazor.lite/index.json
- [S45] NuGet registration, Radzen.Blazor: https://api.nuget.org/v3/registration5-gz-semver2/radzen.blazor/index.json
- [S46] NuGet registration, Blazorise: https://api.nuget.org/v3/registration5-gz-semver2/blazorise/index.json
- [S47] NuGet registration, C1.Blazor.Grid: https://api.nuget.org/v3/registration5-gz-semver2/c1.blazor.grid/index.json
- [S48] NuGet registration, MudBlazor: https://api.nuget.org/v3/registration5-gz-semver2/mudblazor/index.json
- [S49] NuGet registration, Microsoft.FluentUI.AspNetCore.Components: https://api.nuget.org/v3/registration5-gz-semver2/microsoft.fluentui.aspnetcore.components/index.json
- [S50] NuGet registration, Syncfusion.Blazor.Toolkit: https://api.nuget.org/v3/registration5-gz-semver2/syncfusion.blazor.toolkit/index.json
- [S51] npm registry (pattern `https://registry.npmjs.org/<package>`): radix-ui, @base-ui/react, @headlessui/react, react-aria-components, @ark-ui/react, @zag-js/core, reka-ui, bits-ui, shadcn, style-dictionary, @terrazzo/cli, @material/web, @fluentui/web-components
- [S52] caniuse, CSS anchor positioning: https://caniuse.com/css-anchor-positioning
- [S53] Anchor positioning "Baseline" claims (secondary): https://x.com/fractaledmind/status/2011199154912182628 , https://www.refontelearning.com/blog/css-anchor-positioning-reaches-baseline
- [S54] WCAG 3 status summaries (secondary): https://abilitynet.org.uk/resources/digital-accessibility/what-expect-wcag-30-web-content-accessibility-guidelines , https://www.bfsg-experte.de/en/blog/wcag-3-draft-2026-status-timeline/ , https://en.wikipedia.org/wiki/Web_Content_Accessibility_Guidelines
- [S55] WCAG 3.0 Working Draft: https://www.w3.org/TR/wcag-3.0/
- [S56] European Commission, European Accessibility Act: https://commission.europa.eu/strategy-and-policy/policies/justice-and-fundamental-rights/disability/union-equality-strategy-rights-persons-disabilities-2021-2030/european-accessibility-act_en
- [S57] EAA scope and enforcement (secondary, conflicting): https://www.levelaccess.com/compliance-overview/european-accessibility-act-eaa/ , https://www.allaccessible.org/blog/european-accessibility-act-one-year-on-2026-enforcement-update , https://www.clym.io/blog/european-accessibility-act-fines-by-country , https://li.solutions/blog/eaa-enforcement-2026/ , https://dardo.studio/en/blog/european-accessibility-act/

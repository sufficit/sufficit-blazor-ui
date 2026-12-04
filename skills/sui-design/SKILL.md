---
name: sui-design
description: Design, build, critique, and refine Sufficit Blazor interfaces that use Sufficit.Blazor.UI. Use for pages, components, forms, layouts, themes, tokens, field alignment, accessibility, contrast, responsiveness, and Blazor lifecycle review. Apply the Sufficit amber palette, hex colors with color-mix, the SUI prefix, --sui-* tokens, SUIThemeProvider, and SUI enums. This skill includes the brand system, component catalog, editorial quality rules, and Blazor patterns. Its scope is Blazor UI work.
---

# SUI Design

Sufficit frontend skill for Blazor UIs with **Sufficit.Blazor.UI (SUI)**. It gathers brand, component contracts, accessibility, responsiveness and lifecycle.

## How to use

Invocable as skill. Without subcommand, triage (below) and follow the flow. With an implicit verb, map into a stream:

| Workflow | When | Output |
|---|---|---|
| `craft [recurso]` | build something new end to end | production-grade code |
| `shape [recurso]` | plan before code | design brief (no code) |
| `audit [alvo]` | technical review (a11y, perf, responsive, theming, anti-patterns) | scorecard 0–20 + P0–P3 |
| `critique [alvo]` | UX and heuristic review | editorial evaluation |
| `polish [alvo]` | final review before shipping | details that separate good from great |
| `colorize` / `typeset` / `layout` / `animate` / `quieter` / `bolder` | Focused highlights | adjustments in the chosen dimension |

In implementation flows, deliver code ready for production. In `shape`, `audit` and `critique`, deliver the artifact described in the table, with verifiable findings and next concrete steps.

## Setup before designing (always)

1. **Identify consumer and brand.**The SUI library is brand-agnostic; each app brings its theme via `ISUITheme`. Confirm the primary design colour (`sufficit-blazor` and `sufficit-cloud-mobile` = amber `#ee6321`); `Sufficit.Identity` = red `#cc0000`).**Identity-preservation wins:** if the project already has committed color, DO NOT reinvent the palette.
2. **Read `references/REFERENCE-THEMES-BRAND-AND-PALETTE.md`** for committed tokens (palette, neutral, radius, typography) and how `SUIThemeProvider` emits them.
3. **Define registration:** `brand` (design It is the product: marketing, landing) or `product` (design SERVE product: app, dashboard, panel). The record changes the rules (color, motion, density). `references/REFERENCE-THEMES-BRAND-AND-PALETTE.md` detail.
4. **Read at least one actual project file** (an `.razor`, theme, CSS). Do not reinvent; Use what's there when it works.
5. **If the project is Blazor Server/interactive**, read `references/REFERENCE-COMPONENTS-BLAZOR-PATTERNS.md` (lifecycle, semantic headers, context and authorization).
6. **If there is a form in two or more columns**, read `references/REFERENCE-LAYOUT-ALIGNMENT-AUDIT.md`. For SUI fields, prefer `SUIFormGrid`, which already emits `data-sui-align-row`; in mixed or legacy layouts, check each equivalent line manually. Run the geometric gate on desktop and the last viewport before stacking. Zero containers or zero comparisons is flawed.
7. **Confirm parameters in the generated reference, not memory.** `https://sufficit.github.io/sufficit-blazor-ui/llms.txt` brings setup, rules and index; `llms-full.txt` brings all current parameters and an example compiled in CI per component; `components.json` is the same content in JSON. The three exit the catalogue each time the display is published (`scripts/generate_agent_docs.py`).

## Brand Sufficit (summary — details in `references/REFERENCE-THEMES-BRAND-AND-PALETTE.md`)

- **Primary:** amber `#ee6321` (`--sufficit-amber`). Hover `#d1530e`, lighten `#f58a4b`.
- **Roles.** preserve live amber in accents, focus, tabs and contours. When black-over-amber leaves a visually filled button heavy, use `PrimaryAction`/`PrimaryActionContrast` on the theme (deep & hot white) never a hardcode per button.
- **Color model: hex + `color-mix(in srgb, …)`. DO NOT use OKLCH** in CSS Sufficit — does not exist there; Introducing OKLCH creates inconsistencies.
- **Neutros (clear):** canvas `#f7f8fa`, surface `#ffffff`, surface-2 `#f4f5f7`, ink `#1f2226`, text-secondary `#475569`, muted `#6b7178`. Amber ink dividers (`#ebdbd5`).
- **Ray:** default `0.75rem` (0.625–0.875rem per surface). CSS scale `--radius-sm 4 / -md 8 / -lg 12 / -full 9999`.
- **Typegraphy — known trap:**the MudTheme reference Poppins/Open Sans, but the `App.razor` actually loads Roboto/Ubuntu/Montserrat; SUI defaults to system stack.**Never assume that a referenced font is rendering** — either load it or align the theme to what is loaded.
- **Dark mode:** `DefaultSUITheme` remains blue and brand-agnostic. Amber consumers must provide `Primary` and, if applicable, `PrimaryAction` tokens on the theme itself before activating dark mode.

## SUI Conventions (summary — `references/REFERENCE-COMPONENTS-COMPOSITION.md` details)

- **`SUI`**prefix (`SUIButton`, `SUIPageHeader`, ...); classes**`.sui-*`**; **`--sui-*`** in `:root`.
- **Is Not Material Design:** flat, soft shadows, generous rays.
- Enums **own**in `SUIColor`, `SUIVariant` (Text/Outlined/Filled), `SUISize`, `SUIButtonType`, `SUIEdge`, `SUITypo`, `SUIAlign`, `SUITone` —**never** in another visual library.
- Theme via `services.AddSufficitUI(o => o.Theme = new MeuTema())` + `<SUIThemeProvider>`; without providing, falls in `DefaultSUITheme` (light blue). Dark via `[data-sui-theme="dark"]`; `.theme-dark` is only legacy aliases.
- Class builder: `SUIClassBuilder.Default("sui-btn").AddClass(...).Slug(valor).Build()`.
- Assets: Load `_content/Sufficit.Blazor.UI/sufficit-ui.css` **e** the `{Consumer}.styles.css`. Never include SUI script manually; Select, Tooltip, NavGroup, Tabs and Dialog import placed `.razor.js` modules.
- In new visual APIs use `ColorValue`, `VariantValue`, `SizeValue`, `ButtonTypeValue`, `EdgeValue` and `ToneValue`. The old names without `Value` are bridges `object`/string obsolete up to v2.

## Records (define the rules)

- **Brand (design It is the product):** personality typography, `clamp()` fluid (reason ≥1.25), committed/drenched color allowed, ambitious motion (but with `prefers-reduced-motion`). To marketing/landing.
- **Product (design SERVE the product):** a well-tuned font family, `rem` fixed scale (1.125–1.2 ratio), colour contained (restring ≤10% accent), motion 150–250ms, high information density. For app/dashboard/painel — this is the case with `sufficit-cloud-mobile`.

## General rules

**Cor**
- Contrast: body text **?4.5:1**; large text (≥18px or bold ≥14px) ≥3:1. Placeholder needs the same 4.5:1, not the default mutated gray. Most common failure: gray mutated over almost white ink.
- Gray on colored background gets washed. Use darker shade of the background's own hue, or text color transparency.

**Tipografia**
- Body line between 65–75ch. `text-wrap: balance` in h1–h3; `pretty` in prose.
- Do not marry two similar sources (two geometric sans). Case in a contrast axis (serif+sans) or a family in several weights.
- Heading de display: `clamp()` ≤6rem; letter-spacing ≥−0.04em.

**Layout**
- Variety of spacing for rhythm. **Cards are the lazy answer** — use only when they are the best affordance. Nested cards are always wrong.
- Flexbox 1D, Grid 2D. Grid responsivo sem breakpoint: `repeat(auto-fit, minmax(280px, 1fr))`.
- in horizontal SUI forms use `SUIFormGrid`; reserve manual CSS for mixed grids or relationships that are not equivalent fields.
- Equivalent fields side by side should align top of the wrapper, label, top and height of the control. Use `align-items: start`, `min-width: 0`, eliminate inherited vertical margins and reserve the same height label when it can break line. Validate rendered geometry; review only CSS does not close the gate.
- Z-index semantic scale (dropdown → staticy → modal-backdrop → modal → toast → tooltip). Never arbitrary `999`/`9999`.

**Motion**
- Intentional, not reflex. Do not animate layout properties. Exponent Ease-out (quart/quint/expo). No bounce/elastic.
- **`prefers-reduced-motion` is not optional** — all animation needs an alternative (crossfade or snapshot).
- Reveal should highlight something already visible by default; never gate content visibility in a class-triggered transition (pause in oculta/renderer tab headless = blank section).

**Interaction**
- Dropdowns with `position:absolute` inside `overflow:hidden/auto` are cut. Use `<dialog>`/popover API, `position:fixed` or portal.

## Absolute Prohibitions (refuse and rewrite)

- **Side-strip borders:** `border-left/right` >1px as color accent in cards/itens/alertas.
- **Gradient text:** `background-clip:text` + gradient. Use solid color; emphasis via peso/tamanho.
- **Glassmorphism como default:** blur/vidro decorativo. Só raro e proposital.
- **Hero-metric template:** large number + label + stats + gradient accent (SaaS cliché).
- **Grid of identical cards** repeated (icon + title + text, same).
- **Eyebrow uppercase tracked** above all section (`ABOUT`, `PROCESS`...). A deliberate kicker is a voice; in every section is grammar of AI.
- **Numbered Markers `01/02/03`** as scaffolding default — only when the section is a real sequence.
- **Text overflowing the container** in some breakpoint. Test the copy on everyone.

## AI slop test

If anyone can look and say "IA did it" without a doubt, it failed. Check at two altitudes: (1) is the theme+palette only guessable by category? (rework); (2) is the aesthetic family adivinable by category+anti-references? (the trap one level below).

## Blazor Engineering (summary — `references/REFERENCE-COMPONENTS-BLAZOR-PATTERNS.md` details)

- **Lifeficicle:** do not use `Task.Run` for asynchronous I/O. Make `await` in the appropriate hook when the first render can wait; when the shell needs to appear before the data, start `LoadAsync` after the first render, loading/error control and finish via `InvokeAsync(StateHasChanged)`. Show skeleton as you load and unchart events on `Dispose`.
- **Headings semantics:** page titles must be real `<h1>`. `SUIText Typo="SUITypo.h1"`–`h6` already renders the corresponding header with `Tag=Auto`; use `Tag="SUITextTag.H1"` when appearance and semantic level are different. `FocusOnNavigate Selector="h1"` needs this element.
- **Naming:** "Manager" not "Admin" (`User.IsManager()`); Guid PKs; comentários/commits in English.
- **Multi-tenant context (suficit-cloud-mobile):** detail-by-id (instância/operação per id) should always search in aggregate scope (`scope=all`); the id is the scope, the server authorizes via `AccessibleTenantIds`/`CanSelectAnyTenant`. Collections and mutations respect the selected context (`X-Sufficit-Context-Id`).

## Frontend Engineering Checklist

Consolidated principles: lifecycle async, `StateHasChanged` via `InvokeAsync`, `Dispose`, skeletons, brand via `--sufficit-amber`, hex/`color-mix` not OKLCH, enums SUI, render mode per route, touch targets ≥44px. See `references/REFERENCE-COMPONENTS-COMPOSITION.md` and `references/REFERENCE-COMPONENTS-BLAZOR-PATTERNS.md`.

# Sufficit.Blazor.UI assessment — 2026-10-04

> **Status of implementation (updated 2026-10-04):** roadmap running in branch
> `work/design-consolidation` (worktree `../sufficit-blazor-ui-consolidacao`).
> **V1 completed** — `--sui-state-*` scale created and consumed
> (commit `7d7d0f7`; activity note: `docs/activities/20261004-ACTIVITY-THEMES-DESIGN-CONSOLIDATION-STATE-TINTS.md`).
> **V2 completed** — applied external and internal foco/offset tokens; 902 tests
> unitaries passed (activity: `docs/activities/20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-FOCUS.md`).
> **V3 completed** — reduced central movement policy in Foundations
> (except: spinner pending); 11 peripheral blocks removed; style contract
> reinforced (903 tests passed; activity:
> `docs/activities/20261004-ACTIVITY-ACCESSIBILITY-DESIGN-CONSOLIDATION-REDUCED-MOTION.md`).
> **V4/V5/V7 completed** — tokens `--sui-dur-*`/`--sui-ease-*` decomposed
> `--sui-radius-control` and `--sui-nav-item-h*`; nav on the spacing scale; contract
> prohibits literal durations outside the documented exceptions (904 tests; activity:
> `docs/activities/20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-MOTION-NAV-RADIUS.md`).
> **V6/L2/P5 completed** — `ThemeParityTests` parity test (found and corrected
> real divergence in `--sui-color-secondary` dark), 12 inline migratory static styles
> for classes with guard CSP, legacy marked `--sm/--md/--lg` aliases and internal marking
> migrated to canonical names (910 tests; activity:
> `docs/activities/20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-PARITY-INLINE-ALIASES.md`).
> **P1/P2 started and validated** — `SUIComponentBase` fine, 8 pilot components
> **2026-10-05 — SUIDrawer (base closing):** last migated component for `SUIComponentBase` — 100% of 72 components of `src/Components/` on single base (`SUIThemeProvider`, `Themes/`, out of scope) (`docs/activities/20261005-ACTIVITY-NAVIGATION-COMPONENT-BASE-DRAWER.md`)
> **2026-10-05 — family Forms:** +8 components (Autocomplete, ChoiceCard, DateField, FormGrid, NumericField, SelectItem, SwitchButton) in `SUIComponentBase`; `UserAttributes` Autocomplete/DateField/NumericField turns obsolete bridge; FormGrid converges to the base dictionary (`docs/activities/20261005-ACTIVITY-FORMS-COMPONENT-BASE-FORMS-BATCH.md`)
> **2026-10-05 — family Overlays:** +5 components (DialogHost, ConfirmDialog, DecisionDialog, Popover, Tooltip) in `SUIComponentBase`; DialogHost overlay wins Class/Style/splat; `UserAttributes` of Popover/Tooltip turns obsolete bridge (`docs/activities/20261005-ACTIVITY-ARCHITECTURE-COMPONENT-BASE-OVERLAYS-BATCH.md`)
> **2026-10-05 — family Navigation:** +8 components (NavGroup+NavLink, Tabs/TabPanel, SlidingTabs/SlidingTabPanel, FilterScope/FilterTree) in `SUIComponentBase`; `UserAttributes` of NavGroup/NavLink turns obsolete bridge; NavGroup migrates via code-behind (third form of inheritance in the catalog generator); Tabs Win `Style` at Root (`docs/activities/20261005-ACTIVITY-ARCHITECTURE-COMPONENT-BASE-NAVIGATION-BATCH.md`)
> **2026-10-05 — family Feedback:** +11 components (Alert, EmptyState, PendingChangesBar, Progress×2, SkeletonLoader, SnackbarHost, StatusBadge, StatusBanner, Toast, ToastHost) + `SUINotificationHostBase` at the base; hosts win Class/Style/splat at the root; `UserAttributes` of Toast/StatusBanner turns obsolete bridge; catalog generator follows dual inheritance (`docs/activities/20261005-ACTIVITY-FEEDBACK-COMPONENT-BASE-FEEDBACK-BATCH.md`)
> ➕ **2026-10-05 — DataDisplay family:** +14 components (`SUITable`+SortLabel/Td/Th/Empty, `SUIChip`, `SUIAvatar`, `SUIIcon`, `SUIText`, `SUIDateTime`, List/ListItem, Timeline/Item) em `SUIComponentBase`; `UserAttributes` de `SUITd`/`SUITh` becomes an obsolete bridge; `Style` goes to apply at the root of all (`docs/activities/20261005-ACTIVITY-ARCHITECTURE-COMPONENT-BASE-DATADISPLAY-BATCH.md`)
> **2026-10-05 — family Actions:** +4 components (`SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUICopyToClipboard`) in `SUIComponentBase`; `UserAttributes` turns obsolete bridge on the three buttons, family Actions 100% at base (`docs/activities/20261005-ACTIVITY-ARCHITECTURE-COMPONENT-BASE-ACTIONS-BATCH.md`)
> **2026-10-05 — batch Layout:** +13 components in `SUIComponentBase` (Card/Stack/Container/AppBar/...); canonical splat reaches the root of those who discarded attributes; legacy aliases with obsolete bridge (`docs/activities/20261005-ACTIVITY-LAYOUT-COMPONENT-BASE-LAYOUT-BATCH.md`)
> (including `SUISelect<T>` and `SUITextField<T>`), obsolete `UserAttributes` aliases
> in the migrated 3, guard against new aliases and updated catalog generator;
> revised public baseline (924 tests; activity:
> `docs/activities/20261004-ACTIVITY-ARCHITECTURE-DESIGN-CONSOLIDATION-COMPONENT-BASE.md`).
> **P4 completed** — typed overload `Add(message, SUITone, …)` in both
> services, `string severity` turns DIM bridge `[Obsolete]`, standardisation
> `"error"→"danger"`/`Neutral→info` unified in internal `SUIToneNormalizer`;
> revised baseline, updated CHANGELOG (926 tests; activity:
> `docs/activities/20261004-ACTIVITY-THEMES-DESIGN-CONSOLIDATION-FEEDBACK-TONE.md`).
> **F1/F4 + L1/L4 completed** — cascaded token density
> (`--sui-density-scale`; alturas/paddings control derives via `calc()`,
> areas of touch navigation are literal as accessibility floor),
> `SUILayout.Z*` (7 tokens) and `SUITypography.FsField` enter the model and the
> writer; `.editorconfig` at the root and `scripts/README.md` document Node×Python.
> Asset budgets adjusted by the ×1,03 rule (928 tests; activity:
> `docs/activities/20261004-ACTIVITY-TOOLING-DESIGN-CONSOLIDATION-DENSITY-ZINDEX-TOOLING.md`).
> **F5/P3 completed** — snackbar/toast converged on a single engine
> `SUINotificationHostBase<TEntry>` (ceiling line, expiration, teardown) with
> hover/focus pause and resume the remaining time (WCAG 2.2.1, bUnit tests
> covering hover and focus on the two hosts; standard parameter type
> `TValue` (SUISelect/SUITextField/SUINumericField/SUIAutocomplete) e `TItem`
> (SUITable/SUITableSortLabel), com regra no `NamingConventionTests` —
> documented source break, revised public API baseline (933 tests).
>
> **F2 completed (2026-10-05)** — `SUITable.Virtualize` opt-in:
> lines in the DOM, `tr` spacers, wrapper as focusable scroll container,
> original index preserved for duplicated values; `SUITable` won
> code-behind (943 tests; activity:
> `docs/activities/20261005-ACTIVITY-DATA-DISPLAY-TABLE-VIRTUALIZATION-F2.md`).
>
> **F3 completed (2026-10-05)** — registered product decision: papers
> semantics as direction, family Material supported until the next major
> (without `[Obsolete]` before that), mapping by nearest neighbor and rule of
> `Tag` explicit for native header; `SUITypo` XML docs and
> `TypographyRampContractTests` lock decision (949 tests; activity:
> `docs/activities/20261005-ACTIVITY-THEMES-TYPOGRAPHY-RAMP-F3.md`).
>
> **2026-10-07 — planned v3 break window and main unlocked:**
> full inventory in [type review register](../activities/202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md), locked by
> `BreakingWindowContractTests` (21 Attribute Bridges + 2 Overloads
> severity, exact count, no new bridge in silence). On the way, the main
> was red since `d97e206` (`SUIExpansionPanel`): the copied example of
> catalog did not compile — with explicit `T="string"` Razor treats the value of
> attribute as raw expression and the `//` of the URL opens comment (CS1525).
> Fixed in `878d5bd`; CSS transfer ceiling of the readjusted catalog
> by rule ×1,03 (960 tests; activity:
> `docs/activities/20261007-ACTIVITY-RELEASE-MAJOR3-BREAKING-WINDOW-PLAN.md`).
>
> i的 **Post-merge correction (2026-10-05):** policy V3 as `.01ms`
> failed the hover×pressed contract and motion test in the browser
> (pre-change value read in the same frame). Corrected for
> `transition/animation: none !important`, with the exception of spinner
> hanging restored by shorthand. Detected by the main IC after
> merge `afe00b4`; navigator tests did not run on the worktree of
> consolidation — lesson recorded in 2026-10-05 activity.
> They remain outside this wave: the migration of others
> components for the base remains progressive.

**Avaliador:** Sufficit AI Genius (autonomous meeting) **Reference commit:** `2101904` (main) **Método:** direct source code reading (Razor, C#, authorial CSS, JS, tests, scripts and IC). Project documentation itself was used only as intention reference, never as proof — all the findings below cite the file where the behavior was observed. **Focus request:** improvement of **visual**, **standardization**, **funcionalidade**, **arquitetura**, **legibilidade/organização** e **smoothing** (state refinement, tints, motion).

---

## 1. Executive summary

The library is at a rare level for an internal RCL: tokens published by providers with structural validation of anti-injection (`SUIThemeCssWriter`), validation of SVG inline (`SUIIconMarkup`), integration with `EditContext` without inheritance (`SUIFieldBinding`), public API gates, byte budgets and naming contract tests. Engineering base is strong.

The flow rate is concentrated exactly on the axes requested:

1. **Padronization**— 74 components without base class: each redeclares `Class`/`Style`/splat attributes, and there are**two divergent conventions** (`UserAttributes` in 17 files × `AdditionalAttributes` in 29). Generics use `T` and `TValue` without criteria. Severity of snackbar/toast is a string released in a library that folds into typed enums.
2. **Visual/suavização** — interaction dyes (hover/active/pressed/soft) are scattered magic numbers (7%, 8%, 11%, 14%, 18%, 38%, 62%...), the focus policy has different 4 offsets without token, and `prefers-reduced-motion` no longer covers 7 CSS modules with transitions. The scale of states exists in the speech, not in the code.
3. **Architecture** — the global border × isolated is 70%/30% and global modules carry giant descriptive names with order of cascade implicit in numerical suffix (`…flyouts-1/2/3.css`). Tokens of z-index and `--sui-fs-field` exist only in CSS: the theme C# model does not reach them. The dark palette is duplicated between CSS and C# without a single source.
4. **Legibility** — "why" comments are excellent, but there are inline hardcoded styles in components (which also contradict the support of strict CSP), and in an audience with `SUIEdge.False/True` members and overlay of responsibility between `SUIButton` (internal loading) and `SUILoadingButton` (loading per parameter).
5. **Functionality** — density exists in 3 components and is not systemic; `SUITable` does not offer virtualization; the enum semantic typographical ramp (`display/headline/title/body/label/mono`) is not used by any component.

None of this blocks production — consumers are already running. It is the type of debt that, if addressed in a single "consolidation season", transforms the library of "good for internal use" into "reference that a new team adopts without hesitation".

---

## 2. Strengths (keep and not regress)

| Strength | Evidence |
|---|---|
| Publication of tokens with anti-injection validation (CSS function allowlist, fallback by token) | `src/Themes/SUIThemeCssWriter.cs` |
| SVG fragment validation before rendering via `MarkupString` | `src/Components/DataDisplay/SUIIconMarkup.cs` |
| Optional `EditContext` without forcing inheritance (`SUIFieldBinding<T>`) | `src/Utilities/SUIFieldBinding.cs` |
| Real accessibility: roving tabindex, `aria-errormessage`, forced-colors, 44px touch targets, visible focus | `SUITable.razor`, `SUITextField.razor`, `sui-foundations.css` |
| JS placed, imported on demand, with disposal and guard against double init | `SUITable.razor` (`_interopInitialized`), `*.razor.js` |
| Engineering Gates: API baseline, package validation against published baseline, byte budgets (raw/gzip/Brotli), nomenclature tests | `eng/PublicApiBaseline.txt`, `src/Sufficit.Blazor.UI.csproj`, `scripts/build-css.mjs`, `tests/…/NamingConventionTests.cs` |
| Comments explaining **why**, not what (rare and valuable) | remarks de `SUIThemeCssWriter`, `SUIIconMarkup`, `SUIDialogService` |

---

## 3. Findings and proposals by axis

Each finding brings: **evidence**(where the code proves),**impact**and**proposal** (design change, not patch).

### 3.1 Visual and smoothing

#### V1 — Interaction tints are scattered magic numbers

**Evidence:** `color-mix(in srgb, var(--sui-color-primary) N%)` appears with **6 different percentages** in different files: 7% (hover de nav, `sui-shared-navigation-…-1.css:41`), 11% (active nav, `:55`), 14% (`--sui-color-primary-soft`, `sui-foundations.css`), 12% e 38%/62% (expand icon, `…-1.css`), besides the family 8%/14%/18%/22%/26% documented for buttons (`sui-buttons.css`).

**Impact:** each surface "softens" in a way. Nav hover (7%) and text button hover (8%) are indistinguishable in practice, but diverge in code — and any global "tato" adjustment requires literal hunting. It's the opposite of what the token system promises.

**Proposal:**create an**state Scale** in `sui-foundations.css` and consume it in all modules:

```css
:root {
  --sui-state-hover:    color-mix(in srgb, var(--sui-color-primary) 8%, transparent);
  --sui-state-selected: color-mix(in srgb, var(--sui-color-primary) 12%, transparent);
  --sui-state-pressed:  color-mix(in srgb, var(--sui-color-primary) 16%, transparent);
  --sui-state-soft:     color-mix(in srgb, var(--sui-color-primary) 20%, transparent);
}
```

Three built-in design decisions: (a) collapse 7%→8% and 11%→12% — the difference is imperceptible; (b) expose the same tokens in the C# model (`SUILayout` + `SUIThemeCssWriter`), making them consumer-featured; (c) `--sui-color-primary-soft` becomes `--sui-state-selected` alias for compatibility. Collateral benefit: dark mode inherits automatically, as dyes derive from primary.

#### V2 — Focus policy with different 4 offsets and without token

**Evidence:** `outline-offset` appears as `-2px` (4×), `1px` (2×), `2px` (7×) and `3px` (2×) in CSS modules. The isolated `1px` and undocumented variation make the focus visibly inconsistent between neighboring components (e.g. tab × button × select in the same form).

**Proposal:** tokens `--sui-focus-ring: 2px solid var(--sui-focus-color)` and `--sui-focus-offset: 2px`, with the `--sui-focus-offset-inset: -2px` modifier reserved for full-bleed surfaces (nav, tabs). Standardize `1px`→`2px`. This also prepares the ground for the existing `--sui-focus-shadow` of the Linear preset — today the two mechanisms (outline and shadow) coexist without a layer that links them.

#### V3 — `prefers-reduced-motion` covers only half the transitions

**Evidence:**7 modules with `transition:`**non** have `prefers-reduced-motion` block: `sui-shared-app-shell-…`, `sui-shared-navigation-…-1.css`, `…-2.css`, `sui-shared-progress-linear.css`, `sui-shared-select-listbox.css`, `sui-shared-switch.css`, `sui-sort-label.css`. Other 8+ modules cover. That is: the switch, the select menu and the drawer animate even when the user asked for reduced movement.

**Impact:** accessibility (WCAG 2.3.3) and smoothing — exactly the library's most "mobile" components were left out.

**Proposal:** instead of repeating blocks per file, center on `sui-foundations.css`:

```css
@media (prefers-reduced-motion: reduce) {
  .sui-root *, .sui-root *::before, .sui-root *::after {
    transition-duration: .01ms !important;
    animation-duration: .01ms !important;
  }
}
```

A single point of control, oblivion-proof when the next animated component is born. (Portals attached to `body` need the same treatment on the portal selector.)

#### V4 — Motion tokens incomplete: duration and easing are not separable

**Evidence:** `SUILayout.Transition` is the combined string `"160ms cubic-bezier(.4, 0, .2, 1)"` (`src/Themes/SUILayout.cs:48`). There are only two durations (160/280ms) and easing is embedded in the string.

**Proposal:** decompose in `--sui-dur-fast` (120ms), `--sui-dur` (160ms), `--sui-dur-slow` (280ms), `--sui-ease-standard` / `--sui-ease-emphasized`, keeping `--sui-transition` as a composite shortcut. Components that today animate "just a little faster" (sort label, switch) come to have vocabulary without inventing literals.

#### V5 — Navigation outside the size system

**Evidence:** `min-height: 50px; padding: 11px 14px` hardcoded in `sui-shared-navigation-…-1.css:32-34`. 50px and 11px do not belong to the `--sui-space-*` scale (4/8/12/16) or to the control heights (28/36/44), and nav has no density parameter.

**Proposal:** `--sui-nav-item-h` (48px standard, which is already the target of the rail) and the `--sui-space-*`-derived padding, with nav responding to the density mechanism proposed in F1.

#### V6 — Double dark palette in CSS and C#

**Evidence:**dark values exist in `sui-foundations.css` (`[data-sui-theme="dark"]`)**e** in `SUITheme.Dark` (`src/Themes/SUITheme.cs`). Today they confer (confirmed value to value), but are two sources for the same fact.

**Proposal:**accept duplication as intentional**fallback**, but protect it: a contract test that renders `SUITheme.Dark` via `SUIThemeCssWriter.Write` and compares, token to to token, with the dark block of the author CSS. Low cost, eliminates the "dark C# error class is left behind".

#### V7 — Derivative button beam outside the token

**Evidence:** buttons use their own radius (1,25× base) while `--sui-radius` exists as a token — the 1,25× factor lives in the CSS of buttons.

**Proposal:** `--sui-radius-control: calc(var(--sui-radius) * 1.25)` in Foundations. Consumers who change the base beam see the button follow rather than diverge.

### 3.2 Standardization

#### P1 — Two names for the same splatting parameter

**Evidence:** `UserAttributes` in 17 components (Actions, Forms, Overlays, Nav...) × `AdditionalAttributes` in 29 (DataDisplay, Feedback, Layout...). `grep -rl` in the two conventions lists neighboring components of the same family at different conventions.

**Impact:** is the first parameter that every consumer touches. Having to remember "which of the two this component uses" is daily friction and breaks the predictability of the API; also prevents mechanical refactors.

**Proposal:** standardize in `AdditionalAttributes` (Blazor's own convention) and maintain `UserAttributes` as alias `[Obsolete]` forwarding — the bridge exits in the next break window. `NamingConventionTests` wins a rule that prohibits new `UserAttributes`, following the pattern already used in `LegacyParameterNames`.

#### P2 — No base class: each component re-enacts the infrastructure

**Evidence:**`Class` redeclared 54×, `Style` 24×, splatting 46× in total. `SUIButton.razor` even declares `public void Dispose() { }`**vazio** with the revealing comment "ComponentBase is the only base class". Each component also repeats the `SUIClassBuilder.Default("sui-x").AddClass(Class).Build()` dance.

**Proposal:** introduce `SUIComponentBase : ComponentBase` (internal to the library, or public and deliberate) with `Class`, `Style`, `AdditionalAttributes`, `EffectiveClass` solved and splat helpers. Triple gain: (a) eliminates ~120 repeated statements; (b) solves P1 by construction — the canonical name lives in one place only; (c) creates the unique point where future transversal policies (density, telemetry of rendering, stable ID) apply to all. Known Trade-off: Blazor heritage needs care with `BuildRenderTree`; therefore the base should be fine (parameters and utilities, zero markup). The `SUIFieldBinding` has already proved the path of "infrastructure without inheritance" for the case of forms — the base covers the rest.

#### P3 — Generics com nomes de type parameter inconsistentes

**Evidence:** `SUISelect T` and `SUITable T` × `SUIChoiceCard TValue`. The Blazor convention (`TValue` for value components) is followed only sometimes.

**Proposal:** `TValue` for value seleção/entrada components (`SUISelect`), `TItem`/`T` for collections (`SUITable`). Changing the name of type parameter is a font break for those who explicitly specify — include in the break window and `PublicApiBaseline` with a note in the changelog. Add rule in `NamingConventionTests`.

#### P4 — Snackbar and toast severity uses an unrestricted string

**Evidence:**`ISUISnackbar.Add(string message, string severity = "info", …)` and `ISUIToast.Add(…)`, with `"error"→"danger"`**duplicate** normalization in `SUISnackbarService.cs` and `SUIToastService.cs`. The entire library preaches typed enums (`SUITone` exists for badges and alerts) — minus the two feedback services, which accept any string and still maintain a synonym.

**Proposal:** overload `Add(string message, SUITone tone, …)` as preferred path; the string version turns `[Obsolete]` bridge by delegating to a single internal `SUIToneNormalizer`. Removes duplication and aligns feedback to the rest of the system.

#### P5 — CSS class aliases maintained "because"

**Evidence:** `.sui-icon--sm, .sui-icon--small` and md/lg `sui-foundations.css:219-221` equivalents. Two name conventions for the same modifier, both public.

**Proposal:** elect `--small/--medium/--large` (home with `SUISize`), mark `--sm/--md/--lg` as legacy in a removal comment and delete in the break window. It's a little CSS, but it's the kind of alias that multiplies.

### 3.3 Funcionalidade

#### F1 — Density is not systemic

**Evidence:** parameter `Dense` exists only in `SUIList`, `SUITable` and `SUIAppBar`. The display offers confortável/compacta density, but the library does not expose mechanism — each component that wants to participate needs to be born with the parameter.

**Proposal:**density as**token cascade**, not as parameter per component: `--sui-density-scale` (1 comfortable / ~0.8 compact) published by the provider, with heights and paddings deriving via `calc()`. Components maintain `Dense` as a local shortcut, but entire apps gain coherent density for free. It's the pattern the system already uses for color; extending to metric is the natural step.

#### F2 — `SUITable` without virtualisation

**Evidence:** `SUITable.razor` materializes everything (`Items?.ToArray()`, `@foreach` on all lines). There is no `Virtualize` or `ItemsProvider`.

**Proposal:** parameter `Virtualize` (opt-in) that exchanges `@foreach` for `<Virtualize Items="…">` preserving `RowTemplate`, `RowKey` (via `ItemKey`), roving tabindex and grid contract. Sufficit operating tables (lists of thousands of records) are the case of exact use. Trade-off: pagination by composition (`SUIPagination`) remains the recommended path; virtualization serves continuous scroll scenarios.

#### F3 — Semantic typographical branch is an orphaned enum

**Evidence:**`SUITypo` has two families — `h1…h6/subtitle1/body1/body2` (Material-like)**e**`display/headline/title/body/label/mono` (semantic). Grep on all `.razor`/`.razor.cs`:**No component uses the 6 semantic members**; only `sui-shared-text.css` and `sui-shared-status-banner.css` consume the variables. `SUIText` default is `body1`.

**Impact:** Public API with 20 members where a slice has neither consumer nor guidance — the consumer does not know which family is "the right".

**Proposal:** explicit product decision: (a) if the semantic family is the future, migrate the internal defaults (`SUIStatusBanner` already uses `--sui-fs-headline`), document the mapping h1→display etc. and deprecate the Material family in the break window; (b) if not, remove the 6 members and variables. What doesn't work is to keep both of them "just in case."

#### F4 — Tokens of z-index and `--sui-fs-field` out of theme model

**Evidence:** `--sui-z-dropdown…tooltip` (7 tokens) and `--sui-fs-field` exist only in `sui-foundations.css`. `SUILayout.cs` (22 properties) and `SUITypography.cs` (29) do not contain them — that is, the consumer cannot fear them, and `SUIThemeCssWriter` does not publish them.

**Proposal:** `SUILayout.ZIndex*` (or a nested `SUIZIndex`) and `SUITypography.FsField` in the C# model, with the writer publishing. The form field is just the token that a consumer with his own typography needs to adjust — today he does not reach.

#### F5 — Snackbar and Toast: two parallel transient feedback systems

**Evidence:** `ISUISnackbar`/`SUISnackbarHost` and `ISUIToast`/`SUIToastHost` have the same structure (entry record with `Id/Message/Tone/ExpiresAt`, service with `OnEnqueue`, self-dispensing host). Toast adds action. Neither pauses the timer in hover/focus (check before implementing).

**Proposal:** converge internally: a unique `SUINotificationService` with `NotificationKind.Banner|Toast` (or keep the two public interfaces as facades on it). Public does not change; the queue logic, expiration and accessibility (hover pause, `aria-live`) lives once. The hover pause is WCAG 2.2.1 requirement for expiring content — incorporate into convergence.

### 3.4 Arquitetura

#### A1 — Cascade order loaded on file name

**Evidence:**`sui-shared-navigation-links-groups-collapse-and-desktop-rail-flyouts-1.css`, `-2.css`, `-3.css`; `sui-shared-app-shell-layout-appbar-drawer-container-main-content.css`; `sui-shared-table-empty-no-records.css`; `sui-shared-stack-flex-column-row.css`. The `-1/-2/-3` suffix exists because the import order in `sui-components.css` is semantically relevant — that is,**The cascade is maintained by nomenclature convention**, and the name has become a paragraph.

**Impact:** organization readability (the worst axis of the project today). No one can name the file without reading the contents; `-2` does not say anything; rename requires playing imports and verification scripts.

**Proposal:**rename by**assunto**, not by content summary: `sui-nav.css`, `sui-nav-rail.css`, `sui-nav-collapse.css` (the order remains explicit — but in `sui-components.css`, with cascade comment, where it belongs). Same recipe: `sui-app-shell.css`, `sui-table-empty.css`, `sui-stack.css`. Mechanical change with disproportionate value: the `src/styles` folder starts to read as a summary.

#### A2 — Global border × isolated in 70/30 precise destination policy

**Evidence:** CSS global in `src/styles` adds ~82KB versus ~34,7KB in 18 `*.razor.css`. The declared direction is "hybrid, migrating."

**Proposal:**is not about inverting the ratio (shared global is a defensible and cheap choice — the whole bundle has ~10,5KB gzip). It is about**close the ** rule: any new style is born in `*.razor.css` unless it is (a) token/fundação, (b) portal attached to `body`, or (c) primitive shared by 3+ components. Encode the rule in `StyleContractTests` (list of allowed global modules that only shrinks) — the same "debit pattern that only decreases" already used in `FileSizeBudgetTests.Debt`.

#### A3 — Inline hardcoded styles contradict CSP support

**Evidence:** `SUITextField.razor` embute `style="position:absolute;inset-block-start:50%;…"` (clear button) and `style="height:auto;min-height:108px;…"` (textarea) directly into the markup; the pattern repeats itself in other components. At the same time, `SUIThemeProvider` exposes `Nonce` precisely for hosts with strict `Content-Security-Policy`.

**Impact:** attributes `style=` require `style-src 'unsafe-inline'` — the host that follows the CSP recommendation of the library itself breaks the components. And readability: 200+ CSS characters within attribute.

**Proposal:**move all `style=` hardcoded to classes in the respective `.razor.css`/shared modules (`sui-text-field__clear`, `sui-field__input--multiline` already exist — just complete them). Keep `style=` only where the value is**computed in runtime** (popover positioning, dynamic sizes). A contract test that fails `style=` with static literal value in `.razor` prevents regression.

#### A4 — `SUIButton` and `SUILoadingButton`: two loading mechanisms

**Evidence:**`SUIButton` manages `IsLoading`**internally**while clicking (true arrow, injures, false `finally`). `SUILoadingButton` receives `IsLoading` as**parameter** from the parent and adds `InstantFeedback` via JS. A consumer who migrates from one to another reverses who controls the state — and an `SUIButton` with long handler already shows spinner alone, making LoadingButton redundant in some cases.

**Proposal:**declare `SUILoadingButton` loading component**explicit** (parent-controlled async, instant feedback) and extract autoloading from `SUIButton` for an opt-in parameter (`AutoLoading`), default preserving current behavior. Document the decision matrix: quick click → `SUIButton`; long async operation → `SUILoadingButton`. In the long term, LoadingButton inherits from the same base (P2) and the difference becomes a single composite behavior.

#### A5 — Theme resolution via service location, without reactivity

**Evidence:**`SUIThemeProvider.OnParametersSet` calls `Services.GetService(typeof(ISUITheme))` for each parameter cycle; `AddSufficitUI` captures the** theme instance once** in the registry. Changing the theme in runtime requires passing `Theme=` on the provider (as the window does) — the path via DI does not react.

**Proposal:** accept as drawing (the parameter covers the real case) but explicitly document in the provider's contract, and consider a changeable `ISUIThemeAccessor` scoped only if consumer arises with theme exchange for DI. Do not inflate API before demand.

#### A6 — `SUIEdge.False/True/Center` in the public API

**Evidence:** `SUIEnums.cs` — and in an audience whose members are `False`, `True`, `Center`. `SUIEdge.True` is not read as border form; It's the heritage of the bridge with a legacy.

**Proposal:** introduce `SUIEdgeShape { Square, Circle, Center }` (or rename members in the break window with `[Obsolete]` aliases), maintaining the bridge. Cross-baseline package validation will charge removal — so it goes on the window list, not as a casual patch.

### 3.5 Legibility and organization

#### L1 — No `.editorconfig`

**Evidence:** no `.editorconfig` at the root (confirmed). With multiple authors (humans and agents), formatting and conventions of `using` are to the liking of each session.

**Proposal:** `.editorconfig` minimum (indentation, `using` sorted with `System` first, `var` preferences, file-scoped namesspaces — which the code already follows) + `dotnet format --verify-no-changes` in the CI. Cost of an afternoon; eliminates style diffs forever.

#### L2 — `SUIClassBuilder`: ambiguous overload

**Evidence:** `AddClass(string? value, bool when)` and `AddClass(string? value, Func<bool>? when = null)` — `AddClass("x")` solves for the second (always add). It works, but reading requires knowing which overload has been called.

**Proposal:** rename the unconditional to `Add` (it already exists!) and remove the default from `Func<bool>`, making the condition always explicit: `AddClass("x", when: IsActive)`. Micro-change, immediate reading.

#### L3 — `src/styles` Duplication ↔ `src/wwwroot/styles`

**Evidence:** 38 identical files on both paths (diff checked: zero disagreements today), synchronized by `build:css` and protected by `check:css`.

**Evaluation:**duplication**managed** — Gates prevent drift. It's not urgent debt; register in the README of styles that `wwwroot/styles` is generated artifact (header comment on copied files would suffice) so no one edits the mirror.

#### L4 — `scripts/` blend Python and Node without visible convention

**Evidence:** `build-css.mjs`, `check-lighthouse.mjs` next to `generate-catalog.py`, `release_version.py`, `__pycache__` versioned in .gitignore but present in the tree.

**Proposal:** `scripts/node/` and `scripts/python/`, or an `scripts/README.md` of 10 lines telling which language covers what and why. Organization, not functionality.

---

## 4. Dimension score (0–10)

| Size | Nota | Objective Justification |
|---|---|---|
| **Visual / design tokens** | 7,5 | Solid foundations (colors, space, elevation, motion) with provider and validation; loses points by the magic dyes (V1), focus without token (V2), incomplete motion (V3/V4) and nav off scale (V5). |
| **Padronization API** | 6,5 | Own and strong conventions at 90% of the surface; drop the note the double splatting (P1), absence of base (P2), inconsistent generics (P3), Severity string (P4) and `SUIEdge.False/True` (A6). |
| **Funcionalidade** | 7,0 | 73 coverage components with full form and overlay contracts; lack systemic density (F1), table virtualization (F2), tokens of z-index/fs-field tematizable (F4) and the typographical ramp decision (F3). |
| **Arquitetura** | 7,5 | Clear limits (themes, services, JS placed, DI), API gates and bytes; debits: cascade by filename (A1), global×isolated uncoded policy (A2), inline styles vs CSP (A3), loading duplicate (A4). |
| **Legibility / organization** | 7,0 | Comments of "why" copies and files with disciplined size; penalized by the names of CSS-pargraph (A1), lack of `.editorconfig` (L1), CSS aliases (P5) and inline styles (A3). |
| **Acessibilidade** | 8,5 | axe em 3 browsers, roving tabindex, forced-colors, 44px, focus trap; gap concreto: reduced-motion em 7 módulos (V3) e pausa de toast/snackbar (F5). |
| **Production Ready** | 8,5 | CI with warns-as-errors, package baseline, release with OIDC, published window, real consumers. |
| **Geral** | **7,5** | Mature library engineering with a design system consolidation layer ahead. |

---

## 5. Roadmap prioritized

**P0 — immediate smoothing (1–2 days each without breaking):**
1. `--sui-state-*` Status Scale and Magic Tint Scan (V1)
2. Reduced-motion centralizado (V3)
3. `--sui-focus-ring/-offset` focus tokens (V2)
4. Mover `style=` hardcoded para classes (A3)

**P1 — API consolidation (single break window, 1 sprint):**
5. `SUIComponentBase` with unified `Class/Style/AdditionalAttributes` + obsolete `UserAttributes` aliases (P2+P1)
6. `SUITone` in snackbar/toast + single standard (P4) and internal convergence of the two hosts (F5)
7. Type parameters `TValue`/`TItem` (P3), removal of `--sm/--md/--lg` (P5), `SUIEdge` renamed with bridge (A6)
8. Rename CSS modules by subject + border rule in `StyleContractTests` (A1+A2)
9. Semantic typographical ramp decision (F3)

**P2 — functional expansion (following prints):**
10. Systemic density via token (F1)
11. `SUITable` com `Virtualize` opt-in (F2)
12. Z-index and `FsField` tokens in model C# (F4) + dark CSS×C# parity test (V6)
13. `.editorconfig` + `dotnet format` in CI (L1); organization of `scripts/` (L4)
14. `AutoLoading` opt-in on `SUIButton` and documented decision matrix (A4)

---

## 6. Veredito

**Recommend Sufficit.Blazor.UI standardization for new Sufficit applications without foundation caveats.** The foundations that usually fail in internal libraries — theme security, API contract, accessibility, packaging — here are the strongest points.

The remaining risks are **coherence of design system**, not engineering competence: dyes and focus without tokens, two splatting conventions, cascade in file name, a double indecisive typography and two loading buttons. All have clear design solution (roadmap 1–9 items) and none require rewriting — it's a consolidation season with a unique and honest break window.

Suggested success criterion: when a new component can be written **s without deciding**s what splatting name to use, what percentage of tint to apply to the hover and on which global file to place the CSS — because the system has already decided — the consolidation will be complete.

# SUI component adoption across consumers

**Status:**Implemented on `sufficit-blazor`, `sufficit-ai-genius`, the three surfaces of `sufficit-identity` and `sufficit-cloud-mobile`**Opened:**2026-08-09**Closed:**2026-12-04**Scope:** `sufficit-blazor`, `sufficit-ai-genius`, `sufficit-identity`, `sufficit-cloud-mobile`

## Objective

Adopt the `SUI*` components of this library in the Sufficit applications that have UI Blazor, replacing the local components (and where to fit, reducing MudBlazor dependency), without breaking what works today.

## Consumer status at the time of adoption

| Project | Framework | UI | Status |
| --- | --- | --- | --- |
| `sufficit-blazor-ui` | `net10.0` | Autonomous SUI components (without MudBlazor), own CSS (`sufficit-ui.css`), `ISuiTheme` contract | Biblioteca |
| `sufficit-blazor` | `net10.0` | MudBlazor for remaining components + SUI via `ProjectReference` | **Implementado** |
| `sufficit-ai-genius` | `net10.0` | `Sufficit.AI.Genius.UI` already SUI reference | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI.Management`) | `net10.0` | SUI adopted: `SuiThemeProvider` + `IdentitySuiTheme`, 30 pages + 2 migrated layouts, 4 promoted components | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI`) | `net10.0` | SUI referenced; `SUISelect` adopted and global/isolation assets loaded by host | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI.Vault`) | `net10.0` | EUS adopted; old Components project components removed | **Implementado** |
| `sufficit-cloud-mobile` | `net10.0` | Full SUI (MudBlazor removed); expanded SUI library for 44 components + Dialog/Snackbar services | **Implementado** |

> Note: Pending UIs live **intro** from the repository
> `sufficit-identity` (in `src/ui/`), are not separate repositories. The adoption is
> construction (no use MudBlazor).

A Razor RCL does not cross the framework difference, so migration to `net10.0` is a prerequisite for any consumption.

## Blockers up

**1. Explicit version ceilings.** Five `PackageReference` in `sufficit-blazor` use `[*,10.0.0)`, i.e. explicitly prohibit 10.x: `Microsoft.AspNetCore.Authentication.OpenIdConnect`, `Microsoft.AspNetCore.Components.Web`, `Microsoft.AspNetCore.Components.WebAssembly.Server`, `Microsoft.AspNetCore.SpaProxy`, `Microsoft.AspNetCore.SpaServices.Extensions`.

These ceilings were set for some reason — probably a known incompatibility. **Before removing them, it is worth recovering the motif** (git history or team memory). Climbing the ceiling blind is the most concrete risk of this plan.

**2. Packages anchored in 2.x.** Several `Microsoft.AspNetCore.*` are in `2.*` (`Authentication`, `Authentication.Cookies`, `Http.Abstractions`, `Mvc.RazorPages`). In projects that refer to the shared framework, these standalone packages have been redundant since the .NET Core 3 and are usually leftover. They should probably go out, not go up.

**3. WebAssembly.** Five projects use WASM (`Sufficit.Blazor.Server`, `Sufficit.Blazor`, `Sufficit.Blazor.Client`, `Sufficit.AI.Web`, `Sufficit.AI.Api`). It's the most sensitive part of a framework change: runtime WASM is recompiled and problems appear in execution, not build.

**4. `MudBlazor Version="*"` on `sufficit-blazor`.** Unrestricted joker. During migration it should be fixed, so as not to mix two variables (new framework + different UI version) in the same diagnosis.

## Component exchange effort

`sufficit-blazor` — 84 `.razor` files refer to some component that the library now provides:

| Antigo | Novo | Files |
| --- | --- | --- |
| `TableNoRecords` | `SUITableEmpty` | 40 |
| `MudButtonEnchanted` | `SUIButton` | 16 |
| `MudNavGroupEnhanted` | `SUINavGroup` | 16 |
| `LoadingButton` | `SUILoadingButton` | 5 |
| `MudNavLinkEnchanted` | `SUINavLink` | 3 |
| `MudIconButtonEnchanted` | `SUIIconButton` | 2 |
| `SkeletonLoader` | `SUISkeletonLoader` | 2 |
| `EmptyState` | `SUIEmptyState` | 1 |
| `MudSwitchButton` | `SUISwitchButton` | 1 |

`sufficit-ai` **does not use any of their** today. There is adoption, not migration — and it is worth confirming if it pays before investing.

## Fases

Each phase ends with green build and can stop without leaving half work.

### Phase 1 — `sufficit-blazor` for `net10.0`

- [x] Up `<TargetFramework>` from 6 projects.
- [x] Fix `MudBlazor` to `9.8.0` during transition.
- [x] Replace `[*,10.0.0)` incompatible ceilings with `10.*` references.
- [x] Remove redundant ASP.NET Core 2.x dependencies. Sufficit.Blazor commit
      [`353a73a9`](https://github.com/sufficit/sufficit-blazor/commit/353a73a9)
      removed six direct authentication references. The shared library now
      declares `WebUtilities` 10.0.15 and retains the HTTP packages needed
      to register and use `IHttpContextAccessor`. The Release suite passed
      2,760 tests, the published Packing artifact passed 12 authenticated
      transport tests, and Chromium initialized the client in WebAssembly
      against that artifact on loopback.
      [Dependency review](https://github.com/sufficit/sufficit-blazor/blob/353a73a9/docs/activities/202612032355-aspnetcore-dependency-review.md).
- [x] Build and green tests (`Sufficit.Blazor.Tests`,
      `Sufficit.Blazor.Provisioning.Tests`, `Sufficit.Blazor.Zabbix.Tests`).
- [x] Verify the deployed `Sufficit.Blazor.Client` in WebAssembly. On
      2026-12-03, two visits to the public home page in the same Chromium
      context returned HTTP 200. Both initialized the .NET WebAssembly runtime
      with `Sufficit.Blazor.Client` as the entry assembly, resolved
      `Sufficit.Blazor.UI.dll` through the runtime, and reported no page or
      console errors. The first visit negotiated a Blazor Server circuit while
      downloading the runtime. The second made no `/_blazor/negotiate`
      request. The deployed stylesheet matched the one in the
      `Sufficit.Blazor.UI 2.26.1203.1515` NuGet package byte for byte.
      This check covered the public home page. Authenticated screens remain
      part of the visual review below.
      [Deployment of `3018374a`](https://github.com/sufficit/sufficit-blazor/actions/runs/47144409763).

### Phase 2 — switch components in `sufficit-blazor`

- [x] Reference `Sufficit.Blazor.UI` and load `sufficit-ui.css`. Set
      `data-sui-theme="dark"` for dark mode. SUI ships without MudBlazor.
      Any remaining MudBlazor components still need their own package and CSS.
- [x] Use SUI enums for new code: `SUIColor`, `SUIVariant`, `SUISize`,
      `SUIButtonType`, `SUITypo`, and `SUIAlign`. The corresponding former
      MudBlazor enums were `Color`, `Variant`, `Size`, `ButtonType`, `Typo`,
      and `Align`. Action controls retained a temporary compatibility bridge.
- [x] Replace the old names with `SUI*` in 84 files. Start with
      `SUITableEmpty`, which appeared in 40 files and offered the largest
      improvement at the lowest risk.
- [x] Migrate `SUINavGroup`. It has a flyout rail, CSS-animated collapse,
      and sibling accordion behavior. It uses CSS without a JavaScript
      module or popover portal.
- [x] Remove from `src/Components` the components that came from
      library, keeping domain ones (`DIDTable`, `UserRolesTable`,
      `ClientView`, `Features/*`).
- [x] Review representative migrated screens in local previews and in production.
  - [x] Review representative Sufficit.Blazor screens with synthetic data
        (2026-12-04, Chromium, 1440/768/390 px). Reference the consumer's
        `DESIGN.md` collection and editor rules and the existing SUI styling.
        All four previews passed their browser checks. Protocols kept the
        list and editor on separate views and the save/discard footer visible
        on mobile, including dark mode. Outbound Routes passed search,
        URL-driven editing, simulation, and keyboard reordering. Extensions
        kept the action column usable without horizontal scrolling and passed
        the keyboard and filtering checks. Call Trace passed light and dark
        layouts, the empty and retry states, role-based visibility, and the
        200% zoom check. That preview needed a temporary fixture copy that
        registered the existing `CallRecordingClient` and returned an empty
        tag list from its loopback API.
        [Preview projects and browser checks](https://github.com/sufficit/sufficit-blazor/tree/353a73a9/validation).
  - [x] Review live data in the designated Sufficit customer context
        (2026-12-04, signed-in Genius browser). Extensions rendered 28 rows
        with a 357 px table at a 390 px viewport. The Calls listing exposed
        a trace link scoped to the same customer. Its detail page showed
        channel records and expanded a record. Outbound Assignment opened,
        and the customer Outbound Routes page loaded and opened the simulator.
        This check was read-only.
  - [x] Verify Protocols in the signed-in Sufficit customer context
        (2026-12-04). A startup regression reproduced the missing
        `ITelephonyDestinationSource` registration. After deploying
        `7ddd0281`, the Genius browser loaded the list, opened the editor,
        verified the name field at 390 px, and returned to the same list
        after discarding the unsaved draft.
        [Fix and validation](https://github.com/sufficit/sufficit-blazor/blob/ea32fedf/docs/activities/202612040307-protocols-production-render.md).

### Phase 3 — adopt in `sufficit-identity` IUs

UIs live in the `sufficit-identity` repository in `src/ui/`, and do not use MudBlazor — adoption is construction.

- [x] `Sufficit.Identity.UI.Management` (Management UI) — **implemented**:
      `SuiThemeProvider` + `IdentitySuiTheme` (paleta vermelha), `sufficit-ui.css`
      linked, 4 components promoted (`SUIIcon`/`SUIEmptyState`/
      `SUIPageHeader`/`SUIStatusBadge`), 30 páginas + 2 layouts migrados.
      Detalhes em
      [atividade 202608092045](202608092045-ACTIVITY-CONSUMERS-IDENTITY-MANAGEMENT-ADOPTION.md).
- [x] `Sufficit.Identity.UI` (public UI) targets `net10.0`, references SUI
      directly, loads `sufficit-ui.css` and `Sufficit.Identity.Server.styles.css`,
      and uses `SUISelect` in the culture selector. Authentication forms keep
      their existing product controls and CSS.
- [x] `Sufficit.Identity.UI.Vault` migrated four components, registers
      `AddSufficitUI`, and uses `SUIThemeProvider` in `App.razor`. The
      `Sufficit.Identity.UI.Components` project removed its old `AppIcon`,
      `EmptyState`, `PageHeader`, and `StatusBadge`.
      [Vault adoption record](202608092140-ACTIVITY-CONSUMERS-VAULT-ADOPTION.md).
- [x] Adopt `SUINavLink` and `SUINavGroup` in Management. The module
      sections start expanded and preserve the permission filter and order.
      The authenticated local browser check passed at 1440 and 390 px,
      including active links, keyboard disclosure, and closing the mobile
      drawer after following a link or pressing Escape. The solution passed
      2,355 tests against the published SUI package in locked mode.
      [Identity implementation and verification](https://github.com/sufficit/sufficit-identity/blob/a499ecfa/docs/activities/202612040318-management-sui-navigation.md).
- [x] Confirm the framework (`net10.0`) and the `ProjectReference` in each project;
      A Razor RCL does not cross the framework difference.
- [x] Complete the visual review of the affected Identity surfaces.
  - [x] Check the public sign-in page in production (2026-12-04, Chromium
        at 1440 and 390 px). The SUI and product stylesheets loaded, the
        password field remained visible, and the page fit both widths.
        The culture selector opened with Enter, returned focus on Escape,
        and switched the page to English in an isolated browser context.
  - [x] Check the authenticated personal Vault in production (2026-12-04,
        Genius extension at 1440 and 390 px). The SUI page header and status
        badges rendered. At 390 px the shell and page header measured 366 px
        wide. The review was read-only.
  - [x] Check the new Management navigation in production. The signed-in
        page rendered four SUI navigation groups after the Identity rollout
        on 2026-12-04. The Vault stylesheet included the new desktop
        scrollbar, and the signed-in page measured a 12 px scrollbar gutter
        at 1440 px.
    - [x] Confirm cluster health, active revision, and CI for the candidate.
          On 2026-12-04 all three application nodes reported readiness at
          `3c059067`. The candidate `a499ecfa` passed the
          [Identity CI workflow](https://github.com/sufficit/sufficit-identity/actions/runs/47280284511).
          The intervening source changes affect the Management navigation
          and its tests. No database migration files changed.
    - [x] Package and verify the Identity candidate locally.
          Archive `20261204T062357Z-a499ecf.tar.gz`, SHA-256
          `6e96777041d86560a0f6eed51678b2664ef435cb8a1fa46b6d67da8c591af96f`.
    - [x] Verify CI and package the updated candidate `c185c19b`, including
          the Vault scrollbar fix. The deployment used archive
          `20261204T063151Z-c185c19.tar.gz`.
    - [x] Restore the supported release layout, then prepare and activate the
          release one host at a time. The original live directory on each node
          became the rollback release under `/opt/sufficit-identity.releases`
          by atomic exchange. The layout conversion preserved each running
          service PID. The subsequent activation deployed `c185c19b` to all
          three nodes and verified readiness, certificate, and JWKS uniformity.
          [Production rollout and browser evidence](https://github.com/sufficit/sufficit-identity/blob/f1f52895/docs/activities/202612040339-management-vault-production-rollout.md).

### Phase 3 (completed) — `sufficit-ai-genius`

- [x] `Sufficit.AI.Genius.UI` references `Sufficit.Blazor.UI` and imports
      `SUI*` in `_Imports.razor`. The `Mobile` project in `heads/` still uses
      MudBlazor and was outside this web adoption.

### Phase 4 — theme contract

- [x] The SUI theme contract provides `ISuiTheme`, `SuiPalette`,
      `SuiTypography`, and `SuiLayout`. `SuiThemeProvider` publishes CSS
      variables. Each consumer provides its own theme, such as
      `IdentitySuiTheme` with `#cc0000`, and registers it through
      `AddSufficitUI`. This replaced the CSS bridge documented in the
      Management adoption record.
- [x] `sufficit-blazor` uses `SUIThemeProvider` in `SufficitThemeContainer`.
      `SufficitSuiTheme` defines the light and dark palettes, and `ThemeService`
      resolves and persists the user's preference. The native theme was
      [introduced in `d2ce37db`](https://github.com/sufficit/sufficit-blazor/commit/d2ce37db),
      and the legacy MudBlazor runtime and assets were
      [removed in `c1056ee7`](https://github.com/sufficit/sufficit-blazor/commit/c1056ee7).
      On 2026-12-04, the production health endpoint reported
      `Healthy` for `1.26.1204.0553+7ddd028189178d6478c3d21dbf7a573da6c117ac`.
      Both migration commits are ancestors of that revision, which contains
      no `MudThemeContainer` references in the app source or tests.
      [Production deployment](https://github.com/sufficit/sufficit-blazor/actions/runs/47275614977).
      Both `SufficitSuiThemeTests` contrast cases passed locally after a fresh
      restore, covering light and dark primary actions and body text.

## Risks

- **The version ceilings are the main risk.** They have been deliberately placed and the motive is not documented.
- **WASM in runtime.** Build green is not guaranteed; test the screens.
- **CSS.** The library now brings `sufficit-ui.css` itself (tokens `--sui-*`, clean look, not material). The SUI components no longer depend on `MudBlazor.min.css`; any visual difference is expected and needs screen-to-screen review.
- **Change of types.** Enums SUI are the recommended contract for new code; action controls temporarily preserve legacy values to allow incremental migration.

## Method Note

The numbers came from reading the repositories and were checked after migration. The `sufficit-blazor` solution compiled with 32 projects; the tests performed passed in `235 + 45 + 16` cases, in addition to the 3 specific tests of the `SUINavGroup`.

In 2026-08-14, the latest `sufficit-identity` re-evaluation confirmed by strict build that the `Sufficit.Identity.Server.styles.css` bundle imports the CSS isolation from the SUI. The solution compiled with zero warnings/erros and the 712 consumer tests passed. The plan considers adoption as compliance with the integration and use contract where there is real overlap, not as compulsory rewriting of all public UI.

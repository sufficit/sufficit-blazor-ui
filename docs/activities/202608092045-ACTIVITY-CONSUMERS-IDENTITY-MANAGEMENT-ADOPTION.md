# SUI adoption in Sufficit.Identity.UI.Management + theme contract

**Data:**2026-08-09**Status:**completed, green build (complete identity solution)**PPlan of origin:** [SUI component adoption across consumers](202612040352-ACTIVITY-CONSUMERS-CONSUMER-MIGRATION.md)

## Background

First adoption of the SUI library in a consumer **not** came from MudBlazor. The `Sufficit.Identity.UI.Management` has its own handmade CSS UI (5.013 lines in `app.css`), red visual identity (`--brand: #cc0000`), Inter font and clear only theme. The SUI library, in turn, encoded fixed blue values without a theme contract — there was no way for the consumer to impose his identity. This delivery solves both.

## Entrega

### 1. Theme contract in `sufficit-blazor-ui` (new)

- `Themes/ISuiTheme.cs` — interface with `Palette`, `Typography`, `Layout`, `IsDark`. It's the contract between the library and every consumer app.
- `Themes/SuiPalette.cs`, `SuiTypography.cs`, `SuiLayout.cs` — records with tokens (color, font, ray, shadow, spacing, motion), each with `Default`.
- `Themes/DefaultSuiTheme.cs` — implementation that mirrors the original tokens (blue, of course) for those who do not customize.
- `Themes/SuiThemeProvider.razor` — root component that injects CSS (`--sui-*`) variables into an `<style>` from the active theme, emits `data-sui-theme` and makes the `ISuiTheme` shell for children.
- `ServiceCollectionExtensions.cs` — `AddSufficitUI(opts => opts.Theme = ...)` records the theme in DI.
- `wwwroot/sufficit-ui.css` — `:root` remains a fallback; the provider overwrites in runtime.

This replaces the previous fragile bridge (`--sui-color-primary: var(--sufficit-amber)`, a line tied to the blazer) with an explicit contract that any consumer implements.

### 2. Four Identity Promoted Components for `sufficit-blazor-ui`

| Origem (Identity Components/Common) | Destino (SUI) | Notas |
| --- | --- | --- |
| `AppIcon.razor` | `Components/SUIIcon.razor` | Dictionary of ~34 SVG paths preserved |
| `EmptyState.razor` | `Components/SUIEmptyState.razor` | Unified: supports `Icon` (SUI name) and `IconPath` (direct SVG); `Actions` + alias `ActionContent` |
| `PageHeader.razor` | `Components/SUIPageHeader.razor` | API idêntica (Title, Eyebrow, Description, Actions) |
| `StatusBadge.razor` | `Components/SUIStatusBadge.razor` | `Tone` maintained as `string` ("success", etc.) — see decision below |

- `Components/SUIEnums.cs` — added `SUITone` (Neutral, Success, Warning, Danger, Info) for future use; `SUIStatusBadge` uses string by now.
- `wwwroot/sufficit-ui.css` — added `.sui-page-header` and `.sui-status-badge` (with `--success/--warning/--danger/--info` variants), which consume theme tokens.
- `Utilities/SuiClassBuilder.cs` — added `Slug(object?)` to normalize enums (SUI or legacy) in CSS classes, fixing nullable warns introduced by the `object` compatibility bridge on buttons.

### 3. Adoption on `Sufficit.Identity.UI.Management`

- **ProjectReference** to `sufficit-blazor-ui` added (via `Sufficit.Identity.UI.Components` project).
- **`IdentitySuiTheme`** (`Configuration/IdentitySuiTheme.cs`) — maps the Identity tokens (`--brand` #cc0000, `--ink`, `--surface-*`, `--success`/ `warning`/`danger`/`info`, Inter) for the contract `ISuiTheme`.
- **Register on DI** — `AddSufficitUI(opts => opts.Theme = new IdentitySuiTheme())` within `AddSufficitIdentityManagementUI`.
- **`App.razor`** — `<link>` for `sufficit-ui.css` and `<SuiThemeProvider>` to involve `<Routes>`.
- **`_Imports.razor`** — imported `Sufficit.Blazor.UI.Components` and `Sufficit.Blazor.UI.Themes`.
- **30 páginas + 2 layouts migrados** — mechanical renaming of 316 occurrences: `AppIcon`→`SUIIcon` (196), `StatusBadge`→`SUIStatusBadge` (58), `EmptyState`→`SUIEmptyState` (42), `PageHeader`→`SUIPageHeader` (26).

## Design decisions

- **`SUIStatusBadge.Tone` is `string`, not `SUITone` enum.** Identity calculates tone in runtime via dozens of helpers (`OutcomeTone`, `PoolTone`, `MfaTone`, ...) who return string. Forcing the enum would require refactoring every helper. The `SUITone` enum is in the `SUIEnums.cs` for future typing, but the component accepts string for migration to be purely mechanical.
- **NavMenu not migrated to `SUINavLink`.** Identity's NavMenu is flat with its own CSS classes (`.nav-item`, `.sidebar-nav`) defined in 5000 `app.css` lines. The `SUINavLink` has another class structure (`.sui-nav-link`) — migrating would require reconciling the entire CSS of the shell. The theme back + stylesheet is ready for this future migration. For now, only NavMenu icons have been changed (`AppIcon`→`SUIIcon`).
- **Old Identity Components Maintained.** The `Sufficit.Identity.UI.Vault` project still uses `AppIcon`/`EmptyState`/`PageHeader`/ `StatusBadge` (old names). I can't remove them from the Components project without migrating the Vault too — out of scope. They exist without collision (different names: `Sufficit.Identity.UI.Components.Common` vs `Sufficit.Blazor.UI.Components`).

## Not claimed

- **Full SUI navigation** (NavMenu/MainLayout with `SUINavLink`/`SUINavGroup`).
- **Removal of the old components** of the Components project — pending until Vault migrates.
- **`Sufficit.Identity.UI` public** — does not yet adopt SUI (second consumer pending in the plan).
- **`sufficit-blazor` in the new contract `ISuiTheme`** — continues with the CSS bridge of a line; migrating to the contract is Phase 4 (optional).
- **Visual reconciliation** between `.sui-*` and Identity `app.css` classes (`.button`, `.panel`, `.data-table`, etc.). the SUI components shall have red identity via tokens; the rest of Management CSS has not been touched.

## Validation

- `dotnet build` do `sufficit-blazor-ui` — 0 warnings, 0 erros.
- `dotnet build Sufficit.Identity.sln -c Release` — **14 projects**including public `Sufficit.Identity.UI` and `Sufficit.Identity.UI.Vault`,**0 warns, 0 errors**.
- 316 verified renames: zero orphan references to old names in Management; Vault maintains its (resolved by Components project).

## Nota

The check is build. There was no visual browser inspection — the SUI components will render with the red palette via tokens, but reconciliation with the existing CSS of Management (5000 lines) is only confirmed in runtime.

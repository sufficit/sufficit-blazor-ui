# SUI adoption in Sufficit.Identity.UI.Vault + removal of old components

**Data:**2026-08-09**Status:**completed, green build (complete identity solution)**PPlan of origin:** [SUI component adoption across consumers](202612040352-ACTIVITY-CONSUMERS-CONSUMER-MIGRATION.md)

## Background

The `Sufficit.Identity.UI.Vault` was the last consumer of the old components of the `Sufficit.Identity.UI.Components` project (`AppIcon`, `EmptyState`, `PageHeader`, `StatusBadge`). These components had direct SUI equivalents already promoted to the central library, but could not be removed as long as Vault used them — pending documented in Management migration. This delivery closes this cycle: it migrates the Vault and erases the old components.

## Entrega

### Vault migrado

Small project (4 real components), direct migration:

- **`App.razor`** — `<link sufficit-ui.css>` added; `<SUIThemeProvider>` involving `<Routes>`.
- **`_Imports.razor`** — `@using Sufficit.Identity.UI.Components.Common` replaced by `@using Sufficit.Blazor.UI.Components` + `@using Sufficit.Blazor.UI.Themes`.
- **`ServiceCollectionExtensions.cs`** — `AddSufficitUI()` registered in `AddSufficitIdentityVaultUI` (blue default theme, `DefaultSUITheme`).
- **`csproj`** — `ProjectReference` directa ao `sufficit-blazor-ui`.
- **14 renamed occurrences** in `VaultLayout.razor`, `AdminVault.razor`, `UserVault.razor`, `Routes.razor`:
  - `<AppIcon>` → `<SUIIcon>` (5)
  - `<PageHeader>` → `<SUIPageHeader>` (2)
  - `<StatusBadge>` → `<SUIStatusBadge>` (5)
  - `<EmptyState>` → `<SUIEmptyState>` (3 including `NotFound` of `Routes`)

The `EditForm`/`InputText` (framework) forms and the `vault-*` (own CSS) classes have not been touched — there is no MudBlazor in this project.

### Old components removed

Deleted from `Sufficit.Identity.UI.Components/Components/Common/`: `AppIcon.razor`, `EmptyState.razor`, `PageHeader.razor`, `StatusBadge.razor`. The `Common/` directory was removed and the `_Imports.razor` of Management lost the corresponding `@using Sufficit.Identity.UI.Components.Common`.

The `Sufficit.Identity.UI.Components` project now has a single file (`_Imports.razor`) and the reference to `sufficit-blazor-ui` — it is a mere namespace adapter if necessary in the future.

## Not claimed

- **`Sufficit.Identity.UI` (public)** does not yet adopt SUI — it is the only consumer pending in the migration plan.
- **Visual check.** All by compilation.

## Validation

- `dotnet build Sufficit.Identity.sln -c Release` — **14 projects**(including Vault, Management, Components and Tests),**0 warns, 0 errors**.
- `grep` by `<AppIcon`/`<EmptyState`/`<PageHeader`/`<StatusBadge` throughout identity: **zero** occurrences (extinct old names).

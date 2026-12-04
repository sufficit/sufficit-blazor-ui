# SUI adoption in `sufficit-cloud-mobile` — completed

**Data:**2026-08-09**Status:** **CONCLUDADA**. MudBlazor removed completely; expanded SUI library for full coverage; 9 pages + 3 shared + shell migrated. Clean green build (without MudBlazor). **Plano of origin:** [SUI component adoption across consumers](202612040352-ACTIVITY-CONSUMERS-CONSUMER-MIGRATION.md)

## Background

The `sufficit-cloud-mobile` was the most demanding consumer: it had ~202 tags `<Mud*>` directly on pages (tables, tabs, timeline, forms) and 40 wrappers `Suff*`. Unlike Identity, here pages mix everything — there was no component-to-component migration possible. **was decided to build the full library first, migrate at the end**. Theme: blue default (`DefaultSUITheme`, `#2563eb`).

## Entrega

### SUI Library expanded in `sufficit-blazor-ui` (+33 components)

The library has moved from ~11 to **44 components** + 4 services, covering the entire cloud-mobile MudBlazor surface:

| Categoria | Components |
| --- | --- |
| Primitivos | `SUIText`, `SUIAlert`, `SUICard`, `SUIStack`, `SUISpacer`, `SUIDivider` |
| Layout | `SUIGrid`+`SUIItem`, `SUILayout`, `SUIAppBar`, `SUIDrawer`, `SUIContainer` |
| Dados | `SUITable`+`SUITh`+`SUITd`, `SUITabs`+`SUITabPanel`, `SUITimeline`+`SUITimelineItem`, `SUIList`+`SUIListItem`, `SUIProgressLinear` |
| Feedback | `SUIAlert`, `SUIChip`, `SUIStatusBadge`, `SUILink` |
| Forms | `SUITextField`, `SUINumericField`, `SUISelect`+`SUISelectItem`, `SUISwitch`, `SUIAutocomplete` (debounce + templates) |
| Services | `ISUISnackbar`/`SUISnackbarService` + `SUISnackbarHost`, `ISUIDialogService`/`SUIDialogService` + `SUIDialogHost` + `SUIConfirmDialog` |
| Icons | `SUIIcons` expandido: Menu, Logout, Add, Play, Stop, Restart, Cast, Delete, Phone, Dashboard, Pending, Admin, Category, Storage, DataUsage |

### Cloud-mobile fully migrated

- **`MainLayout.razor`** — providers MudBlazor → `SUIThemeProvider` + `SUIDialogHost` + `SUISnackbarHost`; `MudLayout/AppBar/Drawer/Container` → SUI.
- **`NavMenu.razor`** — wrappers `SuffNavLink/SuffNavGroup` → `SUINavLink/SUINavGroup`.
- **9 páginas** (`Home`, `Instances`, `InstanceDetail`, `InstanceNew`, `Operations`, `OperationDetail`, `AdminCapacity`, `AdminInstanceTypes`, `AdminQuotas`) — all ~202 tags `<Mud*>` rewritten to SUI.
- **3 shared** (`ConfirmDeleteDialog`, `OperationStatusChip`, `QuotaMeter`) — including `ConfirmDeleteDialog` rewrite of `MudDialog`/`IMudDialogInstance` for the SUI standard (`SUIDialogReference` via shell).
- **Services** — `IDialogService`/`ISnackbar` (MudBlazor) → `ISUIDialogService`/ `ISUISnackbar` on all pages.
- **Shared public methods** (`Home.StateColor`, `Home.OperationLabel`) migrated from `Color` (enum MudBlazor) to `string` (slug accepted by the SUI).

### MudBlazor removido

- 8 wrappers `Suff*.razor` (+ `.razor.cs`, `.cs`) deleted; `Ui/` directory removed.
- `<PackageReference MudBlazor>` removed from csproj.
- `AddMudServices()` removed from `Program.cs`.
- `<link MudBlazor.min.css>` and `<script MudBlazor.min.js>` removed from `App.razor`.
- `@using MudBlazor` removed from `_Imports.razor`.
- `app.css` deleted (classes `mud-*`/`table-no-records`/`empty-state` replaced by `sufficit-ui.css`).

## Design decisions

- **Enums via strings.** Cloud-mobile calculates colors in runtime (`StateColor()`, `StepColor()`, `ChipColor()`). Instead of forcing typed UI enums, the components (`SUIChip`, `SUIAlert`, `SUIStatusBadge`, etc.) accept `string` lowercase ("success", "error", ...) — migration preserves existing helpers by changing only the type of return from `Color` to `string`.
- **`SUIAutocomplete.SearchFunc` without CancelationToken.** The SUI API uses `Func<string, Task<IEnumerable<T>>>` (without token); `AdminQuotas` involves the local method with `CancellationToken.None` in a lambda.
- **`ConfirmDeleteDialog` rewritten.** The `IMudDialogInstance` + `DialogResult.Ok` pattern has been replaced by `SUIDialogReference` via `[CascadingParameter]`
  + `Dialog.Complete(true/false)`. The `ConfirmAsync` of the SUI service returns `bool`.

## Not claimed

- **Visual verification.** Everything is validated by compilation. The new components (Tabs, Timeline, Table, Autocomplete, Dialog, Snackbar) and the default blue theme (before orange) need browser inspection.
- **`SUIConfirmDialog` within `SUIDialogHost`** — `DynamicComponent` with `CascadingValue` has not been tested in runtime; there may be log details of the dialog that only reveals itself in execution.

## Validation

- `dotnet build` do `sufficit-blazor-ui` — 0 warnings, 0 erros.
- `dotnet build` do `Sufficit.Cloud.Mobile.Web` (limpo, sem MudBlazor) — 0 warnings, 0 erros.
- `grep` by `MudBlazor`/`<Mud`/`Icons.Material`/`ISnackbar`/`IDialogService`/ `AddMudServices` in source: **zero** functional occurrences (residual matches are `ISUISnackbar` substrings).
- `PackageReference` final: `OpenIdConnect` only (auth) + `ProjectReference` to SUI.

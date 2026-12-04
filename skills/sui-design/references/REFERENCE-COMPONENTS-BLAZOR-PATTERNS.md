# Blazor Engineering — Sufficit Standards

Click when building page or component logic on Blazor Server/interactive.

## Contents
- Lifecycle async (regra dura)
- Status and surrender
- Dispose
- Semantic Headings
- Naming e dados
- Render mode per route
- Touch targets
- Contexto multi-tenant (sufficit-cloud-mobile)
- Lesson: detail-by-id always adds

## Lifecycle async (regra dura)

Do not involve I/O asynchronous in `Task.Run`. Choose the hook for the visual contract:

- use `await` in `OnInitializedAsync`/`OnParametersSetAsync` when the state is required for the first surrender; keep the valid component before the first `await`, because Blazor can render while the task is incomplete;
- use `OnAfterRenderAsync(firstRender)` to display the shell first and load data later; protect against reentry and render loading/error explicitly;
- book `Task.Run` for real CPU-bound and isolated work, never as a replacement for `await` on HTTP, bank, or filesystem.

Direct pattern:

```csharp
protected override async Task OnInitializedAsync()
{
    Selection.Changed += OnSelectionChanged;
    await LoadAsync();
}

private async Task LoadAsync()
{
    _loading = true; _error = null;
    try
    {
        _items = await Api.ListAsync();
    }
    catch (ApiException ex) { _error = ex.Message; }
    catch (HttpRequestException) { _error = "Sem conexão com o serviço. Tente novamente."; }
    finally { _loading = false; }
}
```

When shell needs to appear before data:

```csharp
protected override async Task OnAfterRenderAsync(bool firstRender)
{
    if (!firstRender) return;
    await LoadAsync();
    await InvokeAsync(StateHasChanged);
}
```

Trackee `IsLoading`; Show `<SUISkeletonLoader Type="SUISkeletonType.Table" />`. Cancel long operations with `CancellationTokenSource` on `Dispose` when applicable.

## Status and surrender

- From background thread, always `await InvokeAsync(StateHasChanged)` — never `StateHasChanged()` direct.
- `_loading`/`_error`/`_notFound` control render branches (`<SUISkeletonLoader>` / `<SUIAlert>` / `<SUIEmptyState>`). Never pop-in abrupt content.

## Dispose

Components that sign eventos/serviços must `@implements IDisposable` and decode:

```csharp
public void Dispose() => Selection.Changed -= OnSelectionChanged;
```

Otherwise the circuit (Blazor Server) leaks or the heat grows.

## Semantic Headings

Page title = actual `<h1>` (see `REFERENCE-COMPONENTS-COMPOSITION.md` → "Headings"). An `<h1>` per route. `SUIText` with `Typo=h1`–`h6` and `Tag=Auto` already produces the native element; use `SUITextTag` to separate semantic level of appearance. `FocusOnNavigate Selector="h1"` in `Routes.razor` moves foco/anuncia to change the page to the screen reader.

## Naming e dados

- **"Manager", not "Admin"** (`User.IsManager()`).
- **Guid PKs** in new entities (not identity).
- **Comments and commits in English** (Sufficit Convention).
- Constants named in place of magic numbers.

## Render mode per route

Hybrid Apps (`sufficit-cloud-mobile`): default `InteractiveWebAssembly`, but secret routes from servidor/auth circuit force `InteractiveServer`. Do not assume that every page rotates in the same way; auth-gated routes calling APIs server-only should force server.

## Touch targets

≥44px in mobile. RCL raises critical buttons, fields, tabs, switches and close-ups to 44px in viewport touch. Just overwrite domain components that do not use these primes:

```css
.cloud-mobile-shell .domain-action { min-width: 44px; min-height: 44px; }
```

## Contexto multi-tenant (sufficit-cloud-mobile)

contexto/tenant authorization pattern in multi-context Sufficient apps. Reuse when building similar apps.

**Lado Web (BFF):**
- `ContextSelectionState` (per circuit): starts in "all contexts" (`IsAllContexts=true`); `Select(tenantId)` scopa; `SelectAll()` returns to aggregate.
- `ContextSelectionHandler` (DelegatingHandler): applies the filter in calls to the API:
  - **detail-by-id GET** (`/api/v1/instances/{id}`, `/api/v1/operations/{id}`) → always `?scope=all` (id is the scope; the API authorizes;
  - **collections GET** → `?scope=all` only in aggregate mode;
  - **Othercase** → `X-Sufficit-Context-Id: <tenantId>` header.

**API side:**
- `ICallerContext`: `TenantId` (default = `sub` user), `AccessibleTenantIds` (own + `mobile:{contextId}` directives), `CanSelectAnyTenant` (manager/administrator list).
- `ApplyContextScope`: `includeAllContexts` ? (manager sees everything; user sees `AccessibleTenantIds`) : `TenantId == caller.TenantId`.
- `OperationNotFound`/`InstanceNotFound` (`AppProblemException.NotFound`) when the resource is not in the authorized scope.

## Lesson: detail-by-id always adds

**Bug real we fixed in `sufficit-cloud-mobile`:**manager with a selected context opened detail from another tenant → 404 ("Detail unavailable in this context"). Cause: `ApplyContextScope` covert branch filters `TenantId == selecionado`** without manager ** bypass, and the handler only sent `scope=all` into the aggregated circuit.

**Rule:** detail-by-id always searches in aggregate scope — id is scope, server authorizes via `AccessibleTenantIds`/`CanSelectAnyTenant`. The page then re-scopes the circuit to the feature tenant (`Selection.Select(recurso.TenantId)`) for the following calls. Collections and mutations continue to respect the selected context.

When building a detail endpoint by id: accept `?scope=all` and authorize by the accessible caller set; never require unique context header to solve an id.

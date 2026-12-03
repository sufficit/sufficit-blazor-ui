# Render modes

What Sufficit.Blazor.UI does in each Blazor render mode, and what is proven by
a test. Statements here are limited to what `StaticServerRenderingTests`,
`PlainFormSubmissionTests`, `StaticRenderingContractTests` and the browser
suites assert; anything else is marked as not verified.

## Interactive Server and interactive WebAssembly

The mode the library is built and tested for. The catalog browser suite runs
against an interactive server host on Chromium, Firefox and WebKit, and the
showcase suite runs against a static WebAssembly build on Chromium.

`InteractiveAuto` has no dedicated sample or test. The dialog service keeps
requests made before the host subscribes, which is the case the
server-to-WebAssembly hand-over produces; nothing else about that mode is
verified.

## Static server rendering (no interactivity)

Proven:

- Every public component (86) renders its markup through the framework's
  `HtmlRenderer` with a JavaScript runtime that throws on any call. No
  component needs the browser to produce HTML.
- `SUITextField`, `SUINumericField`, `SUISelect`, `SUIAutocomplete`,
  `SUIDateField`, `SUISwitch` and `SUICheckbox` render an `<input>` carrying
  their `Name`, so a plain HTML form posts their current value with no script.
- `SUISwitch` and `SUICheckbox` are driven by the native `:checked` state: they
  toggle and post without a circuit.

Requires interactivity (by design, the control is not a native element):

- Changing the value of `SUISelect`, `SUIAutocomplete` and `SUIDateField`. They
  post the value they were rendered with, but their listbox and calendar open
  through event handlers.
- Everything delivered by a service and a host: dialogs, snackbars, toasts.
- Tabs switching, drawers, menus, popovers, tooltips, table row activation.

Not verified: streaming rendering and enhanced navigation. Components attach
their browser behaviour in `OnAfterRenderAsync`, which enhanced navigation
re-runs for interactive components; no test covers a statically rendered page
being patched by enhanced navigation.

## Prerendering

Prerendering runs the same lifecycle as static rendering, and the static test
above shows that no component calls JavaScript there with default parameters:
browser work starts in `OnAfterRenderAsync` or in an event handler. The browser suites
wait for the interactive circuit (`data-interactive="true"`) before acting,
because a click on prerendered markup has no handler yet.

### Server-loaded tables

Supply the authorized result for the current page, sort and filter to
`SUIDataTable.InitialPage` alongside `LoadPage`. The table renders that
result immediately, including a completed empty page. Subsequent page
changes, filter changes and explicit refreshes call the loader.

The [catalog fixture](../samples/Sufficit.Blazor.UI.Catalog/Components/Pages/TableFirstPage.razor)
loads the initial result in its parent and uses Blazor's `[PersistentState]`
to reuse that result after Interactive Server hydration. Persist only row
data suitable for the selected render mode. Omitting `InitialPage` keeps
the existing interactive first-load behavior.

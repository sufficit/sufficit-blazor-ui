# Blazor competitors and their distinguishing features

Comparison date: 2 December 2026. The SUI reference is source revision `e3c3024`. The server-grid comparison uses upstream API definitions and vendor documentation. The broader library profiles summarize the [independent evaluation](EVALUATION-LIBRARY-2026-12-02-GPT-6-CODEX.md). Performance and accessibility comparisons would require running the same application against each library.

## How a server grid communicates an applied filter

Consider a provisioning operator on page three who selects “Delivered”, clicks Apply, and then opens the next page. The backend needs the delivery criterion, the requested range and a reliable way to discard an older response. The libraries expose different contracts for this workflow.

| Library | What crosses the application boundary | Consequence for the consumer |
|---|---|---|
| MudBlazor | The paged callback receives a zero-based page, page size, sort definitions and filter definitions. Its virtualized callback uses a start index and count, retaining both sets of definitions. | A backend adapter can share filter translation across paged and virtualized screens. It must distinguish a page number from a row offset. [GridState and GridStateVirtualize, v9.14.0](https://github.com/MudBlazor/MudBlazor/blob/v9.14.0/src/MudBlazor/Components/DataGrid/GridState.cs) |
| Radzen Blazor | The grid raises `LoadData` with paging, sorting and filtering arguments. The application supplies the matching count and the requested slice. The example combines text operators and a custom choice filter. | Count the records after filtering and before paging so the pager reflects the same result set as the rows. [LoadData example](https://blazor.radzen.com/datagrid-loaddata) |
| Telerik UI for Blazor | `OnRead` exposes filter descriptors. A filter row offers type-specific editors and configurable debounce. A filter menu supports two criteria and explicit apply/clear actions. | Choose the interaction according to query cost. Typing with debounce suits quick lookups; explicit Apply suits a multi-field search that should issue one request. [Filter row](https://www.telerik.com/blazor-ui/documentation/components/grid/filter/filter-row) · [Filter modes](https://www.telerik.com/blazor-ui/documentation/components/grid/filter/overview) · [OnRead](https://www.telerik.com/blazor-ui/documentation/common-features/data-binding/onread) |
| Sufficit.Blazor.UI | `SUITableSource<TItem>.Create` binds an application-defined filter value to the loader. The callback receives the page/sort query, that filter and a cancellation token. The application owns its editors and the meaning of each filter. | Keep draft edits in the form and replace the source on Apply. The table resets the bound index to zero, retains the applied criteria on subsequent pages and discards stale results. [Source contract](../../src/Components/DataDisplay/SUITableSource.cs) · [Page-three regression](../../tests/Sufficit.Blazor.UI.Tests/AppliedTableFilterTests.cs) |

For provisioning, MAC address, delivery status and sanitization already have domain meanings. Passing those values directly keeps translation to the management API in the application. A generic column editor becomes more valuable when users need to choose fields and operators themselves. The former workflow has a SUI regression test; the latter is an opportunity illustrated by Radzen and Telerik.

## Other libraries in the December evaluation

| Library | Distinguishing feature | When it matters |
|---|---|---|
| Syncfusion | Pivot tables, charts and other specialist controls share a broad component suite. | Compare the specific packages and interactions a reporting application needs. The umbrella package size alone cannot predict browser transfer. [Component catalog](https://www.syncfusion.com/blazor-components) |
| DevExpress | The grid, export and scheduler cover data-intensive workflows. Render-mode support is documented by component. | Check the exact control and interaction when a screen must work during static rendering. [Blazor controls](https://www.devexpress.com/blazor/) · [Render-mode reference](https://docs.devexpress.com/Blazor/405079/enable-interactive-render-mode) |
| Microsoft Fluent UI Blazor | Blazor components and services implement the Fluent design language; some controls wrap Fluent Web Components. | A natural candidate for products that already follow Microsoft interaction and visual conventions. [Project](https://github.com/microsoft/fluentui-blazor) |
| Blazorise | Styling providers expose a shared Blazor component vocabulary over multiple CSS frameworks. | Useful when products share component code but have different host styling requirements. Verify the selected provider in each host. [Project](https://github.com/Megabit/Blazorise) |
| Ant Design Blazor | Implements Ant Design's enterprise patterns and internationalization conventions. | Relevant when a team already specifies forms, tables and navigation in Ant Design terms. [Introduction](https://antblazor.com/en-US/docs/introduce/) |
| HAVIT Blazor | Bootstrap-based components sit alongside optional application-stack packages. | Existing Bootstrap applications can adopt the controls while choosing which supporting packages they need. [Project](https://github.com/havit/Havit.Blazor) |
| BootstrapBlazor | Bootstrap components integrate through service registration, host styles, JavaScript and a root component. | Check those integration points when embedding controls into an existing layout or application shell. [Project](https://github.com/dotnetcore/BootstrapBlazor) |

The broader [open-source survey](2026-12-01-appendices/APPENDIX-MARKET-OPEN-SOURCE.md) and [commercial and headless survey](2026-12-01-appendices/APPENDIX-MARKET-COMMERCIAL-AND-HEADLESS.md) retain the earlier comparison, including libraries outside the Blazor runtime.

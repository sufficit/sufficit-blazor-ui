# Data display

Includes `SUIAudioPlayer`, `SUIText`, `SUIIcon`, `SUIChip`, `SUIStatusBadge`, `SUIList`, `SUITable`, `SUIDataTable`, `SUIPagination`, `SUIStat` and `SUITimeline`.

`SUIText` maps `SUITypo.h1`–`h6` for native headers when `Tag=Auto`; `Tag` lets you choose `Div`, `Span`, `P` or header explicitly. Appearance and semantics are no longer contradictory contracts.

`SUITable.ColumnCount` controls the `colspan` from the void. `SUITh` uses `scope="col"` by default. Row only receives `role="button"` and tabindex when `OnRowClick` exists, with Enter/Space; for distinct actions per line, prefer buttons/links inside the cells. `RowClassFunc` and `RowStyleFunc` allow semantic states without attaching the table to the domain, and `Loading` exposes `aria-busy` with progress. `SUIPagination` keeps track, page and controls accessible; `SUIStat` meets compact operational indicators. Chip and TimelineItem use the enum `*Value` parameters.

`SUIAvatar` renders `img` when `Src` exists, with `alt` coming from `Alt`; if the image fails to load, it falls to `ChildContent` (initial) and tries again when `Src` changes. Without image, `div` receives `role="img"` and `aria-label` when `Alt` is filled; without `Alt`, is `aria-hidden` instead of announcing a meaningless letter. `SizeValue` accepts Small/Medium/Large, `ColorValue` applies color class and `Rounded` replaces circle per rounded square.

`SUITd` is the `RowTemplate` cell in `SUITable`: an `td` whose `DataLabel` turns `data-label`, the label displayed when the table collapses for cards. `SUITableSortLabel<T>` goes inside `SUITh` and renders an `button` because sorting is action and needs keyboard and screen reader. It is controlled by `SortDirection`/`SortDirectionChanged` and Cycla None → Ascending → Descending → None; `AllowUnsorted="false"` returns to Ascending in the third click. The state is announced in hidden text in English by default — locate with `StateDescriptionFactory`. `aria-sort` belongs to `th`, and the consumer derives it from `SortDirection`. `SortBy` and `InitialDirection` are only metadata from
MudTableSortLabel migration; The ordination is still on callback.

`SUITableEmpty` fills `NoRecordsContent` of `SUITable`: icon (`Icon`, `SUIIcons.SearchOff` standard), `Title` with `TitleTypo` (h6 standard) and `Description`, broken in lines by `\n` or, in the absence of it, in the first sentence. `ChildContent` receives actions like "clean filters". The `colspan` comes from `SUITable.ColumnCount`.

## Locable page and by links

`SUIPagination` accepts `PreviousLabel`, `NextLabel`, `PageSizeLabel`, `PageLabel` (`(página, total) => …`), `RangeFormatter` (`(primeiro, último, total) => …`), `EmptyText` and `Disabled` (e.g. during loading). With `PageHref` (`índice => $"?page={índice + 1}"`) anterior/próxima have seen links, to pages routed on the server; the disabled tip does not have `href`.

`SUITableSortLabel` translates the status suffix by `AscendingLabel`, `DescendingLabel` and `UnsortedLabel` (`StateDescriptionFactory` continues to take precedence).

In `StackOnMobile`, an `SUITd` with `DataLabel` involves content in `div.sui-td__value`, which is `display: contents` on the desktop and the second item of the label and value grid on the mobile phone: several children in the cell stay together in the value column.

## Audio playback

`SUIAudioPlayer` receives `Source` (authorized URL or data URI), `Label` accessible, `DownloadName`, `DownloadText` and `ShowDownload`. Uses native controls, only carries metadata initially and does not start automatic playback. The layout adapts the media to the available inline styleless width on the consumer screen. `ErrorText` informs player failure; change `Source` clears the error and restarts the media. Without source, shows `EmptyText`. The component neither seeks credentials nor confirms publication or delivery: it is up to the consumer to resolve the authorized media.


## Asynchronous consultation with SUIDataTable

`SUIDataTable<TItem>` makes up `SUITable` and `SUIPagination`. `LoadPage` receives an unchangeable `SUITableQuery` (zero-based page, size, key and sorting direction) and a cancellation token. Return `SUITablePage<TItem>` with authorized records and `TotalItems`. The application remains responsible for authorization, filters and sorting; in local mode, provide `Items` already ordered. Use `ShowPagination` to enable controlled paginator and callbacks to persist page and page size in the URL.

`QueryKey` identifies context and filters. Change it cancels the previous query, clears the records of the previous scope and initiates another query. Rerendering without a query change does not load the page again. A delayed response does not replace newer results. Initial loading uses skeleton; empty only appears after completion. `ColumnCount` informs the actual colspan of the placeholder and the messages.

`ReloadAsync()` updates the current query. If refresh fails, the table keeps the previous rows and shows a persistent warning that the data may be stale, with a retry button. An initial failure does not announce empty success. `OnLoadError` allows treating authentication and logging in the consumer; exception details are not displayed by the library. `OnRowClick`, `RowKey` and `RowAriaLabelFunc` preserve SUITable grid interaction. When switching from remote to local mode or disposing the component, the pending operation is cancelled. See `SUIDataTableExample.razor` in the display for the executable contract.

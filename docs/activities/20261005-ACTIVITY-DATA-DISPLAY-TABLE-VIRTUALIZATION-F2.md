# Design consolidation — F2: `SUITable` with `Virtualize` opt-in

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Evaluation roadmap 11 item (F2): `SUITable` materialized all lines (`@foreach` over `Items`) with no alternative for large listings. Delivers the `Virtualize` parameter as opt-in; the default path does not change.

## Decisions

- **A single line renderer.** `<tr>` (key, class, style, `aria-label`, `tabindex`, `@onclick`, `@onfocus`) lives in a local function used by both paths — materialized and virtualized. The fusion of the two old `<tr>` (interactive × reading) maintains the identical read-only markup: the interactive attributes solve for `null` when there is no `OnRowClick`.
- Original **Index travels with the item.** `Virtualize<T>` delivers to `ItemContent` only the item; recovering the index by search in the list would err with duplicate values. The virtualized body uses a private `record IndexedRow(Item, Index)` — line classes, roving tabindex and `aria-label` depend on the index.
- **Spacers like `tr`.** The default spacer is `div`; within `tbody` the HTML parser throws it out of the table. `SpacerElement="tr"` keeps geometry within the line group.
- **The wrapper is the scroll container.** First attempt (turn of the page itself) materialized the 100 demo lines: without a finite height container the `Virtualize` does not calculate a window. The `sui-table-wrapper--virtual` class applies `max-height: min(30rem, 60vh)` + `overflow-y: auto` and `table-layout: fixed`. Measured in browser: 23 lines in the 100 DOM, ~3.647 px final spacer.
- **Accessibility of scroller.** Scrollable container without focus by keyboard failure WCAG 2.1.1 — Axe caught (`scrollable-region-focusable`) on the `CaptureNewSurfaces` of showcase. In a read-only table, the wrapper receives `tabindex=0`, `role=region` and `aria-label` (`ScrollLabel`); with `OnRowClick` the lines are already focusable and the wrapper does not win a second tab stop.
- **File budget.** `.razor` has passed 250 lines (252). Instead of raising the budget, the parameters and life cycle went to `SUITable.razor.cs` (markup 78 lines, code-behind ~200).
- **Cost in CSS:** 59.138 B raw / 10.853 gzip / 9.473 brotli, within script budgets (no ratchet).

## documented limitations

- Requires interactive rendering mode; static page shows only the initial lines (prerender enumerates the whole list before the circuit takes over).
- Wrong `ItemSize` causes scroll jitter, not data loss.
- It does not match `StackOnMobile` (variable height cards): the height estimate is no longer valid. Prefer pagination in this case.

## Validation

- Unitary Suite 943/943 (+10: virtualization, focusable wrapper, untouched default path, interactive lines, empty with `Virtualize`).
- `generate-catalog --check` idempotent (73 components) and `check-catalog-examples.py` compiling the 73 standalone examples.
- Regenerated Public API Baseline (`SUI_UPDATE_PUBLIC_API=1`): `ItemSize`, `OverscanCount`, `ScrollLabel`, `Virtualize`.
- Pack com ApiCompat (exit 0, sem CP) + `validate-package.sh` (consumer net10.0 em root e pathbase).
- Local Chromium: catalog + subpath + a11y + visual baselines + performance 44/44; static displaycase 53/53, including the new `Patterns_VirtualizedTableKeepsARowWindowWhileScrolling` test.

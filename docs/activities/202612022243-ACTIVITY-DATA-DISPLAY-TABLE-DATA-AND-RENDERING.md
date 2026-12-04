# Table data and rendering

1. Complete — Consumer baseline: 2,760 passed and 23 skipped. Fixed-window render allocated 265,910 bytes at 1,000 items and 3,431,921 at 100,000.
2. Complete — An owner-supplied InitialPage renders during SSR. The HTTP and hydrated rows share an identifier and pagination invokes the loader.
3. Complete — Virtual rows use a range of indices. Replacement, shrink and duplicate-value regressions passed.
4. Complete — 1,517 component and contract tests passed. The sibling suite passed before and after the change (2,760 passed and 23 skipped). The browser regression passed in Chromium, Firefox and WebKit.

## Allocation measurement

The regression measures managed bytes allocated on the rendering thread in
five warmed bUnit renders, with the same viewport and array-backed integer rows.
On .NET 10, before and after the change:

| Source rows | Before (bytes/render) | After (bytes/render) |
|---:|---:|---:|
| 1,000 | 265,910 | 233,726 |
| 100,000 | 3,431,921 | 231,704 |

The fixed window includes renderer and test framework allocations. Sources
that only implement IEnumerable still need a snapshot for indexed access.
The measurement covers repeated rendering, not browser scroll latency.

## Initial data contract

InitialPage is optional. The parent owns the first authorized query and
persistence across render modes. The browser test verified one loader call
in the initial HTTP response, zero during Interactive Server hydration,
the identical row identifier, and a different page after clicking Next.
See [render modes](../USAGE-RENDERING-RENDER-MODES.md#server-loaded-tables).

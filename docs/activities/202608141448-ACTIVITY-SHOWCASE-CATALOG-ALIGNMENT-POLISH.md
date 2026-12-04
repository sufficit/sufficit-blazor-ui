# Plan — alignment and rhythm of the catalogue

**Status:**Completed** Created:**2026-08-14**Scope:** `SUIChoiceCard`, `SUIPageHeader` and catalog composition

## Confirmed problems

- `SUIChoiceCard` without `IconContent` still booked an initial column of 40 px. Title and description were compressed in this column and the radio indicator appeared in the intermediate column.
- Detailed cards centered the indicator against the entire text block, rather than align it to the beginning of the title.
- the typographical block started with zero pixels after the badges;
- the main header accumulated 49,6 px between component and navigation;
- `FocusOnNavigate` left the native outline tight on the non-interactive `<h1>`.

## Implementation

- [x] create tracks only for leading/trailing actually rendered;
- [x] permit a breach of title and description without truncation;
- [x] align the indicator to the title in detailed cards and center it on simple options;
- [x] normalize the catalog rhythm in 24 px between groups and 4–8 px within a group;
- [x] remove only the outline of the programmatically focused header with `tabindex="-1"`;
- [x] add bUnit and Playwright contracts for classes, useful width, overflow, vertical alignment and gaps;
- [x] update documentation, changelog and four visual baselines;
- [x] run all gates and archive this activity.

## Intermediate evidence

- before: content of the three cards media 40 px; the long title had 390 px overflow; the typographic block gap was 0 px;
- then: the geometric contract passes in 1440 px and 390 px, requiring content above 78% of the card width, maximum overflow of 1 px, maximum displacement of 1,1 px and tokenized gaps;
- solution build: five projects, zero warnings/erros;
- bUnit: 27 approved tests;
- light/desktop and dark/mobile visual inspection approved after two limited refinement passes.

## Rollback

The changes are additive in internal classes and CSS isolation. The rollback consists of restoring the previous fixed grid, removing the typographic wrapper and restoring the four baselines; no public API has been removed or renamed.

## Final evidence

- Release solution: five projects, zero warnings/erros;
- bUnit: 27/27;
- Chromium: 23/23;
- Firefox and WebKit: 21/21 in each engine, plus the two baseline intentional skips and Chromium exclusive forced-colors;
- `1.27.0-test.10` package: RCLs and net9/net10 applications approved in the root and `/app`, including updated CSS isolation;
- entrypoint CSS global remains reproducible in 46.069 bytes gross, 8.830 gzip and 7.719 Brotli;
- comparison of the four approved baselines; final inspection desktop/light and mobile/dark without truncation, displacement or inconsistent rhythm;
- `impeccable --scope layout` detector, diff whitespace and PID verification ended without finding.

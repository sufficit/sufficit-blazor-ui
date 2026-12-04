# Plan completed — colour polishing of primary shares

**Status:**Completed**Created:**2026-08-14**Completed:**2026-08-14**Scope:** SIU palette, filled primary buttons, internal catalog and skill

## Problem confirmed

The catalogue used the same live amber as the accent and surface filled with almost black text. The combination reached 7,84:1 contrast, but produced a heavy visual block and confused two roles: brand highlight and main action.

## Decision implemented

- `Primary` remains as link accent, focus, tabs and contours;
- `PrimaryAction`/`PrimaryActionContrast` are optional palette roles;
- the catalog uses `#b7440e` ember with hot white `#fff7ed` in the filled actions, with 5,11:1 resting contrast;
- existing themes fall back to `Primary`/`PrimaryContrast` and do not require migration;
- hover and pressed only darken the action surface, without filters that also alter text and edge.

## Implementation

- [x] audit contrast, states and color roles on light and dark themes;
- [x] implement optional public tokens and compatible fallback;
- [x] apply the new paper to the completed primary button and to the catalogue;
- [x] cover emission, fallback, contrast, focus, hover and pressured in tests;
- [x] update CSS bundle, internal skill, documentation and changelog;
- [x] update and inspect the four visual baselines;
- [x] executar build estrito, bUnit e Playwright em Chromium/Firefox/WebKit;
- [x] validate the package consumed in net9/net10, at the root and under `PathBase`.

## Final evidence

- Release solution: five projects, zero warnings/erros;
- bUnit: 28/28;
- Chromium: 24/24;
- Firefox and WebKit: 22/22 in each engine, in addition to the two intentional baseline skips and unique Chromium forced-colors;
- `1.27.0-test.11` package: RCLs and net9/net10 applications approved in the root and `/app`;
- Playable bundle: 46.478 bytes gross, 8.884 gzip and 7.757 Brotli;
- four updated baselines; visual inspection desktop/claro and mobile/escuro approved without loss of hierarchy, legibility or state;
- `sui-design` validated skill and `impeccable` final detector without findings;
- diff whitespace and approved accessibility contracts.

## Rollback

Remove both optional fields and the two CSS tokens restores the direct link with `Primary`/`PrimaryContrast`. As fallback already preserves this behavior for consumers who do not adopt the extension, there is no mandatory migration or API breach.

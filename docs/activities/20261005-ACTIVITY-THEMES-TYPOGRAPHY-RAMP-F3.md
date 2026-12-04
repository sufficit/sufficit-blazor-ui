# Design consolidation — F3: typographical ramp decision

**Data:** 2026-10-05 **Branch:** `main`

## Scope

Roadmap 9 Item (F3): `SUITypo` had two families — Material (`h1`–`h6`, `body1/2`, ...) and semantics (`display`/`headline`/`title`/`body`/`label`/`mono`) — and the evaluation asked for an explicit decision instead of keeping the two "only for guarantee". The item was product, not engineering: delivery is decision, consumer orientation and a contract that prevents the decision to break.

## Evidence re-verified before deciding

- The evaluation said that no component uses the 6 semantic members. Confirmed: `SUIDrawer`, `SUIPagination`, `SUIStat` and `SUITableEmpty` use only the Material family; semantic tokens have CSS consumers (`sui-shared-text.css` and `SUIStatusBanner` via `--sui-fs-headline`).
- The semantic family has full theme support (`SUITypography.Fs*` and `LineHeight*`, published by `SUIThemeCssWriter`); The material is only the sizes.

## Decision

- **Direction:** semantic papers for new operating screens — they are paper-featured and size follows function, not document level.
- **Material:**supported and**non** `[Obsolete]` before the next major. The published internal components and consumers depend on it; dialing now would be font break without window. Aligned to the single break window that already removes `[Obsolete]` bridges from migration to `SUIComponentBase`.
- **Option (b) of the evaluation (remove 6 members) discarded:** they have full theme support and consumption in CSS; Remove them would throw away functional work without gain.
- **Not interchangeable:** sizes differ, only `h1`–`h6` have seen native heading under `SUITextTag.Auto` (the semantics render `div`; for page title, `Tag` explicit) and pesos/alturas line diverge. The document brings the nearest neighbor table, with the lines with no equivalent marked.
- **Migration of internal defaults postponed:** change the size of `SUIPagination` or `SUIStat` changes the appearance of all consumers; It's for the major.

## Deliveries

- `docs/DESIGN-TYPOGRAPHY-RAMP.md` (decision, mapping, rules for new code) and entry in the `docs/README.md` index.
- `SUITypo` XML docs: enum header with decision and each semantic paper with token, weight and step Nearest Material.
- `TypographyRampContractTests` (5 contracts): every member has `.sui-text--*` rule; all paper has token of tamanho/altura, property in `SUITypography` and written on the theme; no `[Obsolete]` member; semantics do not render heading under `Auto`; The document cites the six papers.
- No behavior change, CSS or public API: API baseline and CSS budgets intact.

## Validation

- Unit Suite 949/949.

# Design consolidation — V2: Keyboard focus

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `src/styles/sui-foundations.css`, `StyleContractTests`-style sheets.

## Implementado

- Tokens `--sui-focus-ring`, `--sui-focus-offset` (externo, 2px) e `--sui-focus-offset-inset` (interno, -2px) em foundations. O anel herda `--sui-focus-color` do tema, com fallback para a cor primária.
- Replacement of 2px outlines and literal offsets in global and isolated styles. Full-bleed controls preserve the internal focus by token; ChoiceCard and SlidingTabs preserve their specific cor/espessura rings, but use system offset.
- Isolated external offsets of 1px/3px standard 2px. `forced-colors` conserves its native `Highlight` and its literal 2px for operating system contrast.
- Contract testing guarantees declared tokens and absence of 1px/3px offsets in authorial CSS.

## Validation

- `node scripts/build-css.mjs`: passou (raw=57134 bytes, gzip=10542, brotli=9211).
- `dotnet test tests/Sufficit.Blazor.UI.Tests/Sufficit.Blazor.UI.Tests.csproj -v q --nologo`: 902 passed, no faults.

## Next steps

V3: Centralize reduced movement policy, covering CSS portals outside `.sui-root`.

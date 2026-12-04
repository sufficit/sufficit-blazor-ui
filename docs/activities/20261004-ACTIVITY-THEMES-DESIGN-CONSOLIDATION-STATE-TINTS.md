# Design consolidation — interaction state tint scale (`--sui-state-*`)

**Date:**2026-10-04**Branch:**`work/design-consolidation` (worktree `../sufficit-blazor-ui-consolidacao`)**Evaluation item:**V1 (interaction dyes are scattered magic numbers)**Commit:** `7d7d0f7`

## What's changed?

- Added the `src/styles/sui-foundations.css` status scale:
  - `--sui-state-hover` (8%), `--sui-state-selected` (12%),
    `--sui-state-pressed` (16%), `--sui-state-soft` (20%) —
    todos derivados de `--sui-color-primary` via `color-mix`.
- `--sui-color-primary-soft` virou **compatibility aliases** de `--sui-state-selected` (light e dark). O default C# (`SUIPalette.PrimarySoft`, 14%) **no** it was changed at this stage; the default alignment is for the parity stage. dark/escrita of theme, which decides the unique source of value.
- Migrated consumers:
  - Nav hover: `color-mix(… 7%)` → `var(--sui-state-hover)`
  - Active nav: `color-mix(… 11%)` → `var(--sui-state-selected)`
  - Rail trigger hover/aberto: `color-mix(… 12%)` → `var(--sui-state-selected)`
  - `SUICardHeader` icon container: `color-mix(… 10%)` → `var(--sui-state-selected)`
- `src/wwwroot/sufficit-ui.css` recompilado (`npm run build:css`): raw 56931 B, gzip 10517 B, brotli 9154 B.

## Design decisions

- 7%→8% and 11%→12%: imperceptible difference; the scale gains memory (8/12/16/20, 4 steps) without relevant visual change.
- Non-interactive **Tints** were off the scale of purpose: `--sui-nav-accent` (38%/62% textual accent) and the `SUIPageHeader--prominent` border (14% over `--sui-border`) have their own semantics; Forcing them on the scale would create the wrong coupling.

## Validation

- `dotnet build src/Sufficit.Blazor.UI.csproj` — OK, 0 warnings.
- `node scripts/build-css.mjs` — OK, sem estouro de budget.
- Grep confirms that no module further defines its own percentage of primary tint for states (remains only the scale definitions and the cases of deliberate accent above).

## Next steps (roadmap P0)

1. Focus tokens (`--sui-focus-ring`, `--sui-focus-offset`, insert) — V2.
2. Global rule of `prefers-reduced-motion` — V3.
3. Tokens de motion (`--sui-dur-*`, `--sui-ease-*`), raio de controle e nav — V4/V5/V7.

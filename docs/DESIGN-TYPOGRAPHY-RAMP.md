# Typography ramp

`SUITypo` has two member families. This document records the decision on which one is the path to new screens, what happens to the other and how to translate between the two. Origin: 2026-10-04 evaluation item F3.

## The decision

| Family | Members | Purpose |
| --- | --- | --- |
| **Operational semantics** | `display`, `headline`, `title`, `body`, `label`, `mono` | **Direction** for new operating screens |
| **Material** | `h1`–`h6`, `subtitle1/2`, `body1/2`, `button`, `caption`, `overline` | **Supported** for API and existing themes |

Why semantics is the direction:

- **Each role can be themed.** `SUITypography` exposes `FsDisplay`, `FsHeadline`, `FsTitle`, `FsBody`, `FsLabel`, `FsMono` and the corresponding `LineHeight*` line heights; `SUIThemeCssWriter` publishes everything as `--sui-fs-*` / `--sui-lh-*`. A consumer changes the whole role in the subject, without own CSS.
- **Size follows the typography role.** On dense screens the page title rarely needs 2,5 rem from `h1`; the `display` role uses an `clamp` from 1,55 to 2,25 rem.
- **The ramp Material remains required today.** All internal components (`SUIDrawer`, `SUIPagination`, `SUIStat`, `SUITableEmpty`) use it, and there are consumers published. There's nothing to remove now.

The contract preserves the Material family and defaults of `SUIDrawer`, `SUIPagination`, `SUIStat` and `SUITableEmpty`. A future replacement proposal needs a migration route for active uses and consumer validation. A removal requires zero use in scanning. [Review log](activities/202612031508-ACTIVITY-THEMES-TYPOGRAPHY-DECISIONS.md).

## Families are not interchangeable

Swap `h3` for `headline` **Change the size and element**:

1. **Different sizes.** There is no exact equivalence — the table below is from *neighbourliest*, to guide screen migration, not for search and replacement.
2. **Only `h1`–`h6` render native headings automatically.** With `SUITextTag.Auto`, the six semantic members render `div`. For page title with header semantics, explicitly tag: `<SUIText Typo="SUITypo.display" Tag="SUITextTag.H1">`.
3. **Weights and line heights may differ.** `title` and `h6` have 600 weight, with line heights of 1,2 and 1,5. `label` has 500 weight, while `caption` usually inherits the 400 weight.

## Mapping by nearest size

Default values of the theme; the consumer's theme can change them.

| Material | Tamanho | Nearer semantic | Tamanho | Observation |
| --- | --- | --- | --- | --- |
| `h1` | 2,5 rem | — | — | Greater than `display` (max. 2,25 rem; maintain `h1` |
| `h2` | 2 rem | `display` | 1,55–2,25 rem | Page title |
| `h3` | 1,6 rem | `display` / `headline` | 1,28 rem | Depends on the density of the screen |
| `h4` | 1,35 rem | `headline` | 1,28 rem | Dominant State or Diagnosis |
| `h5` | 1,15 rem | `title` | 1 rem | Card title or section |
| `h6`, `subtitle1` | 1 rem | `title` | 1 rem | Same size; 600 weight and 1,2 line height |
| `subtitle2`, `body2` | 0,875 rem | `body` | 0,875 rem | Same size |
| `body1` | 1 rem | — | — | Greater than `body`; maintain `body1` |
| `caption` | 0,75 rem | `label` | 0,75 rem | Same size; weight 500 |
| `button`, `overline` | 0,875 / 0,6875 rem | — | — | Non-equivalent paper |
| — | — | `mono` | 0,76 rem | No Counterparty Material |

Lines with "—" have no semantic destination: continue on the Material ramp.

## Rules for new code

- New operating screen: start with semantic papers.
- Needs native header (accessibility, order of titles): `Tag` explicit.
- Do not mix the **families inside a single** card: two sized vocabularies on the same surface is what the evaluation called "an orphaned enum".
- New internal library component: use semantic papers; existing ones only preserve their standards. Review explicit changes per screen, including hierarchy, line height, and theme variants on desktop and mobile.

## What the test guarantees

`TypographyRampContractTests` prevents the decision from breaking down in silence: every member of `SUITypo` has its `.sui-text--*` rule; all semantic paper has token of size and height of line, property in `SUITypography` and written on the theme; current members remain available without `[Obsolete]`; and this document continues to quote the six papers.

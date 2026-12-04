# Stat (`SUIStat`)

Indicator card: featured number, label, variation, caption and mini chart.

## Anatomy and reading order

Always in the same order in all cards: **value**(with optional `Unit`),**rotulo**, **variation**(`Delta` + `Trend`) and**legenda**(`Caption`), and the**mini graphic** (`Sparkline`) in the footer, without axes or caption. The icon is in a block in the corner, dyed in the color of the card, and repeats itself large and weaned as a watermark in non-neutral appearances.

## Appearances (`Appearance`)

| Valor | Usage |
|---|---|
| `Plain` (default) | Neutral. For secondary indicators. |
| `Soft` | Background dyed in color, value in color. For support indicators. |
| `Gradient` | Strong diagonal gradient, clear text. For 1–2 indicators that should draw attention. |
| `Image` | Image (`BackgroundImage`) under gradient in color; without URL uses built-in wave pattern. |

Do not use the same treatment on all cards: a wall of equal cards does not prioritize anything. Book `Gradient` for what matters now (e.g. queue with call waiting) and change appearance when the state changes.

## Variation with "good" meaning

`Trend` says where the number went; The color says if that's good. In metrics where smaller is better (leaving, waiting, error, latency), use `HigherIsBetter="false"`: a drop appears green. Say the `Caption` comparison window ("vs. yesterday").

## Loading and change of value

- `Loading="true"` shows a skeleton with the format of the card (no layout jump when the data arrives).
- When `Value` changes, the number gives a short highlight; If the previous value and the new one are whole, it counts to the new one.
- All of this is controlled by [`SUIAnimation`](../USAGE-MOTION-ANIMATIONS.md) (`Animation` in the card or application pattern).

## Acessibilidade

- The text in `Gradient`/`Image` is white on the dark color in the dark theme (`[data-sui-theme="dark"]`).
- With `prefers-contrast: more`, the effects come out and the background turns solid color.
- Watermark and mini graphic are `aria-hidden`; the variation has `aria-label` with the direction.
- `BackgroundImage` only accepts relative URL, `http(s)` or `data:` without quotation marks, parentheses or semicolon.

## References consulted (22/10/2026)

MudBlazor does not have a stat card component: the panels made with it make up `MudPaper` + `MudIcon`. The references used were:

- [SaaS metric/KPI card UX patterns](https://www.saasui.design/blog/saas-metric-kpi-card-ux-patterns): order value → label → variation → graphic, comparison with period, color by the sense of "good" (inverted in churn/erro/latência), few highlighted cards, skeleton in loading, distinguish "without given" from zero.
- [KPI sparkline cards (shadcn/ui, Creative Tim)](https://www.creative-tim.com/ui/block/kpi-sparkline-cards): top variation seal, 12 points sparkline, reverse logic to churn.
- [Spark charts (Preline)](https://preline.co/blocks/data-display/spark-charts/): mini chart in the bottom half of the card.
- [Stat Card (21st.dev)](https://21st.dev/@konsstepnov/components/stat-card.md): icon, variation with `lowerIsBetter`, SVG sparkline.
- [StatsCard (xertica-ui)](https://cdn.jsdelivr.net/npm/xertica-ui@2.5.3/docs/components/stats-card.md) e [PhoenixKit StatCard](https://phoenix-kit.hexdocs.pm/PhoenixKitWeb.Components.Core.StatCard.html): card em gradiente com ícone e tema por cor.
- [KPI card example (FanRuan)](https://gallery.fanruan.com/kpi-card-example): cards that rearrange on small screens.

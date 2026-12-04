# Layout

Includes Layout, AppBar, Drawer, Container, Grid/Item, Stack, Spacer, Divider, Card and PageHeader. PageHeader always renders `header` with `h1`; `LeadingContent` is preferable to eyebrow for interactive navigation.

`SUISection` combines CardHeader and CardContent for titrated operating sections with optional icon slots and actions. Use it when the same section needs to appear on more than one surface; point content can continue composing `SUICard` directly. Its content blocks follow, by default, a vertical flow with `ContentSpacing="4"` (16px), preventing alerts, fields and groups from sticking together. Use another 0 scale value to 6 when section density requires; book `ContentSpacing="0"` for content that fully controls your own layout.

With `Actions`, the header becomes a decision line: title and description on the left occupy the line, the actions stay at the end of it and break down the text when it would be less than 16rem (mobile), instead of squeezing it.

`ToneValue` marks a consequence section — the "hazard zone": `SUITone.Danger` for loss (delete, revoke) and `SUITone.Warning` for interruption. Only the border and the title receive the color of the tone; the description remains neutral and the section maintains size and position (color distinguishes, does not create hierarchy; see `docs/DESIGN-LAYOUT-VISUAL-HIERARCHY.md`). No tone, or with Neutral/Info/Success, the marking is the same as before. Exits by classes (`sui-section--tone`, `sui-section--danger|warning`), secure under strict CSP.

```razor
<SUISection Title="Excluir tema" Description="Não pode ser desfeito." ToneValue="SUITone.Danger">
    <Actions><SUIButton ColorValue="SUIColor.Error" OnClick="AskDelete">Excluir</SUIButton></Actions>
    <ChildContent>@* formulário de confirmação, quando aberto *@</ChildContent>
</SUISection>
```

Followed sections never touch: outside a container, `.sui-section + .sui-section` applies `Gap` (16px by default); within `SUIStack`/`SUIGrid` the container gap already separates.

`SUIStack` applies `Spacing` (0–6, 3 standard) by CSS classes of the library. This keeps the range between children in applications with CSP without `unsafe-inline`; `Style` is available only for explicit customer personalizations. To separate a header from your explanation, compose both as direct stack children and remove own margins that can duplicate the interval.

Permanent Drawer participates in the flow on desktop. Temporary Drawer uses logical axis, works on RTL and occupies the `--sui-z-drawer` level. Spacing tokens, radius and elevation come from the theme; do not replicate z-index numbers in the consumer.

`SUICardActions` is the `SUICard` action footer after `SUICardContent`: an `div` with the `sui-card__actions` class, without its own semantics, which receives the buttons. `AlignEnd` aligns the actions at the end of the line instead of the beginning; unmapped attributes go to the root.

`SUIGrid.Gap` controls the gutter in steps of 4 px (0–12), with CSP compatible CSSOM. When omitted, retains the behaviour of `Spacing` (boolean); zero removes the gutter.

`SUIDivider.Vertical` renders a separator with accessible orientation and stretch in a flex line; the horizontal pattern remains a native `hr`.

Temporary and compact responsive drawers include editable fields in their visible focus loop. A nested modal or interactive native popover owns Escape before the drawer; closing it preserves the underlying navigation and restores its trigger.

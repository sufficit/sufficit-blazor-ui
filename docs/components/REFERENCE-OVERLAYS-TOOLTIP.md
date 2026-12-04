# SUITooltip

It involves content in an anchovy and publishes `aria-describedby` only while the tooltip is active. `Text`, `Placement`, `ShowDelay`, `HideDelay`, `Arrow` and `Disabled` control the experience; essential content should never exist only in tooltip.

The module creates a single shared portal in `body`, positions Left/Right/ Top/Bottom and clears timers, listeners, ARIA attributes and portal when the last instance is discarded. Global styles stay at `sui-portals.css` because the portal is off the Razor scope.

## Title, rich body and permanent description

`Title` and `Content` (markup) assemble a tooltip with title and body; the content is rendered into a hidden and cloned element in the portal when opening. `PersistentDescription="true"` keeps this text in the DOM (visually hidden) and connects it to the trigger by `aria-describedby` from the connection — help icons are described even closed, no spans hidden in the consumer.

```razor
<SUITooltip Title="Escopos" PersistentDescription="true">
    <Content>Separe por espaço, ex.: <code>openid profile</code>.</Content>
    <ChildContent><SUIIconButton Icon="info" Title="Ajuda sobre escopos" /></ChildContent>
</SUITooltip>
```

## Touch

Touch has no hover, so holding the anchor for 450 ms shows the tooltip, including on a disabled control. It stays while held and for 1.5 s after release, and that release does not run the control's action. A short tap runs the action without showing the tooltip. Keyboard focus still opens it.

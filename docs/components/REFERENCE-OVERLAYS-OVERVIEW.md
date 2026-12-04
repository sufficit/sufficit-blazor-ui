# Overlays

Tooltip and Dialog manage their own interop ES module. Host does not include SUI scripts. Tooltip is the only visual surface created in `body`; That's why your rule lives in `sui-portals.css`. Dialog remains in the Razor tree and the host must exist only once. See [Tooltip](REFERENCE-OVERLAYS-TOOLTIP.md) and [Dialog](REFERENCE-OVERLAYS-DIALOG.md).

`SUIConfirmDialog` and `SUIDecisionDialog` are dialog bodies: they render only message and actions and receive `SUIDialogReference` by cascade; title, `role="dialog"` and focus come from `SUIDialogHost`. `ISUIDialogService.ConfirmAsync` opens `SUIConfirmDialog` (the default labels are `Cancelar` and `Confirmar` in `Error` mode) and returns `bool`. `SUIDecisionDialog` opens by `ShowAsync<SUIDecisionDialog>(title, parameters)` with mandatory `Message`, `Description`, `PrimaryText`/`SecondaryText`/ `CancelText` (the default labels are `Sim`, `Não`, and `Cancelar`) and `PrimaryColor`/`SecondaryColor`; `Result` complete with `true`, `false` or `null` for cancellation.


`SUIPopup` is a non-modal interactive surface with `Open`/`OpenChanged` status. The consumer provides the trigger in `ChildContent` and the content in `Content`, keeping the consumer and Identity shells. Unlike a text tip, display `role=dialog` and an accessible `Label`. The trigger shall reflect the same state in `aria-expanded`; `PanelId` allows to connect `aria-controls`. The native top layer avoids cutting through the drawer, and positioning follows resize/scroll and variable content. Escape closes the top panel and returns focus to the trigger; external click closes without stealing target focus. The library does not focus when opening, allowing hover and
Tab navigation without unexpected transfers. Do not use this surface to replace a confirmation modal dialogue. See `SUIPopupExample.razor`.

`SUIDialogOptions.MaxWidth` sets the width limit (240–1600 px, always limited to viewport). `CloseOnBackdropClick`, `CloseOnEscape` and `ShowCloseButton` preserve explicit cancellation policies in editors; the actions of the component continue to complete `SUIDialogReference` normally. The three Booleans are true by default.

## Context menu

`SUIContextMenu` opens a native top-layer popover. Render the action items as `ChildContent`, give the surface a localized `Label` and mark its actions with `role="menuitem"`. Set `Request` to a new `SUIContextMenuRequest` to open or reposition it. Use `FromMouse` for pointer activation, and a request with only the trigger ID for the Menu key or Shift+F10. The trigger should be focusable and uses `aria-haspopup="menu"`.

Use `OnDismiss` to clear the request on Escape or light dismissal. Clear it when an action completes as well. The menu clamps to the visible viewport, supports arrow and Home/End navigation, and restores focus to the trigger when appropriate. A click on another focusable element keeps focus there. The default uses the normal SUI opaque surface. See `SUIContextMenuExample.razor`.

# Dialog

Register `AddSufficitUI()` and place a single `SUIDialogHost` in the interactive root. Open content by `ISUIDialogService`; `ConfirmAsync` returns the result without blocking the renderer.

The host defines `role="dialog"`, `aria-modal`, associated title, moves focus inside, holds Tab/Shift+Tab, closes by Escape and restores the trigger. Replace an active dialog updates the reference without accumulating listeners. The global focus module and tracker are re-counted and discarded when the host leaves.

On compact screens (up to 599.98px) the dialog occupies the entire screen, with the safe areas respected, over `--sui-overlay-compact-background` (standard: surface).

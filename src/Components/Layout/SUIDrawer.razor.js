// Both components use the same versioned module and its single layer stack.
const { attachModal } = await import('../../sui-modal.js' + new URL(import.meta.url).search);

export function initialize(drawer, dotNetReference, breakpoint, variant) {
    // Blazor can remove the render tree before this queued interop call arrives.
    if (!(drawer instanceof HTMLElement)) return { setOpen() {}, dispose() {} };
    // A callback may race with a circuit disconnect.
    const call = (...args) => dotNetReference.invokeMethodAsync(...args).catch(() => {});
    const media = variant === 'responsive' ? matchMedia(`(max-width:${breakpoint - .02}px)`) : null;
    let closeModal;

    const notifyCompact = () => call('SetCompactStateAsync', variant === 'temporary' || !!media?.matches);
    media?.addEventListener('change', notifyCompact);
    notifyCompact();

    return {
        setOpen(open, compact) {
            if (open && compact && !closeModal) {
                closeModal = attachModal(drawer, {
                    initialFocus: () => drawer.querySelector('[data-sui-drawer-close]') || drawer,
                    // A native or not-yet-attached dialog can own the keyboard above the drawer.
                    ownsKeyboard: () => ![...document.querySelectorAll('dialog[open],[role="dialog"][aria-modal="true"]')]
                        .some(element => element !== drawer && !element.contains(drawer)
                            && element.getClientRects().length && getComputedStyle(element).visibility !== 'hidden'),
                    hasOpenPopover: () => !!document.querySelector(':popover-open:not([role="tooltip"])'),
                    dismiss: () => call('CloseFromKeyboardAsync'),
                });
            } else if ((!open || !compact) && closeModal) {
                closeModal();
                closeModal = undefined;
            }
        },
        dispose() {
            media?.removeEventListener('change', notifyCompact);
            closeModal?.(false);
        },
    };
}

// Both components use the same versioned module and its single layer stack.
const { attachModal } = await import('../../sui-modal.js' + new URL(import.meta.url).search);

function readState(key) {
    try { return JSON.parse(localStorage.getItem(key) || 'null'); } catch { return null; }
}

export function initialize(drawer, dotNetReference, breakpoint, variant, stateKey) {
    // Blazor can remove the render tree before this queued interop call arrives.
    if (!(drawer instanceof HTMLElement)) return { setOpen() {}, saveState() {}, dispose() {} };
    // A callback may race with a circuit disconnect.
    const call = (...args) => dotNetReference.invokeMethodAsync(...args).catch(() => {});
    const media = variant === 'responsive' ? matchMedia(`(max-width:${breakpoint - .02}px)`) : null;
    let closeModal;
    // Device Back: the history entry pushed while a compact drawer is open.
    let marker = null;
    const onPop = () => {
        if (!marker || history.state?.suiDrawer === marker) return;
        dropMarker(false);
        call('CloseFromBackAsync');
    };
    function dropMarker(goBack) {
        const current = marker;
        marker = null;
        removeEventListener('popstate', onPop);
        // Closed with the entry still on top (close button, backdrop, Escape): remove it.
        // After a navigation from inside the drawer the entry sits behind the new page.
        if (goBack && current && history.state?.suiDrawer === current) history.back();
    }

    const notifyCompact = () => {
        const compact = variant === 'temporary' || !!media?.matches;
        call('SetCompactStateAsync', compact);
        if (stateKey && !compact) {
            const stored = readState(stateKey);
            call('RestoreStateAsync', typeof stored?.open === 'boolean' ? stored.open : null,
                typeof stored?.rail === 'boolean' ? stored.rail : null);
        }
    };
    media?.addEventListener('change', notifyCompact);
    notifyCompact();

    return {
        setOpen(open, compact, fullScreen, lockScroll, closeOnBack) {
            if (open && compact && !closeModal) {
                closeModal = attachModal(drawer, {
                    initialFocus: () => drawer.querySelector('[data-sui-drawer-close]') || drawer,
                    // A native or not-yet-attached dialog can own the keyboard above the drawer.
                    ownsKeyboard: () => ![...document.querySelectorAll('dialog[open],[role="dialog"][aria-modal="true"]')]
                        .some(element => element !== drawer && !element.contains(drawer)
                            && element.getClientRects().length && getComputedStyle(element).visibility !== 'hidden'),
                    hasOpenPopover: () => !!document.querySelector(':popover-open:not([role="tooltip"])'),
                    dismiss: () => call('CloseFromKeyboardAsync'),
                    lockScroll: !!lockScroll,
                });
                if (closeOnBack && !marker) {
                    marker = crypto.randomUUID?.() ?? String(Math.random());
                    history.pushState({ suiDrawer: marker }, '');
                    addEventListener('popstate', onPop);
                }
            } else if ((!open || !compact) && closeModal) {
                closeModal();
                closeModal = undefined;
                dropMarker(true);
            }
        },
        saveState(open, rail) {
            try { localStorage.setItem(stateKey, JSON.stringify({ open, rail })); } catch { /* storage blocked */ }
        },
        dispose() {
            media?.removeEventListener('change', notifyCompact);
            closeModal?.(false);
            dropMarker(false);
        },
    };
}

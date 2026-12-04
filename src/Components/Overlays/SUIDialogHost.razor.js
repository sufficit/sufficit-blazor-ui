// Both components use the same versioned module and its single layer stack.
const { attachModal } = await import('../../sui-modal.js' + new URL(import.meta.url).search);

const dialogStates = new WeakMap();
let lastFocusedElement = null;
let connectedHosts = 0;

function trackFocus(event) {
    // Setting the previous layer inert can move focus to the body before
    // openDialog runs. Keep the opener inside that layer as well.
    if (event.target instanceof HTMLElement && event.target !== document.body) {
        lastFocusedElement = event.target;
    }
}

export function connectDialogHost() {
    connectedHosts += 1;
    if (connectedHosts === 1) {
        document.addEventListener('focusin', trackFocus, true);
    }
}

export function disconnectDialogHost() {
    connectedHosts = Math.max(0, connectedHosts - 1);
    if (connectedHosts === 0) {
        document.removeEventListener('focusin', trackFocus, true);
        lastFocusedElement = null;
    }
}

export function openDialog(dialog, dotNetReference) {
    if (!dialog?.isConnected) return;

    closeDialog(dialog, false);
    const active = document.activeElement;
    const opener = active instanceof HTMLElement && active !== document.body
        ? active
        : lastFocusedElement;

    dialogStates.set(dialog, attachModal(dialog, {
        opener,
        lockScroll: true,
        hasOpenPopover: () => !!dialog.querySelector('[popover]:popover-open'),
        dismiss: event => {
            event.stopPropagation();
            void dotNetReference.invokeMethodAsync('DismissFromKeyboardAsync').catch(() => {});
        },
        recoverOpener: true,
    }));
}

export function closeDialog(dialog, restoreFocus = true) {
    const close = dialogStates.get(dialog);
    dialogStates.delete(dialog);
    close?.(restoreFocus);
}

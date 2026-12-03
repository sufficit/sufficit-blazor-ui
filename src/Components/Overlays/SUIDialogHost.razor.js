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

// The page behind a dialog does not scroll. The scrollbar it loses is paid
// back as padding so the content does not shift sideways; both values go
// through the CSSOM, which a strict style policy allows.
let scrollLocks = 0;
let scrollRestore = null;

function lockPageScroll() {
    scrollLocks += 1;
    if (scrollLocks !== 1) return;
    const root = document.documentElement;
    const gutter = window.innerWidth - root.clientWidth;
    scrollRestore = { overflow: root.style.overflow, padding: root.style.paddingInlineEnd };
    root.style.overflow = 'hidden';
    if (gutter > 0) root.style.paddingInlineEnd = `${gutter}px`;
}

function unlockPageScroll() {
    scrollLocks = Math.max(0, scrollLocks - 1);
    if (scrollLocks !== 0 || !scrollRestore) return;
    const root = document.documentElement;
    root.style.overflow = scrollRestore.overflow;
    root.style.paddingInlineEnd = scrollRestore.padding;
    scrollRestore = null;
}

function focusableElements(dialog) {
    return [...dialog.querySelectorAll(
        'a[href], button:not([disabled]), input:not([disabled]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])')]
        .filter(element => element.tabIndex >= 0 && !element.matches(':disabled')
            && !element.closest('[hidden], [inert], [aria-hidden="true"]')
            && element.getClientRects().length > 0 && getComputedStyle(element).visibility === 'visible');
}

function elementPath(element) {
    const path = [];
    let current = element;
    while (current && current !== document.body) {
        const parent = current.parentElement;
        if (!parent) {
            return null;
        }

        path.unshift([...parent.children].indexOf(current));
        current = parent;
    }
    return current === document.body ? path : null;
}

function resolveElementPath(path) {
    let current = document.body;
    for (const index of path || []) {
        current = current?.children[index];
        if (!current) {
            return null;
        }
    }
    return current instanceof HTMLElement ? current : null;
}

export function openDialog(dialog, dotNetReference) {
    if (!dialog?.isConnected) {
        return;
    }

    closeDialog(dialog, false);
    const activeElement = document.activeElement instanceof HTMLElement
        ? document.activeElement
        : null;
    const previousFocus = activeElement && activeElement !== document.body
        ? activeElement
        : lastFocusedElement;

    const onKeyDown = event => {
        // Only the dialog on top answers the keyboard; the ones under it are inert.
        if (dialog.closest('[inert]')) {
            return;
        }

        if (event.key === 'Escape') {
            // A nested date field or select handles Escape before the dialog.
            if (dialog.querySelector('[popover]:popover-open')) {
                return;
            }

            event.preventDefault();
            event.stopPropagation();
            void dotNetReference.invokeMethodAsync('DismissFromKeyboardAsync');
            return;
        }

        if (event.key !== 'Tab') {
            return;
        }

        const focusables = focusableElements(dialog);
        if (focusables.length === 0) {
            event.preventDefault();
            dialog.focus();
            return;
        }

        const first = focusables[0];
        const last = focusables[focusables.length - 1];
        const active = document.activeElement;
        if (event.shiftKey && (active === first || !dialog.contains(active))) {
            event.preventDefault();
            last.focus();
        } else if (!event.shiftKey && active === last) {
            event.preventDefault();
            first.focus();
        }
    };

    document.addEventListener('keydown', onKeyDown, true);
    const removal = new MutationObserver(() => {
        if (!dialog.isConnected) closeDialog(dialog, false);
    });
    removal.observe(document.body, { childList: true, subtree: true });
    lockPageScroll();
    dialogStates.set(dialog, {
        removal,
        previousFocus,
        previousFocusPath: elementPath(previousFocus),
        onKeyDown,
    });
    queueMicrotask(() => {
        if (!dialog.isConnected) {
            return;
        }

        const first = focusableElements(dialog)[0];
        (first || dialog).focus();
    });
}

export function closeDialog(dialog, restoreFocus = true) {
    const state = dialogStates.get(dialog);
    if (!state) {
        return;
    }

    document.removeEventListener('keydown', state.onKeyDown, true);
    state.removal.disconnect();
    dialogStates.delete(dialog);
    unlockPageScroll();
    if (restoreFocus) {
        const restore = () => {
            const active = document.activeElement;
            if (active && active !== document.body && !dialog.contains(active)) {
                return;
            }

            const target = state.previousFocus?.isConnected
                ? state.previousFocus
                : resolveElementPath(state.previousFocusPath);
            if (target && !target.matches(':disabled')) {
                target.focus();
            }
        };

        restore();
        requestAnimationFrame(() => requestAnimationFrame(restore));
        window.setTimeout(restore, 100);
    }
}

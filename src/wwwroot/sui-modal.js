const layers = [];
const removal = new MutationObserver(() => {
    for (const layer of [...layers]) {
        if (!layer.root.isConnected) layer.close(false);
    }
});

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

function focusableElements(root) {
    return [...root.querySelectorAll(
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
    if (!path) return null;
    let current = document.body;
    for (const index of path) {
        current = current?.children[index];
        if (!current) {
            return null;
        }
    }
    return current instanceof HTMLElement ? current : null;
}

function handleKeyDown(event) {
    if (event.defaultPrevented || (event.key !== 'Escape' && event.key !== 'Tab')) return;
    const layer = layers.findLast(({ root, ownsKeyboard }) =>
        root.isConnected && !root.closest('[inert]') && (!ownsKeyboard || ownsKeyboard()));
    if (!layer) return;

    const { root, dismiss, hasOpenPopover } = layer;
    if (event.key === 'Escape') {
        if (hasOpenPopover?.()) return;
        event.preventDefault();
        dismiss(event);
        return;
    }

    const focusables = focusableElements(root);
    const first = focusables[0] || root;
    const last = focusables.at(-1) || root;
    const active = document.activeElement;
    const outside = active === root || !root.contains(active);
    if (outside || (event.shiftKey ? active === first : active === last)) {
        event.preventDefault();
        (event.shiftKey ? last : first).focus();
    }
}

export function attachModal(root, {
    dismiss, hasOpenPopover, ownsKeyboard, initialFocus,
    opener = document.activeElement, lockScroll = false, recoverOpener = false,
}) {
    if (!root?.isConnected) return () => {};

    const openerPath = recoverOpener ? elementPath(opener) : null;
    const layer = { root, dismiss, hasOpenPopover, ownsKeyboard, close };
    if (layers.length === 0) {
        document.addEventListener('keydown', handleKeyDown, true);
        removal.observe(document.body, { childList: true, subtree: true });
    }
    layers.push(layer);
    if (lockScroll) lockPageScroll();
    queueMicrotask(() => {
        if (layers.at(-1) === layer && root.isConnected && !root.closest('[inert]')) {
            (initialFocus?.() || focusableElements(root)[0] || root).focus();
        }
    });
    return close;

    function close(restoreFocus = true) {
        const index = layers.indexOf(layer);
        if (index < 0) return;
        layers.splice(index, 1);
        if (layers.length === 0) {
            document.removeEventListener('keydown', handleKeyDown, true);
            removal.disconnect();
        }
        if (lockScroll) unlockPageScroll();
        if (!restoreFocus) return;
        restore();
        if (recoverOpener) {
            // Blazor can replace the opener in the render after close.
            requestAnimationFrame(() => requestAnimationFrame(restore));
            window.setTimeout(restore, 100);
        }
    }

    function restore() {
        if (recoverOpener) {
            if (layers.some(l => l.root === root)) return;
            const active = document.activeElement;
            if (active && active !== document.body && !root.contains(active)) return;
        }
        const target = opener?.isConnected ? opener : resolveElementPath(openerPath);
        if (target?.isConnected && !target.matches(':disabled') && !target.closest('[inert]')) target.focus();
    }
}

// Hides the app bar while the page scrolls down and shows it again on the way up.
// The state is a data attribute, so a Blazor render of the class list keeps it.
const attribute = 'data-sui-scroll-hidden';

export function hideOnScroll(bar) {
    if (!(bar instanceof HTMLElement)) return { dispose() {} };
    let last = Math.max(scrollY, 0);
    let frame = 0;
    const update = () => {
        frame = 0;
        const y = Math.max(scrollY, 0);
        if (Math.abs(y - last) < 6) return;
        const hide = y > last && y > bar.offsetHeight && !bar.contains(document.activeElement);
        bar.toggleAttribute(attribute, hide);
        last = y;
    };
    const onScroll = () => { frame ||= requestAnimationFrame(update); };
    const show = () => bar.removeAttribute(attribute);
    addEventListener('scroll', onScroll, { passive: true });
    bar.addEventListener('focusin', show);
    return {
        dispose() {
            removeEventListener('scroll', onScroll);
            bar.removeEventListener('focusin', show);
            if (frame) cancelAnimationFrame(frame);
            show();
        },
    };
}

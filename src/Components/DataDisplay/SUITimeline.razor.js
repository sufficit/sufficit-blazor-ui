// Keeps a live timeline on its newest entry unless the reader scrolled up; then it stays put
// until they scroll back to the end (or ScrollToLatestAsync calls latest).
const slack = 48;
const viewports = new WeakMap();

function state(element) {
    let current = viewports.get(element);
    if (!current) {
        current = { pinned: true };
        element.addEventListener('scroll', () => {
            current.pinned = element.scrollHeight - element.scrollTop - element.clientHeight < slack;
        }, { passive: true });
        viewports.set(element, current);
    }
    return current;
}

export function follow(element) {
    if (element instanceof HTMLElement && state(element).pinned) element.scrollTop = element.scrollHeight;
}

export function latest(element) {
    if (!(element instanceof HTMLElement)) return;
    state(element).pinned = true;
    element.scrollTop = element.scrollHeight;
}

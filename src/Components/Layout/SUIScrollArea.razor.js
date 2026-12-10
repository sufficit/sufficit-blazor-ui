// Follow-to-bottom: stays on the newest content unless the reader scrolled up; then it
// reports "unseen" content until they scroll back to the end (or latest() is called).
const slack = 48;

export function follow(viewport, dotNetReference) {
    if (!(viewport instanceof HTMLElement)) return { update() {}, latest() {}, dispose() {} };
    let pinned = true;
    let unseen = false;
    let height = viewport.scrollHeight;
    const report = value => {
        if (unseen === value) return;
        unseen = value;
        dotNetReference.invokeMethodAsync('SetUnseenAsync', value).catch(() => {});
    };
    const onScroll = () => {
        pinned = viewport.scrollHeight - viewport.scrollTop - viewport.clientHeight < slack;
        if (pinned) report(false);
    };
    viewport.addEventListener('scroll', onScroll, { passive: true });
    viewport.scrollTop = viewport.scrollHeight;
    return {
        update() {
            const grew = viewport.scrollHeight > height;
            height = viewport.scrollHeight;
            if (pinned) viewport.scrollTop = viewport.scrollHeight;
            else if (grew) report(true);
        },
        latest() {
            pinned = true;
            report(false);
            viewport.scrollTop = viewport.scrollHeight;
        },
        dispose() { viewport.removeEventListener('scroll', onScroll); },
    };
}

# December evaluation quality follow-up

1. Completed — Sibling baseline: 2,760 passed, 23 skipped. Selectable adjacent dates use the secondary text token from DESIGN.md. Light and dark contrast assertions passed on Chromium, Firefox and WebKit.
2. Completed — Out-of-range tabs, disabled sliding tabs and one shared radio error are covered by component regressions. The focused suite passed (357 tests).
3. Completed — Requests already shown are dismissed by host disposal. Queued requests now expire after the host grace period and cannot replay to a later host. The focused dialog suite passed (23 tests). Route replacement released the scroll lock and a fresh dialog worked on all three engines.
4. Completed — The opt-in Scoped provider keeps existing global defaults. Sibling and nested providers and their detached tooltips passed on Chromium, Firefox and WebKit.
5. Completed local validation — The SUI suite passed 1,512 tests. The sibling suite passed 2,760 tests with 23 skipped both before and after the changes. A local prerelease package passed consumer restore, build and HTTP checks at root and subpath after a forced uncached restore.

Reference: [December evaluation](../evaluations/EVALUATION-LIBRARY-2026-12-02-GPT-6-CODEX.md).

The same calendar foreground/background pairs resolved across Chromium, Firefox and WebKit:
#475569 on white (7.58:1) and #cbd5e1 on #0f172a (12.02:1). The targeted browser
suite passed six cases on each engine, including keyboard focus, removal of the
selected tab, dialog navigation and detached tooltips.

Five new component regressions were also executed against an isolated export of
the pre-change main (a70b3a8). All five failed there and passed on the corrected
revision. They covered negative and oversized indices, navigation across a
disabled tab, radio error ownership and expiration of a queued confirmation.

The radio assertions inspect the rendered accessibility attributes. Manual
screen-reader announcements and abrupt production circuit loss were outside
this validation. The existing 7.7/10 is the last independent score. The B6
WebKit observation continues under its separate schedule.

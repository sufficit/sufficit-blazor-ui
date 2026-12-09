# Keep hosted toast rows within the stack

The service-driven host already places notices in a fixed flex column. A hosted toast still inherited the standalone toast's leading inset on narrow screens, its content-box width on wide screens and its vertical entrance animation. Those properties moved rows outside the host and could make adjacent rows intersect when themes reduced the gap.

The host now resets both axes, gives each toast the host's border-box width and uses an opacity-only entrance. The host still uses the configured gap and transition tokens. The existing focus regression confirms that an older toast's expiry preserves keyboard focus on the next toast's action.

The geometry regression held the first toast at the start of its entrance with a 4 px themed gap. Before the fix it measured 4 px of overlap at 360 px and 1,024 px. After the fix, Chromium and Firefox measured the configured 4 px gap and rows aligned to both edges at both widths. The Chromium focus test, 1,562 component tests and the generated CSS check passed.

Delivery is through main. Package publication is tracked separately from source changes.

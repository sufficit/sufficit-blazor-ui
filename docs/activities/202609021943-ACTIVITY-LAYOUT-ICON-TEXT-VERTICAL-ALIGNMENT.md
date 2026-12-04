# Vertical alignment between icons and text

Data: 2026-09-02 19:43 -03

## Objective

Fix optical misalignment between SVG icons and text buttons in the SUI, preserving dimensions, spacing, typography and control interaction.

## Initial State

`SUIButton` and `SUILoadingButton` already grouped icon and text with flexbox. The optical compensation of a pixel, however, was applied to `.sui-btn__label`, moving the entire group. Thus, icon and text continued with the same internal relationship and the text left the geometric center of the control.

## Amendments

- The `translateY(1px)` compensation has gone from `.sui-btn__label` to `.sui-btn__icon`.
- The rule also applies to initial and final icons and to the button in loading state, as they all share the same class.
- Icon-free buttons and icon-only buttons have not changed.
- The public bundle `sufficit-ui.css` has been regenerated from the source CSS.
- The documentation recommends `StartIcon`/`EndIcon`, keeping alignment under the responsibility of the shared component.

## Decisions

- The offset of a pixel already established by the icon system has been preserved; changed only the element that receives it.
- No Genius specific selector was entered into the library. Consumer controls with manual SVG need to adopt `SUIButton` to inherit the contract.

## Validation

- The component regression failed before the correction and passed after it.
- `npm run build:css` and `npm run check:css`: synchronized bundle, with 53.625 bytes raw, 9.922 gzip and 8.659 brotli.
- Build Solution Release: 5 projects, zero errors and zero warnings.
- Component tests: 374 approved, no faults.
- Chromium Geometric Regression: 1 Approved on the CSS actually loaded.
- `2.0.0-ci.icon-alignment` package: validated in `net10.0` consumer, both at the root and under the `/app` base path.
- Impeccable layout mechanical detector: no finds.

## Result

The text remains geometrically centered on the button, while the drawing of the icon receives the optical adjustment on its own. The behavior is now verifiable in both CSS source and bundle served to a real browser.

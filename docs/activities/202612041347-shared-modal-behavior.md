# Shared modal behavior for dialogs and drawers

`SUIDialogHost` and compact `SUIDrawer` instances import one
[versioned browser module](../../src/wwwroot/sui-modal.js) on demand. The
module tracks active layers, routes Tab and Escape, restores focus, removes
handlers when a layer disappears, and releases any scroll lock acquired by
that layer.

The dialog host still owns requests, results, stacking markup, and its
scroll-lock policy. The drawer still owns responsive activation, its close
callback, and keyboard precedence for native dialogs and interactive
popovers. The public component API is unchanged.

The package smoke test now requires the module and fetches it from minimal
package consumers at the root and under a path base. The module also counts
toward the component JavaScript budgets. The change added about 375 Brotli
bytes to the measured aggregate. The ceiling follows the existing 3%
headroom and 256-byte rounding rule.

## Verification

- Sufficit.Blazor consumer suite before and after the change. 2,761 passed
  each time.
- SUI component suite in Release. 1,534 passed.
- Ten focused browser tests passed in each of Chromium, Firefox, and WebKit
  against the Interactive Server catalog and locally published WASM showcase.
  They covered the three circuit recovery paths, route cleanup, scroll lock,
  focus restoration, and Escape priority for drawer, dialog, and popover.
  The first local run shared one catalog across three concurrent browser jobs
  and hit timeouts before interactivity. The sequential matrix passed.
- The local prerelease package passed archive inspection and consumer smoke
  checks at both URL layouts.

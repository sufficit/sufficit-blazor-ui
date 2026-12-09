# Stack application-owned toasts in SUI

SUIToastStack shares the viewport slot across toast producers. Each producer controls visibility, rich content, live updates and actions through SUIToast. The stack controls placement, scroll, safe-area clearance and entrance motion. The service-driven SUIToastHost retains its usual behavior.

The visual reference was the validated Genius stack. Public width and safe-area tokens preserve the Genius placement without application-side toast layout CSS. An interactive Genius fixture using the SUI stack matched the reference capture pixel for pixel at 360 px. Chromium and Firefox verified an 8 px gap at 360 px and 1,024 px, separate dismissal, live content updates and a scrolling stack. The new showcase example exposes the application-controlled pattern.

The SUI component suite passed 1,594 tests. The five focused browser checks passed on each engine. Genius passed 30 focused tests in source mode and with the final local NuGet package. The Android head compiled with the local package. The CSS budget tracks the scoped stack stylesheet using the repository headroom rule.

The component is delivered in SUI main. The Genius adoption remains in a prepared checkout until a published package is available to both its source and package build paths.

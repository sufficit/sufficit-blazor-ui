# SIU Evolution from Cloud Mobile

Request: implement window improvements and return useful patterns discovered to the central library in the reformulation of existing consumer Cloud Mobile. Base `34db6f0`.

## Entrega

- Additive API `SUITabs.Vertical`, keyboard oriented and active tab revealed without scrolling document; drawner closed inert, switch focus and dark secondary contrast.
- `SUIColorContrast` utility, four-component playground and 68 preserved executable examples. Full operational composition with states, search, filter, pagination, editing and preferences.
- Theme editor with typography, spaces, rays and semantic colors, comparison by isolated iframes, faithful export and explicit assembly version in the catalog.
- API descriptions extracted from XML comments; local scrolling of the mobile table. Clipboard binding fixes, color validation and pending change status.
- DESIGN.md/sidecar reconciled by independent documenter; use and measurements in `docs/USAGE-SHOWCASE-WORKSPACE.md`.

## Evidence

- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release -warnaserror`: **566 approved**; Public API only adds.
- `python3 scripts/generate-catalog.py --check`: 68 components; `python3 scripts/check-catalog-examples.py`: 68 compiled copied examples.
- `npm run check:css`: global CSS 53.960 B gross, 9.884 B gzip, 8.655 B Brotli. Original JS/CSS budgets maintained; reduced redundant interop comments without altering behavior.
- `dotnet publish samples/Sufficit.Blazor.UI.Showcase -c Release`: success; Artifact prepared and served statically in loopback.
- **17 Tests Showcase Chromium approved**, including real controls, clipboard, states, persistent theme, insulation, mobile access and axe on new surfaces. Captures await interactivity and end of animations.
- **25 approved Server catalog regression tests**: CatalogBrowserTests filter, excluding visual baseline comparison and path base test (they have not been rerun in this local round).
- Local cold measurement: 8.650.741 B decoded, 8.668.141 B transferred, 58 resources, 346 ms up to interactive brand and 467 ms up to verified action. no network limitation; It's not a production benchmark.
- Independent reviewer: `disposition: ship` after judging the four material findings **resolved** (pending bar, validation, previous desktop and mobile API). Approval limited to the reevaluated list.

## Delivery and limits

Commit and push on main authorized conversation; Pages publishes by workflow `Component showcase`. URL: https://sufficit.github.io/sufficit-blazor-ui/. Destination confirmation is made after push and registered in the delivery response, without treating deploy as completed in advance.

No NuGet version was published by this review. Cloud references the source in fixed commit; NuGet consumers should expect a version containing the new APIs. Composing data is fictitious. Opaque contrast check does not replace complete accessibility assessment.

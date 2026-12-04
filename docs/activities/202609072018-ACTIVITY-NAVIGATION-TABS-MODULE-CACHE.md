# Tab module during server update

The deployment of Cloud Mobile revealed `reveal is not a function` on a circuit: customers could save the JavaScript module prior to the new API. Cloud was reversed before correction.

SUITabs import now uses `SUITabs.razor.js?v=2`, separating the current module from the legacy URI in the browser module cache. No public API change, layout or keyboard behavior.

Validation: 566 approved unit tests and `TabsBypassALegacyModuleAlreadyLoadedInTheBrowser` browser test with legacy module loaded on the same page, confirming new function and tab navigation. Publisher WebAssembly Release approved. Correction will be consumed by the recompiled web; rollback and final activation are registered in the Cloud.

The IC also identified an old expectation in the subpath test: the `endsWith(.razor.js)` filter applied to the full URL discarded the versioned module. The filter now scans `URL.pathname`, maintaining the real navigation and `/app/_content/` prefix assertions. The regression was performed in Chromium against the server host configured in `/app/` and passed. No further change in runtime.

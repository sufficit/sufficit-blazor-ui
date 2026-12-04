# Display: composition, theme and loading cost

The display performs real components in WebAssembly, with 68 independent examples. The new **Operating screencompositions** combines summary, search, filter, pagination, validated editing, preferences and carregamento/erro/vazio states. The data are fictitious; the full code can be copied to an application that registers the usual SUI services and hosts.

The parameterized playground covers `SUIButton`, `SUIIconButton`, `SUIChip` and `SUITabs`. The other components continue with interactive examples and complete code; they do not yet have generic parameter editor. The API table extracts XML description when available and informs when there is no description in the source code. On the cell phone it uses local scrolling, preserving the names of the parameters.

The sizes of the buttons follow `ControlHSm`, `ControlHMd` and `ControlHLg` of the theme. In the comfortable display are 28, 40 and 44 px; icon buttons remain square and the glyph grows together. On compact screens or touch pointers, the target of the buttons remains at least 44 px, even in small size. Chips have heights 24, 32 and 40 px for small, medium and large. The library accepts the full classes issued by the enums and preserves the existing `sm`/`md`/`lg` aliases of buttons and icons.

The theme editor allows for palette, appearance, density, font, base size, spacing, sucesso/erro rays and colors. Preferences are limited to valid intervals and persisted by browser. The clara/escura comparison uses two isolated interactive iframes; does not create competing global suppliers in the same tree. The C# export reflects the selected tokens. `SUIColorContrast.TryGetRatio` calculates sRGB contrast for opaque six-digit colors; does not solve CSS variables, transparency or the final contrast of a whole page.

## Version and consumption

The footer uses the informational version of the compiled assembly. A development compilation is identified as such: the presence of an API in the showcase does not mean that it is already in NuGet. When available, the source link points to the build commit. The revision introduces `SUITabs.Vertical`; consumers by source reference can use it immediately, and NuGet consumers should wait for the publication of the version containing it.

`SUITabs` announces the orientation and uses arrows according to it. Home/End are still available. The selection is revealed within the horizontal range without scrolling the document. Closed compact drawers become inert and switches have visible keyboard focus. The dark theme uses a lighter secondary tone for readable text.

## WASM reproducible measurement

Post the display and serve your static output; See the [runbook from the display](RUNBOOK-SHOWCASE-GITHUB-PAGES.md#gerar-e-servir-o-artefato). Run:

```sh
SUI_SHOWCASE_URL=http://127.0.0.1:5287/ dotnet test tests/Sufficit.Blazor.UI.BrowserTests -c Release --filter FullyQualifiedName~ShowcaseBrowserTests
```

`ColdWasmLoad_RecordsPayloadAndTimeToInteraction` opens a new Chromium context, awaits the brand `sui-interactive`, completes the form and confirms its cancellation. Register bytes transferidos/decodificados, frame size, requests and times in the `showcase-wasm-performance.json` artifact next to the output of the tests.

Local reference of this review: approximately 8,65 MB decoded, 58 requests and 0,3–0,5 s until verified interaction, in loopback without network limitation. These numbers do not represent a mobile connection or production time. Regression limits: less than 11 MiB decoded and 5 s up to the interactivity mark. Library budgets remain independent: global CSS 56 KiB bruto/10 KiB gzip/9 KiB Brotli; Aggregated JavaScript 9,5 KiB Brotli; CSS isolated 27 KiB. The 2026-09-11 revision includes independent numerical increments (wheel, keyboard and buttons), maintaining 233 B margin for JS and 276 B for CSS over the measurement of this review.

Browser tests check controls, export sent to the clipboard, persistence, isolation, validation, pending changes, overflow and axe in desktop/celular. Captures only occur after the actual controls and the end of transient animations.

The Server catalogue measures separately the added CSS of the host and library: 95 KiB without transport compression (97.014 B measured in the Chromium of the IC in 2026-09-11). The limits of requests, DOM, total transfer, LCP and CLS remain unchanged.

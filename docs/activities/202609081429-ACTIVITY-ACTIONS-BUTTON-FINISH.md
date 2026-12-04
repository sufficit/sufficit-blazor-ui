# Uniform finishing of the buttons

## Objective and initial status

Apply the approved proposal for SUIButton/SUIIconButton with the skill-sufficit-frontend, impeccable and software-development. Base 49c0448. Pre-existing change in src/Sufficit.Blazor.UI.csproj preserved in main checkout; work done in worktree isolated.

## Entrega

Code: `50fc2b04e3ccc47ac1754133bace75a6fda78c3c`, sent directly to main as per current authorization.

- Shared CSS: all variants use 500 weight and 1,25×base (10px standard), including IconButton without Edge; Edge explicit settings preserved.
- Filled preserves brand laranja/gradiente and short shadow. Outlined has more discrete edge (30% of accent), with hover/pressed states of 8%/14%; Text shares these states.
- Soft moves from 12% to 18% at rest, 22% at hover and 26% at press, with tonal edge of 20% and text derived from theme.
- Playground and IconButton copyable code to create item use Primary explicitly. Neutral API of the preserved component.
- Dimensions, touch areas, alignment, focus, disabled and preference for reduced movement preserved.
- DESIGN.md updated in the affected contracts. No visual dependency added.
- Bundle and regenerated legacy copies: 54.744 B raw / 10.076 B gzip / 8.808 B brotli, 63/26/21 B increment. Build limits increased in 100/50/50 B; package ceiling unchanged.

## Validation

- `npm run build:css` and `npm run check:css`: approved.
- `python3 scripts/generate-catalog.py --check` and `python3 scripts/check-catalog-examples.py`: 68 valid executable examples.
- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release -warnaserror`: 587 aprovados.
- Publish WASM e build dos testes/host Server: aprovados sem warnings.
- Showcase Chromium: 33 approved tests. Família/aparência in Firefox and WebKit: 6 approved in each browser.
- Contrast, preenchida/suave variant sizes and states checked in amber, blue and red presets, claro/escuro. Visual inspection desktop/mobile and measurements: radius10px, weight500, altura40/44px. Local `artifacts/button-finish` evidence in worktree.
- Local Server Catalogue: 25 approved; 1 ignored by subpath host not started in this execution; Local PNG diverged in height. Contraprove: old and new CSS rendered 5294px, versus5276px of the IC image. Baselines not altered. Comparison in the approved canonical environment CI.
- Impeccable Detector: warnings for `calc(... * 1.25)` and `#0001`, both intentional and documented; static parsing does not validate composition Razor. Index design.json was already outdated and was not repaired as a side effect.
- Build CI: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34256473650 — successful attempt2. First attempt had isolated timeout of 5s in the selector scroll test in Chromium; local reproductions desktop/mobile passaram2/2, reexecution only of the failed job passed. No loose test or altered selector.
- CI includes components, package, Chromium/Firefox/WebKit browsers, accessibility, baselines and Lighthouse. CodeQL also approved.
- Pages: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34256473589 — build/deploy approved.
- Public URL: https://sufficit.github.io/sufficit-blazor-ui/?component=SUIButton — desktop/mobile2/2 family tests approved after deploy.

## Limits

The delivery publishes the window and the library code on the main. Do not create NuGet release or automatically update consumer applications. csproj archive of the main checkout preserved (SHA256 0b95a5638afea63c013c304bf8bbb21961275789f6c1b8d63886641c266fcd6c).

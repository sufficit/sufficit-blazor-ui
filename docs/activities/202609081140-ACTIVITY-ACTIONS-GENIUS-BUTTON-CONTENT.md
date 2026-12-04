# Reusable alignment of buttons consumed by Genius

Genius had controls and visual states of his own on the session panels. Migration to SUI encountered a shared problem: the internal SUIButton label did not follow the alignment configured in the Public Style API.

The label now occupies the available width, can shrink and inherit justify-content. Existing global policy remains responsible for breaking words. No need to create a new API: SUICheckbox already associates Id-rich external labels, and native callbacks remain in the consumer. Documentation and copyable examples show initial alignment, lateral indicator and long text.

Delivery incorporates the main fb0b046, preserving Soft and vertical alignment of icons. The bundle adds 60 raw bytes to the current base: 54.620 raw, 10.020 gzip and 8.758 brotli. The raw ceiling was adjusted from 54.600 to 54.700; the other limits remain the same, below the global roof of 56 KiB.

## Validation

- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release`: 581 aprovados.
- `npm run check:css`, catalog regenerado/conferido and 68 compiled examples.
- `dotnet build src/Sufficit.Blazor.UI.csproj -c Release -warnaserror`: no avisos/erros.
- `ShowcaseBrowserTests.ButtonContentHonorsAlignmentAndWrapsLongLabels`: 390/1280 px. Both cases failed with the previous CSS and passed with correction.
- Including `SoftButtonsKeepContrastAlignmentAndKeyboardActions`, four browser cases passed after incorporating the main; theme, size, palette, keyboard and states remain functional.
- Temporary package 2.2.2-preview.sui624r2 inspected by `scripts/validate-package.sh`: net10.0 consumer, executable application at the root and in /app, CSS and JS modules.
- Consumer Genius: 53 tests with NuGet 2.2.1; real test host panels at 320/390/1280, claro/escuro widths, and menu at three widths. The host uses simulated data and does not prove native integration Windows/MAUI.

There was no publication NuGet or alteration of the pre-existing local version in the canonical checkout. References: PR #18 / issue #17 and [suficit-ai-genius#625](https://github.com/sufficit/sufficit-ai-genius/pull/625).

## Scroll check synchronization (issue #19)

Remote IC found an intermittent assertion on SUISelect in Chromium and WebKit. Under controlled delay of 250 ms in revealActiveOption, both cases failed in the geometry line, although scrolling occurred later. The test now awaits up to five seconds for the same strict geometry. Both cases passed with delay and without changing the production code of the selector. The delay was removed after the experiment; ten cases of buttons and interactions have passed.

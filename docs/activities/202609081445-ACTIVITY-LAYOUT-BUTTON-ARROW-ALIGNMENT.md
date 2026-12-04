# Alignment of the Check result indicator

Base 2dbe520. Objective: to correct the visual alignment shown in the user capture, following suffict-frontend and software-development flow.

Cause: The example used the typographical glyph →, whose visual position depends on the source, instead of the library icon. Replaced with SUIIcon arrow-right, SVG18px, preserving text, aria-hidden, space-between distribution and button styles. local change to the demonstration; it was not necessary to compensate positions in the global CSS.

Files: samples/Sufficit.Blazor.UI.Demos/Examples/SUIButtonExample.razor and catalog.json generated, which also updates the copyable documentation code. b391994 and b1d9d84 commits sent to main.

Validation:
- Publisher WASM Release and compilation of 68 examples without warnings/erros.
- generate-catalog.py --check approved after regeneration. The first Pages execution detected the old catalog.json; corrected by generator before the final deploy.
- Teste existente ButtonContentHonorsAlignmentAndWrapsLongLabels:2/2 aprovados.
- Local and public captures and measurements em1280/390px: SVG18×18px, difference between vertical centers0,0078px, distance to the right15px equals padding+edge, without overflow.
- Build34258270677 approved: components, package, CSS, Chromium/Firefox/WebKit, accessibility, baselines and Lighthouse.
- Pages34258270696: build/deploy approved. First public access had timeout; subsequent diagnosis loaded the page without errors and the new public measurement passed in both widths.
- Local evidence in artifacts/arrow-alignment at worktree button-arrow-alignment.

Page: https://sufficit.github.io/sufficit-blazor-ui/?component=SUIButton CI: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34258270677 Deploy: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34258270696

The pre-existing change in src/Sufficit.Blazor.UI.csproj was preserved. There was no update of NuGet or consumer applications; The defect was in the example of the window.

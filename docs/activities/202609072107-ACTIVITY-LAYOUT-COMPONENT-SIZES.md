# SUI size correction

The user showed the SUIIconButton playground and reported that the three options did not change the result. Public reproduction confirmed 40×40px in pequeno/médio/grande, always with 21px glyph.

## Cause and correction

The components generate classes `small`/`medium`/`large`, but the CSS of botões/ícones used only `sm`/`md`/`lg`. In addition, `.sui-btn--icon` reset the height to the medium size. The CSS now accepts both formats and the icon button uses the selected height for width and height, keeping the square format. Shared repair reaches SUIButton, SUIIconButton and SUILoadingButton, without changing API or renaming consumer classes.

SUIChip also starts to implement large, previously offered by the playground without its own rule. Spacing, glyph and removal accompany the size. The internal padding has been consolidated into local property to preserve the CSS size limit.

## Evidence

- Measures in comfortable display theme, desktop: botões28/40/44px; IconButton15/21/32px glyph; chips24/32/40px. On mobile phones the target of the buttons remains at least44px, preserving differences of glifo/tipografia.
- Six new regressions measure bouncing boxes from SUIButton, SUIIconButton and SUIChip a1440/390px, check exported code, disabled without change in size, scalable icon, quadrature and absence of global overflow.
- **567 unit tests and 24 Showcase tests approved**. WebAssembly Release completed; 68 independent examples compiled; catalogue regenerated and verified.
- CSS:53.984B gross,9.916B gzip,8.679B Brotli; budgets maintained, without amplifying limits.
- Captures of desktop and mobile sizes were opened and checked; files and measurements stay in `tests/Sufficit.Blazor.UI.BrowserTests/bin/Release/net10.0/sizes`.

## Entrega

Commit/push on main as per persistent authorization. The display is delivered by workflow Pages; public confirmation occurs after the deploy, before the final answer. Test URL: https://sufficit.github.io/sufficit-blazor-ui/?component=SUIIconButton.

No new NuGet version has been published and Cloud Mobile has not been replanted in this window fix. Consumers receive the repair by updating their SUI dependency and rebuilding the assets.

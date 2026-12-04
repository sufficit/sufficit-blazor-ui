# SUIIcon: Null name during rendering

## Problem and correction
The stack trace received indicated `SUIIcon.get_IsMarkup()`. The getter called `Name.TrimStart()` directly; a consumer can provide null in runtime, even with the parameter declared as non-anulable string.

Detection now reuses `SUIIconMarkup.IsMarkup(Name)`, which already accepts null. The switch maintains the fallback circle for ausentes/desconhecidos names. The public API, icon names and SVG validation remain preserved. CHANGELOG updated and bUnit test covers explicit null, empty and spaces.

## Validation
- Before correction: `MissingName_RendersTheFallbackCircle` test reproduced NullReferenceException in `SUIIcon.razor:156` in null case; the other 2 passed.
- After correction: 87 tests of `IconRenderingTests` and `IconInjectionTests` passed, including regression and rejection of unsafe SVG.
- `dotnet build src/Sufficit.Blazor.UI.csproj -c Release`: approved, zero errors and zero warnings.
- Full bUnit suite: 1163 passed and 3 failed by existing budgets: `SUITooltip.razor.js` has 362 lines (limit 320) and 13337 bytes (limit 12288); total JS Brotli 14582 bytes (limit 14336). The JS and budget tests are identical to the HEAD prior to correction; no changes in those files were included in this delivery.
- Diff revised and `git diff --check` approved.

## Delivery and limits
Commit to main and push to origin as instructed by maintainer. Delivery reference is the commit that adds this record. No post tag, NuGet package or deploy executed; consumers need to receive a version containing this correction to resolve the site failure. temporary plan terminated after implementation and validation; evidence preserved here.

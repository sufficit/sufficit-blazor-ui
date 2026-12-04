# Plan completed — total independence of third parties and testing standards

**Status:**Finished**Created:**2026-08-14**Completed:**2026-08-14**Scope:** stylesheet, comentários/metadados of the package, test suite, sample catalog and CI

## Problem confirmed

The library described itself as autonomous, but still had real and verifiable coupling with the legacy visual library:

- 19 statements CSS read tokens from third parties **antes** from the token itself, in `var(--mud-palette-primary, var(--sui-color-primary))` format. In a consumer who still carried the legacy lib, it was her theme that won — the SUI only appeared when the other theme was absent;
- an `.mud-icon-root` selector would style an element that the SUI never renders;
- 20 comments, `PackageDescription` and `dependabot.yml` cited the name of the old framework as an identity reference ("Replaces X.Color").

None of this was taken by test: the build passed, the components rendered and the regression would only appear as the wrong theme on a consumer's screen.

## Decision implemented

### Independence

- All `var(--mud-*)` removed; the components solve only `--sui-*`;
- `.mud-icon-root` selector removed;
- comments, `csproj` and `dependabot.yml` rewritten without quoting the product of third parties;
- bundle `sufficit-ui.css` regenerado (raw 45.872 → gzip 8.762 → brotli 7.655).

**Conscious side effect:** a consumer who depended on fallback to fear the SUI needs `SUIThemeProvider`/tokens `--sui-*`. Registered in `CHANGELOG.md` and `skills/sui-design/references/REFERENCE-COMPONENTS-COMPOSITION.md`.

The MIT attribution note in `LICENSE` for `SUINavGroup.razor.cs` remains: the file no longer contains third party copyright header, but removing the note is legal decision, not technical, and would require confirming clean rewrite. Item open.

### Tests added

Code contract layer (`tests/Sufficit.Blazor.UI.Tests`):

| File | Garante |
| --- | --- |
| `RepositoryLayout.cs` | locates the disk repository (CallerFilePath + walk-up) for tests to read real source |
| `NoThirdPartyUiFrameworkTests.cs` | no identifier, package, assembly referenced, CSS class or custom property of third parties |
| `NamingConventionTests.cs` | `SUI` prefix, approved namesspaces, PascalCase public parameters, `OnXxx`/`XxxChanged` callbacks, files placed with existing component, JS only as `.razor.js` |
| `FileSizeBudgetTests.cs` | line roof by extension, with frozen flow that shrinks only |
| `StyleContractTests.cs` | classes named, tokens with their own prefix, z-index tokenized, `!important` contained, visible focus, absence of OKLCH, reduced-motion and forced-colors |
| `AssetBudgetTests.cs` | bytes raw/gzip/brotli of bundle, per JS module and CSS isolated |

Browser Layer (`tests/Sufficit.Blazor.UI.BrowserTests`):

- `AccessibilityBrowserTests.cs` — Axe WCAG 2.2 AA in mobile light/dark and dark desktop, under `prefers-reduced-motion` + `prefers-color-scheme: dark`; visible focus on every focusable element; absence of positive `tabindex`; text spacing (SC 1.4.12) without overflow; a single `main`, an `h1`, non-jump heads, `lang` and `title`; live region present; `img`/`svg` labeled or hidden.
- `PerformanceBudgetBrowserTests.cs` — requests, DOM nodes, style sheets, blocking scripts, bytes transferred by type, LCP/CLS/FCP via `PerformanceObserver`, layout stability to abrir/fechar overlay and static asset caching. Chromium exclusive metrics are explicitly ignored in other engines rather than loosened.

Full Page Layer (CI):

- job `lighthouse` on `build.yml`, with `eng/lighthouse-budget.json` and `scripts/check-lighthouse.mjs`. `publish` depends on him.

### Corrections that the tests found

- `SUIPageHeader.razor.css` suppressed the focus ring. Confirmed as intentional (target of programmatic focus with `tabindex="-1"`, outside the tab order); the rule of the test came to accept exactly this case and the comment in the CSS explains why;
- catalog without `meta description` and without favicon (404 on console). Corrected — Lighthouse left `best-practices 0.96 / seo 0.90` for `1.0 / 1.0`.

## Evidence

```
dotnet test tests/Sufficit.Blazor.UI.Tests            → 218 passed, 0 failed
dotnet test tests/Sufficit.Blazor.UI.BrowserTests     →  38 passed, 1 skipped (chromium)
node scripts/check-lighthouse.mjs                     → performance=1 accessibility=1 best-practices=1 seo=1
                                                         FCP 446ms · LCP 446ms · TBT 0 · CLS 0 · SI 446
grep -ri mud src/                                     → 0 ocorrências
```

## Debit recorded

Renames that only fit v2 (documented in `docs/PLAN-SUI-V2.md`): `NavAccordionScope`, `SUIItem.xs/sm/md/lg/xl`, `SUIAlert.CloseIconClicked`.

Files above the roof of lines, frozen in current size: `src/styles/sui-components.css` (1.429), `src/styles/sui-foundations.css` (415) and `tests/.../CatalogBrowserTests.cs` (935).

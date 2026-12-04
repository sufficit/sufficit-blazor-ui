# SUI architecture rollout in consumers

## Replicable reference

The initial rollout used the local package `artifacts/packages/Sufficit.Blazor.UI.1.26.814.1539.nupkg`, SHA-256 `95f1d796e0443857a28e9ed7615f58a9ab757ae86420080b96c20704e2f20834`, and the sister project reference during the integrated validation.

The final release candidate, already with the alias `.theme-dark`, is `artifacts/packages/Sufficit.Blazor.UI.1.26.814.1618.nupkg`, SHA-256 `b5bea65eb1d75ddf3f76b7da10b652f0dbc741ffc242a721e353674765ddbf3a`. The package was installed and compiled, with warns treated as error, in clean minimum RCLs `net9.0` and `net10.0`.

No packages have been published externally. The package and consumers were built from local work copies in 2026-08-14.

In the catalog publication, the 47.030 entrypoint bytes resulted in 8.764 bytes gzip and 7.370 bytes Brotli; Foundations in 12.190/3.166/2.661 bytes and portals in 2.872/982/800 bytes, respectively. The isolated bundle `Sufficit.Blazor.UI.2tmqdx6zu0.bundle.scp.css` was published with fingerprint and responded with CSS and modules in root path and `/app`.

## Host contract

Each application must load:

1. `_content/Sufficit.Blazor.UI/sufficit-ui.css`, stable global entrypoint;
2. `{Host}.styles.css`, host bundle that imports SUI CSS isolation;
3. their own product styles after foundations, when they need to specialize in identity.

`sufficit-ui.js` is not included. Select, NavGroup, Tabs, Dialog and Tooltip import and discard their own ES modules for the Blazor life cycle.

## Validated matrix

| Consumidor | CSS isolation | Identidade/tema | Gate executed |
|---|---|---|---|
| `sufficit-cloud-mobile` (canário) | `Sufficit.Cloud.Mobile.Web.styles.css` importa o bundle SUI | âmbar/laranja `#ee6321`, light | build estrito sem warnings, 100 testes, smoke HTTP e screenshots |
| Identity Management/Vault/Public | `Sufficit.Identity.Server.styles.css` importa o bundle SUI | Management vermelho `#cc0000`; Vault usa fallback âmbar | build estrito sem warnings, 712 testes e contratos de assets |
| `sufficit-blazor` Server/Client | direct references make both host bundles import the SUI bundle | amber `#ee6321`; `.theme-dark` recognised by SUI | build normal, 280 testes e contrato sem script global |
| `sufficit-ai-genius` Desktop/Mobile | both host bundles import the SUI bundle | its own light and dark shell; SUI amber and alias `.theme-dark` controls | strict solution without warnings, normal Android and 383 tests |

In the `sufficit-blazor`, `-warnaserror` remains blocked by pre-rollout debits: net9 constraints from network10 packages, redundant PackageReferences, nulabilidade/analyzers on brother projects and the existing AngleSharp advisory. The normal build has reached zero errors and has not issued CS0618 from SUI. In the Android head of AI Genius, the first strict gate promoted pre-existing warnings of nullibility and availability of Android APIs; the subsequent normal build passed and generated the package with the bundle SUI.

## Canary and scenarios

The `sufficit-cloud-mobile` was chosen as a pure SUI host. Migration removed 88 uses of depreciated bridges and started using `ColorValue`, `VariantValue`, `SizeValue` and `ToneValue`. The real tuxedo in Development validated:

- HTTP 200 for the global CSS, the isolated bundle, the product CSS and the five modules placed;
- theme tokens with `--sui-color-primary: #ee6321`;
- shell, navegação/NavGroup, Select, Dialog, Tabs, tabelas, autocomplete e fields presentes no build integrado;
- layouts desktop 1440×1000 e mobile 390×844 sem perda de estilo.

Visual evidence:

- `artifacts/phase8-consumers/cloud-mobile-desktop.png`;
- `artifacts/phase8-consumers/cloud-mobile-mobile.png`.

Query failures seen in the screenshot are the expected error status because the domain API was not started; They didn't affect the shell carregamento/interação.

## Compatibility dialog

- `sufficit-ui.css` remains a stable entrypoint throughout the v1 series and the first v2. From the next step to rollout, foundations and portals are copyrighted sources embedded in the minified entrypoint, not public URLs for consumers.
- `object`/depreciated textual parameters remain up to `v2.0.0`; Migrated consumers use typed parameters. The `IdentitySuiTone` textual adapter is in the consumer, separated from the base components.
- The historical class `.theme-dark` is accepted as aliases; new hosts must use `SUIThemeProvider`/`data-sui-theme`.

## Rollback

For rollback before commit or publication:

1. restore in the consumer the previous reference or package version and legacy markup;
2. remove the `{Host}.styles.css` link only if the previous version does not have CSS isolation;
3. restore the global script only for previous versions that still require it;
4. Run restore, build, and the asset smoke checks before redeploying.

The rollback was exercised without touching the working copy: an `git archive HEAD` from the canary was extracted in a temporary directory and compiled against `Sufficit.Blazor.UI 1.26.814.1358` from the local source. The build of the two projects ended with zero errors and zero wars. Then the active copy remained in the new reference and returned to all gates.

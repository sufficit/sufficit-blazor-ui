# Build and validation scripts

- **Node.js**
  - `build-css.mjs` bundles and minifies `src/styles/sui-entry.css` into
    `src/wwwroot/sufficit-ui.css` using Lightning CSS. Keep raw, gzip, and
    Brotli budgets aligned with `AssetBudgetTests`.
  - `check-lighthouse.mjs` validates the report from the published catalog.
    Install the locked Lighthouse tool with `npm ci --prefix scripts/lighthouse`.
- **Python 3**
  - `generate-catalog.py` regenerates metadata from the component and demo source.
  - `generate_agent_docs.py` generates `llms.txt`, `llms-full.txt`, and
    `components.json` from the catalog for publication with the showcase.
  - `release_version.py`, `prepare-pages.py`, `check-catalog-examples.py`, and
    `unlist_legacy_packages.py` handle release versions, site preparation,
    example validation, and legacy NuGet packages. Release script tests use
    `test_*.py`.
- **Shell**
  - `validate-package.sh` inspects a built NuGet package and verifies it with
    temporary consumers.
  - `tag-release.sh` tags a release only from a clean, pushed `main` whose push
    Build is green (`--wait` polls while it runs).

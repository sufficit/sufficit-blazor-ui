# Component showcase and GitHub Pages

Published showcase: https://sufficit.github.io/sufficit-blazor-ui/

## Structure

- `src`: NuGet library; does not refer to hosts or demonstrative data.
- `samples/Sufficit.Blazor.UI.Demos`: RCL with executable examples, shared gallery, metadata and copyable sources.
- `samples/Sufficit.Blazor.UI.Showcase`: independent WebAssembly host, no backend or credentials, with document navigation and theme editor.
- `samples/Sufficit.Blazor.UI.Catalog`: host Server for the regression gallery.

The pages use `?component=SUIButton` or `?view=themes` at the root of the host. This preserves links and direct reloading in static hosting without rewrite rules. The files served are the WASM application, CSS, JavaScript modules and static features; the components run in the browser after loading.

## Run Locally

Require SDK .NET 10; ASP.NET Core packages are fixed to 10.0.11. CSS build requires Node/npm, and generators use Python 3 without external dependencies.

```bash
npm ci
npm run check:css
python3 scripts/generate-catalog.py --check
dotnet run --project samples/Sufficit.Blazor.UI.Showcase
```

<a id="gerar-e-servir-o-artefato"></a>

## Generate and serve the artifact

```bash
dotnet publish samples/Sufficit.Blazor.UI.Showcase -c Release -o artifacts/showcase -warnaserror
python3 scripts/prepare-pages.py artifacts/showcase/wwwroot --base-path /sufficit-blazor-ui/
mkdir -p artifacts/pages-test
ln -s "$(realpath artifacts/showcase/wwwroot)" artifacts/pages-test/sufficit-blazor-ui
python3 -m http.server 5286 --bind 127.0.0.1 --directory artifacts/pages-test
```

Open `http://127.0.0.1:5286/sufficit-blazor-ui/`. The symbolic link is required only to reproduce the subpath locally; reuse the link if it already exists. For own domain or root site, prepare with `--base-path /` and serve `artifacts/showcase/wwwroot` directly. Generate again before switching validation scenarios; the script modifies the `base` of the published file.

The preparer validates the necessary assets, creates `.nojekyll` and `404.html` and removes old compressed copies of `index.html`. The rest of the assets published by SDK remain intact.

## Post by GitHub Actions

1. No repositório, configure **Settings → Pages → Build and deployment → Source: GitHub Actions**.
2. Send the changes to `main`. The `Component showcase` workflow also accepts manual execution. Pull requests run the gates and generate the artifact without performing the job deploy.
3. Follow build and deploy; the final URL appears in the `github-pages` environment.
4. Confirm direct access to `?component=SUISelect`, reload, themes and examples.

Workflow uses `/sufficit-blazor-ui/` as a base. If the repository name or hosting mode changes, adjust the preparer, the test URL, and the directory served in the workflow together. A proper domain requires `/` base and corresponding DNS/Pages configuration; no domain is provided by this repository.

Local implementation does not automatically publish files or change Pages remote settings. There are no secrets on the site and no production API is called by the examples.

## Maintain executable documentation

Rule for every new component: **ele needs to be in the published window.** The page is generated from `catalog.json` (`DemoCatalog.Entries`) — navigation item, executable page and documented parameters come from the regenerated catalog. The `ShowcaseBrowserTests` suite derives the expected `catalog.json` count copied next to the suite and visits each page, so there is no fixed number to edit: forget the executable example or catalog regeneration fails at `generate-catalog.py --check` in the IC before any publication, never in production.

To add a component, create `Examples/<Nome>Example.razor` in the Demo RCL and run:

```bash
python3 scripts/generate-catalog.py
python3 scripts/generate-catalog.py --check
python3 scripts/check-catalog-examples.py
```

The generator covers all the `src` Razor components, extracts public parameters and requires an example per component. Register `catalog.json` and the typemap used by `DynamicComponent`, compatible with publication trimming. Copiable examples include only the `DemoBase` members used by markup and its dependencies. The verifier compiles these texts in a temporary RCL, outside the demo host. There is also a comparison test of the documented parameters with the actual API by reflecton.

Examples of child elements can compose the necessary parent. Examples of diálogo/snackbar hosts and the theme exercise the overall instance of the application; Do not install competing suppliers just to demonstrate them.

## Validation

```bash
npm run check:css
python3 scripts/generate-catalog.py --check
python3 scripts/check-catalog-examples.py
dotnet build Sufficit.Blazor.UI.slnx -c Release -warnaserror
dotnet test tests/Sufficit.Blazor.UI.Tests -c Release --no-build
dotnet build tests/Sufficit.Blazor.UI.BrowserTests -c Release
```

On Linux, use the generated Playwright CLI to install Chromium.

```bash
tests/Sufficit.Blazor.UI.BrowserTests/bin/Release/net10.0/.playwright/node/linux-x64/node tests/Sufficit.Blazor.UI.BrowserTests/bin/Release/net10.0/.playwright/package/cli.js install --with-deps chromium
```

With the artifact served on subpath:

```bash
SUI_SHOWCASE_URL=http://127.0.0.1:5286/sufficit-blazor-ui/ dotnet test tests/Sufficit.Blazor.UI.BrowserTests -c Release --no-build --filter FullyQualifiedName~ShowcaseBrowserTests -- Playwright.BrowserName=chromium
```

This suite opens all the components, verifies recharge, search, interaction, form restoration, validation, pagination, persistent theme and system preference changes. Axe scans the theme page with visible snackbar on light desktop and dark mobile. Also run `/` based when changing URLs. The existing Server suite remains required for component regression.

## Recovery

To reverse the site, revert the problematic commit to `main` and leave the same workflow validar/publicar the previous code. Do not reuse an artifact without knowing which `base` it has been prepared with. The publication of the display and the NuGet release are independent flows.

## Visual references of the Server catalog

Capture the definitive baselines in the GitHub runner, using the `update-baselines=true` entry of the workflow Build. System fonts can change line breaks and local capture height. After recapture, run a normal build to compare the images; do not increase tolerance to accommodate environmental differences. This flow only updates the four reference images and requires visual inspection of the changes.

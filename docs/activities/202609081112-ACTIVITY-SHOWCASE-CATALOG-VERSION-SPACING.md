# Version warning spacing in the display

At the `bbf5c0b` base, the “Development Documentation” block had no style of its own and was the **0px** of the “Try SUIButton” button on the Installation page. The capture sent was confirmed on the public website.

The correction adds `margin-block-start: var(--sui-space-6)` to `.catalog-version` in `samples/Sufficit.Blazor.UI.Showcase/wwwroot/showcase.css`. The token defines 32px and meets the shared block of the pages, preserving content, browsing and other styles. Work oriented by sufficit-frontend, in isolated worktree; the pre-existing change of versioning in the main csproj was preserved.

## Verification

Playwright checked five routes (Installation, SUIButton, Themes, Compositions and Overview), 1440/390px and claro/escuro themes: 20 combinations. Initial measurement with local CSS intercepted over the public app, followed by the same matrix without interception after deploy. Result: 32px separation, except compositions that maintain the pre-existing 48px of the previous example; no overflow of the page. The Experiment button continues browsing for SUIButton. Visually revised desktop capture; Public CSS compared byte to byte with source. Temporary data: `/tmp/catalog-version-published.json` and `/tmp/catalog-version-published-*.png`.

No permanent tests were added for this small CSS rule. The existing build and publication gates have passed.

- [Code 2cab36f](https://github.com/sufficit/sufficit-blazor-ui/commit/2cab36fad135c9a37fc298d55e4cfd83e514a56e).
- [Build aprovado](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34236193986).
- [Static Testing and Approved Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34236193923).
- [PPublic page checked](https://sufficit.github.io/sufficit-blazor-ui/?view=setup).

Correction restricted to the window; no cloud deploy or NuGet publication.

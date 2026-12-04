# Vertical centralization of side menu links

## Request and cause

The user's capture showed the text of “Themes and density” above the center of the background. The 418c305 base used `display:block` with minimum height of 36px; the flex centralization existed only in the mobile query media. On the posted page, the text box of the active item was 2,109px above the center (8,391px above the upper space and 12,609px below).

## Amendment

In `samples/Sufficit.Blazor.UI.Showcase/wwwroot/showcase.css`, the general rule of the links received `display:flex; align-items:center`. Duplicating the Query media has been removed; the minimum heights of 36px/44px, colors, content and URLs were maintained. Local window fix, no library API change. Skill used: Sufficient-frontend 1.0.1. Insulated worktree; pre-existing change in preserved main csproj.

## Validation and delivery

Existing Playwright used to measure the 72 links in 1440px, 800px and 390px, in light and dark themes. Checked ativo/inativo/hover status, minimum height, no page overflow and keyboard navigation. Maximum glyph box deviation after centralization: 0,734px, compatible with source metrics. Light desktop captures and dark mobile inspected. No permanent tests were added for small CSS correction.

The first check used local CSS intercepted on the published app. After deploy, the same matrix was repeated without interceptation, successfully; Public CSS compared byte to byte with source. Temporary measures and catches in `/tmp/sidebar-alignment-published.json` and `/tmp/sidebar-alignment-published-*.png`.

- Code: [c9aa8fb](https://github.com/sufficit/sufficit-blazor-ui/commit/c9aa8fb122b4918fd9ab07b249182598c356662b).
- [Build aprovado](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34234788260).
- [Tests of static website and approved Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34234788424).
- [PPublic page checked](https://sufficit.github.io/sufficit-blazor-ui/?view=themes).

No Cloud deploy or NuGet publication: the defect was on the window menu.

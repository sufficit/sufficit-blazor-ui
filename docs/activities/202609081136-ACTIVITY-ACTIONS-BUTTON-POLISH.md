# Buttons: smooth alignment and filling

## Request and diagnosis

The user noticed text above the icons and asked for a less heavy treatment for filled buttons. The capture corresponds to the SUILoadingButton of “Save preferences” in Compositions. At the `708a8f2` base, `.sui-btn__icon` received `translateY(1px)`, an old compensation that the test literally required. The actual measurement found the 1,438px icons below the text box, although the group was centralized.

## Implementation

- Removed translation of icons. iniciais/finais icons and text share the group center; the public button check found difference of 0,008px between the center of icons and the group.
- Added `SUIVariant.Soft` for SUIButton, SUILoadingButton and SUIIconButton. Opaque tonal surface, contrast text derived from cor/tema, weight 500 and greater radius on buttons with text. IconButton preserves its shape modifiers. Hover and pressed reinforce the tone; focus, disabled state and reduced movement use existing contracts.
- Filled/Outlined/Text retain numerical patterns and values. Soft is opt-in and is not announced as a variant of chips or other controls.
- The capture button uses Soft. Examples executáveis/copiáveis of the three buttons and the display selector have been updated. The SUIButton example allows you to compare Smooth, Filled and Edge.
- The old test that required 1px was replaced by geometry; new tests exercise contrast, states, keyboard and export configuration.

I work with suffict-frontend in isolated worktree, preserving the main csproj modified by another session. No new dependencies, NuGet tag, or Cloud deploy.

## Validation

- Build Release of the solution without notice; **580 approved units**.
- Catalogue consistent with 68 components; **68 compiled copied examples**.
- **27 Showcase** cases approved: existing 25 and two new (dektop dark claro/celular), covering three palettes and three sizes. Contrast >=4,5 in normal/hover/pressionado states, keyboard focus, click, disabled and Soft code exported. Initial new test selector fixed for the actual checkbox; the two cases were repeated and passed.
- **7 local Server cases**(alinhamento/interações) approved. Full CI:**51 Chromium**, **46 Firefox**, **46 WebKit**; the exclusive cases of Chromium vitrine/métricas are ignored where they do not apply.
- Reference Cloud `2f36ad5`, with ProjectReference of this worktree: **12 approved scenarios**, without publication in production.
- Pacote/consumidores minimum and Lighthouse approved in CI. Captures recaptured by IC and later normal comparison approved.
- Public conference: the two new contraste/estado tests passed without intercepting assets. the 390px button measures 201,625px width before and during loading, with 44px target; no JavaScript error and public CSS identical to source. Temporary evidence: `/tmp/button-polish-public.png`, `/tmp/button-polish-public.json`, `/tmp/button-polish-public-tests.log`; antes/depois capture reviewed.

## Custo e limites

After deduplicate rules, global CSS: 54.574 B gross, 10.010 gzip and 8.744 Brotli (+235/+41/+14). bruto/gzip limits adjusted from 54.500/10.000 to 54.600/10.050; Brotli remains 8.800. No JS budget has been increased. Contrast was verified in the three window palettes; arbitrary themes continue to require consumer evaluation.

## Entrega

- [Implementation 443eb27](https://github.com/sufficit/sufficit-blazor-ui/commit/443eb275471721672dbc93d809965b325eb919aa).
- [Visual References fb0b046](https://github.com/sufficit/sufficit-blazor-ui/commit/fb0b046faadb6cb22205c23c7272bac466e6c69f).
- [CI approved recapture](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34238237641).
- [CI approved normal comparison](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34238796629).
- [Static Testing and Approved Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34238222157).
- [Capture Button](https://sufficit.github.io/sufficit-blazor-ui/?view=patterns#interaction-patterns).
- [Comparation of](https://sufficit.github.io/sufficit-blazor-ui/?component=SUIButton) variants.

# Identity and organisation of actions

The user rejected the brownish tone of the previous delivery and pointed out groups of buttons leaning against the demonstration. Objective: to recover the orange, refine the filled with discrete gradient and organize the groups automatically, preserving the proportions and alignment contracts already corrected.

## Diagnosis and implementation

`d71900b` base. The image showed three independent roots in the SUIButton example: line of variants, alignment stack and long content button. There was gap inside the batteries, but no container spaced the roots.

- An external `SUIStack Spacing="4"` stack organizes the groups. The existing `SUIStack Row Wrap` line continues to distribute actions and automatically break lines. No individual margins or global rules were introduced that would intentionally change contiguous groups.
- The action of the Sufficit palette in the showcase returned to `#c2410c`, replacing `#a34f2b`. Consumer themes and other palettes retain their colours.
- Filled has vertical gradient of the action color up to a black overlap of 6,67%. Hover and activate alter the bottom while maintaining the gradient. texto/ícone ratios, alignment, focus and APIs remain.
- Appearance tests verify the composite contrast at the two extremes of the gradient, in the three palettes and normal/hover/active states. The content test measures real distance between all consecutive actions, including line breaking and group separation.
- Copyable example, updated catalog and documentation. The alignment documentation was corrected to describe the common center without artificial compensation.
- Deduplication of selectors and removal of redundant `height:auto` kept the CSS within existing limits: 54.675 bytes gross, 10.049 gzip, 8.793 Brotli. Variation +5/+5/+19 bytes on the basis; No extended budget.

## Verification

- `dotnet build Sufficit.Blazor.UI.slnx -c Release -warnaserror`: no avisos/erros.
- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release --no-build`: 582 aprovados.
- `python3 scripts/generate-catalog.py --check` and `python3 scripts/check-catalog-examples.py`: consistent catalog, 68 copied examples compiled.
- `npm run check:css`: generated artifacts and approved limits.
- Local showcase: 31 approved cases. Catalogue Server: eight cases of alignment, states and contrast of approved actions.
- Captures in 1280 and 390 px, themes claro/escuro: 12 px between actions and 16 px between groups, without overflow. Gradient and visual result inspected.
- Full IC: 582 component tests; Chromium 51, Firefox 46 and WebKit 46 approved. The other cases depend on the specific host/engine. Package and Lighthouse approved; first round with 1,0 score in the four categories.
- Visual references recaptured in the runner and compared again in normal execution, without update: all approved jobs.
- Public pages: CSS identical byte to byte to local artifact; measures, colors and identical gradients in the four scenarios. Six public cases of conteúdo/espaçamento and aparência/contraste/teclado approved with `SUI_SHOWCASE_URL=https://sufficit.github.io/sufficit-blazor-ui/ dotnet test tests/Sufficit.Blazor.UI.BrowserTests -c Release --no-build --filter 'FullyQualifiedName~ButtonVariantsKeepContrast|FullyQualifiedName~ButtonContentHonorsAlignment'`.

## Entrega

- [Code 2cf041a](https://github.com/sufficit/sufficit-blazor-ui/commit/2cf041a).
- [Baselines c155a88](https://github.com/sufficit/sufficit-blazor-ui/commit/c155a88).
- [CI e recaptura](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34244965304).
- [CI with normal comparison](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34245422285).
- [Deploy Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34244966042).
- [Published demonstration](https://sufficit.github.io/sufficit-blazor-ui/?component=SUIButton).

Work done with 1.0.1 and `.worktrees/button-identity-flow` skills-development software. The pre-existing change in the csproj of the main checkout was preserved. Commit/push main and Pages follow the current authorization. Initial automatic execution was replaced by recapture according to the workflow competition, without manual cancellation of the user. No new version NuGet or Depray Cloud Mobile on this delivery.

### Local state on closure

The attempt to fast-forward the main checkout was aborted by Git because parallel editions appeared in `src/styles/sui-shared-switch.css`, its public copy and `src/wwwroot/sufficit-ui.css`. None of these files have been reversed, overwritten or included in this delivery. The csproj kept the initial hash. The main checkout remains in `d71900b` with these local editions; worktree `button-identity-flow` contains the delivery and accompanies `origin/main`. The synchronization of the main checkout should occur when the parallel edition of the switch is integrated. This does not block the validated publication of buttons.

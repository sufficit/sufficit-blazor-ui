# Proportion of buttons and refinement of the filled

The user asked Large to increase the button area without producing exaggerated icon and text. He also clarified that he wanted to improve the existing Filled, keeping Soft as an alternative. Implemented with 1.0.1 sufficit-frontend and software-development.

## Initial status and scope

`92350bc` base, including the integration of PR #18: configurable alignment, long labels and stability of the preserved select test. Isolated work on `.worktrees/button-balance`. The pre-existing change of `src/Sufficit.Blazor.UI.csproj` in the main checkout does not integrate this delivery.

## Amendments

- SUIButton uses Small as the default icon size regardless of the button area. `IconSizeValue` and legacy override continue to work.
- Large keeps the button font token; height and padding are still bigger. SUIIconButton limits the icon to 1,5em without changing the scale of the independent SUIIcon.
- Filled: 500 weight, 1,25 radius times token, short shadow, edge derived from action color and less dark hover/pressionado states. Soft remains available.
- The amber of the action in the showcase has gone from `#b7440e` to `#a34f2b`. The change of palette is specific to the display; colors of consumer brands have not been replaced.
- Examples again demonstrated Filled in the main action, keeping Soft example. Playground explains the ratio of Large size; catalog generated and updated documentation.

The initial attempt to match the edge to the bottom resulted in 2,689:1 on a dark surface. The test was maintained with 3:1 requirement and the corrected edge for 90% mixture of the action with 10% of its contrast color.

## Public measurements

Default display values, desktop and mobile conferencing, claro/escuro themes and Filled/Soft variants:

| Propriedade | Before, Large | Later, Large |
| --- | --- | --- |
| Altura | 44 px | 44 px |
| Fonte | 16 px | 14 px |
| Icon | 32 px | 17,5 px |

On Filled Desktop, Medium measures 116,17 × 40 px and Large 124,17 × 44 px. On mobile, both respect the minimum interaction height of 44 px. The content remains proportional, while padding differentiates sizes.

Final CSS: 54.670 bytes gross, 10.044 gzip, 8.774 Brotli. Variation on base: +50/+24/+16 bytes. redundant rules removed; No increased budget limit.

## Validation

- `dotnet build Sufficit.Blazor.UI.slnx -c Release`: no avisos/erros.
- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release`: 582 approved tests including explicit icon override.
- Check the generated catalog and build 68 approved copied examples.
- `npm run check:css`: generation and budget approved.
- Local showcase: 31 approved cases. After final border adjustment, the four cases of aparência/contraste and the eight relevant Server cases, all approved, were repeated.
- Consumer Local Cloud Mobile with reference to the modified project: 12 approved scenarios.
- Full IC: 582 component tests; Chromium 51, Firefox 46 and WebKit 46 approved. The remaining cases depend on the display URL or specific mechanism. Package and Lighthouse approved; first round Lighthouse with performance, accessibility, good practices and SEO in 1,0.
- Baselines recaptured in the IC environment and compared again in normal execution, without automatic update: all approved jobs.
- Production Pages: 16 confirmed tamanho/tema/variante measurements; four contrast cases, focus, keyboard, disabled and states approved with `SUI_SHOWCASE_URL=https://sufficit.github.io/sufficit-blazor-ui/ dotnet test tests/Sufficit.Blazor.UI.BrowserTests -c Release --no-build --filter FullyQualifiedName~ButtonVariantsKeepContrast`. Public CSS compared byte to byte with the generated; catches inspected.

## Delivery and limits

- Code: [4937710](https://github.com/sufficit/sufficit-blazor-ui/commit/4937710).
- Visual references: [2015913](https://github.com/sufficit/sufficit-blazor-ui/commit/2015913).
- [CI e recaptura](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34242302017).
- [CI with normal comparison](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34242802776).
- [Pages completed](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34242041430).
- [Published buttons](https://sufficit.github.io/sufficit-blazor-ui/?component=SUIButton).

The initial automatic IC was replaced by the recapture execution requested by this task, according to the configured competition; no user manual cancellation was made. There was no new NuGet package publication or Cloud Mobile deploy on this delivery. Commit/push from the library and Pages performed as already existing authorization.

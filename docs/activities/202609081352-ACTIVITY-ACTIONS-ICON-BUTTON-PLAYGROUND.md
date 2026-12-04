# Consistent IconButton playground controls

The user pointed out “`Mostrar ícone` (Show icon)” in the example of an icon button. The option did not hide anything: it alternated between Add and Edit while the accessible title continued “Create item”.

## Correction

In the playground, “`Mostrar ícone` (Show icon)” appears only for SUIButton, where it controls the optional icon next to the text. SUIIconButton keeps Add and the title “Create item”, both in the previous and in the copyable code. The size explanation now speaks in proportional content and serves both components. No library API or CSS has been changed.

`9850473` base, which already includes the switch integration. I work at `.worktrees/icon-button-playground`, preserving the modified csproj at the main checkout. Skills sufficit-frontend and software-development.

## Verification

- `dotnet build Sufficit.Blazor.UI.slnx -c Release -warnaserror`: no avisos/erros.
- Locally published static artifact; visual inspection on 1280 and 390 px.
- Local and public functional verification: absence of option in IconButton; Add icon and title in code; disabled, keyboard activation and counter; Common button toggle oculta/mostra icon and update code; navigation between examples by search; no overflow of the page.
- The initial script tried to use the hidden navigation family on mobile. After the timeout, it was set to use the existing search; no further product change was necessary.
- Full approved CI: compilation, CSS, package, components, Chromium, Firefox, WebKit and Lighthouse.
- Pages completed and behavior confirmed in public address.
- No baselines recapture: the change is exclusive to WASM playground; the Server catalog remains the same and its comparisons have passed.

## Entrega

- [Code 6c436f8](https://github.com/sufficit/sufficit-blazor-ui/commit/6c436f8).
- [CI](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34253110330).
- [Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34253110430).
- [IconButton publicado](https://sufficit.github.io/sufficit-blazor-ui/?component=SUIIconButton).

Commit/push main and Pages as per current authorization. No release NuGet or deploy Cloud Mobile in this task.

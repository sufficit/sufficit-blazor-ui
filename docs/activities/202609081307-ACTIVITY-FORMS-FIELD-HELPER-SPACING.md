# Help of SUITextField smaller and closer

The user asked for a discreet reduction in “Name displayed to users” and closer to the textbox. The helper had source of 12 px and distance from 12 px: 4 px of the field gap added to 8 px margin.

## Amendment and decision

`143da31` base, isolated work on `.worktrees/field-helper-spacing`, with 1.0.1 sufficit-frontend and software-development. The correction belongs to `SUITextField.razor.css`: `margin-top:0` and source of 92% of the token capture. In the default theme, it results in 11,04 px and distance from 4 px. Label continues with 12 px; color, italics, content, error messages and accessible association remain.

CSS isolation, already part of the library architecture, was used to maintain the adjustment in the requested component. Attempts to change the shared helper exceeded the compressed limits and were completely discarded. No budget has been extended and no other rule has been removed to accommodate the change. The global CSS remains identical: 54.675 bytes gross, 10.049 gzip and 8.793 Brotli. The source isolated file has 172 bytes and integrates the existing isolation bundle without new individual loading.

## Validation

- `npm run check:css`: global artifact and approved limits.
- `dotnet build Sufficit.Blazor.UI.slnx -c Release -warnaserror`: no avisos/erros.
- `dotnet test tests/Sufficit.Blazor.UI.Tests -c Release --no-build`: 587 aprovados.
- Local publication of the display with `dotnet publish` and Pages preparer.
- Browser in 1280 e 390 px, themes claro/escuro: fonte 12→11,04 px and distance 12→4 px. Label and colors kept, without overflow. Association `aria-describedby`, editing and cleaning of the field verified.
- local and public captures inspected; public measures identical to local ones. CSS isolation published compared byte to byte with the local artifact.
- Full IC: components, package, three browsers and Lighthouse approved. First round: 587 components, Chromium 51, Firefox 46 and WebKit 46; the other cases are specific to host/engine. Lighthouse 1,0 in all four categories.
- Visual references recaptured in the runner and compared in new normal execution, without update: all approved jobs.
- Pages completed, including the display tests.

## Delivery and local status

- [Code 1551ea9](https://github.com/sufficit/sufficit-blazor-ui/commit/1551ea9).
- [Visual References 11c6ff0](https://github.com/sufficit/sufficit-blazor-ui/commit/11c6ff0).
- [CI/recaptura](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34248008254).
- [CI with normal comparison](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34248654205).
- [Deploy Pages](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34248008554).
- [SUITextField publicado](https://sufficit.github.io/sufficit-blazor-ui/?component=SUITextField).

Commit/push main and Pages follow current authorization. Initial automatic execution was replaced by recapture, as configured competition, without manual cancellation of the user. There was no release NuGet or deploy Cloud Mobile.

The main checkout contains the `7df3929` parallel local commit of the switch, still missing from origin/main, and pre-existing csproj modification. Both were preserved, without rebase/merge of this tree or publication of other people's work. The csproj keeps the initial hash. The worktree of this task contains the delivery and accompanies origin/main.

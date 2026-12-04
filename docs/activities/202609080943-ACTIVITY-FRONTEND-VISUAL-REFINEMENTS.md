# Frontend refinements — SUI library

Application of the `sufficit-frontend` 1.0.1 skill to existing consumers, starting with fa8a63b. Local change in src/Sufficit.Blazor.UI.csproj preserved using .worktrees/frontend-refinements.

## Entrega

Functional commit `ea2d9b5855462139b7fdce4ebb055399241bb17f`, published in main.

SUISwitch won HelperText, Id, ErrorText and Invalid. Help and errors describe checkbox; the label keeps the name accessible. IDs remain stable during surrenders and do not collide between instances. Disabled prevents emissions of change. Binding and integration with EditContext remain. Without help, the previous visual structure is preserved; with help, the description is aligned to the label and separated by 4px token. Additional attributes remain at the legada root.

Catalogue and example executable updated with API. Two bUnit tests and one browser case check accessibility relations, states and keyboard. No new visual dependency and no NuGet release. Cloud consumes the revision by ProjectReference and explicit pin.

- [CI complete](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34227221142): success.
- [Vitrine published](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34227221201): success.
- [Testar SUISwitch](https://sufficit.github.io/sufficit-blazor-ui/?component=SUISwitch): help and Space checked on the public website.

## Validation and limits

- SUI: 570 unit tests; 68 compiled copyable examples; 25 display browser tests; build with warnings as mistakes. global CSS 53.984 bytes, gzip 9.916, Brotli 8.679; CSS isolated 25.599/25.600 bytes. No limit extended.
- Catalog Server: 44 functional cases passed locally. The versioned baseline showed extra 18px height also at fa8a63b base; the comparison antes/depois with four base catches in the same environment passed. Versioned baselines preserved. Complete remote CI passed, including baselines, Chromium, Firefox, WebKit and Lighthouse.
- Cloud: 416 tests .NET, 127 Node and 12 browser cases. The last execution includes bdd679f, navigation correction published by another session during the work. IC mandatory site in pre-push passed.
- Measured the intervals of the expanded controls and the help of the switches; tested dropdown by keyboard, abstract saved during editing, automatic resolution, vazia/limpeza search, themes, mobile/desktop, overflow and axe. `artifacts/frontend-check/screenshots` captures from validation checkout.
- A new test had invalidated dynamic selector when opening accordions; corrected to go through stable groups. A catalog host with old manifests was recompiled after CSS changes. An attempt to start fixture found TIME_WAIT, without active listeners; awaited before further execution.
- Synthetic fixture with no mutation forwarding. There was no real Android operation, application installation, payment or authentication change. Production verified by service, HTTP and asset integrity; does not equate the authenticated client session.

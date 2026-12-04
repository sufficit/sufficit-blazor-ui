# Numeric field: immediate update and optional wheel

## Objective and basis

Meet the requested behavior in the control Theme editor spacing unit. Base866d8b8; pre-existing change in src/Sufficit.Blazor.UI.csproj preserved by worktree alone. Applied the skill-frontend contracts and software-development flow.

## Implementation

Commit `ebba2d7d84bac77c9b7a04c5bf7bc56e25ce666f` sent to main.

- SUINumericField<T>: new Immediate publishes input convertible values such as SUITextField. False pattern keeps change. the change does not duplicate the publication in immediate mode; Disabled and discard block events. Parsing invariant and integration with preserved EditContext.
- ChangeOnWheel opt-in: Imported placed module only when needed; native stepUp/stepDown increment to preserve Min/Max/Step and decimal accuracy. focado/habilitado/editável field only; Ctrl/Meta and Step=any are not captured. Input/change follow the component contract. AbortController removes listener to desativar/descartar, WeakMap prevents duplication.
- Theme editor: activates both options for size, spacing and radius. It only publishes configured track values to allow you to enter two-digit numbers without replacing the first digit.
- Example of the catalog: enabled options and current visible value. Regenerated catalog.json, including public parameters and copyable code. Form documentation explains ValueChanged defaults and responsibilities.
- The module raised the Brotli aggregate from JS to 8896B; documented ceiling adjusted from 8704B to 9216B. CSS and CSS limits were not altered. No new external dependence.

## Validation

- 595 tests of approved components including padrão/imediato mode, no duplicate publication, invalid, disabled, annulable decimal and cleaning.
- Publish WASM Release e68 exemplos copiados compilados sem warnings/erros. generate-catalog.py --check aprovado.
- 3 new browser tests by Chromium/Firefox/WebKit: typing, ArrowUp, real wheel, limits, edition of18, application of tokens before blur and persistence after reload. Module test covers focus, decimal step, máximo/mínimo, readonly, disabled, modifiers, any, repeated configuration and disconnection.
- Built CI34259581058 approved: components, package, CSS, browsers, accessibility, visual comparison and Lighthouse.
- Pages34259581061: build e deploy aprovados.
- Public URL: same3 Chromium tests approved after deploy.

CI: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34259581058 Deploy: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34259581061 Teste: https://sufficit.github.io/sufficit-blazor-ui/?view=themes

## Limits and compatibility

Immediate does not add debounce or remote rescue: the consumer controls ValueChanged. ChangeOnWheel=false preserves the native behavior of the browser without installing own listener. Non-numerical input retains the last value and participates in validation; Annihilable guys accept emptiness. NuGet package and consumer applications have not been updated in this delivery; code and display are published.

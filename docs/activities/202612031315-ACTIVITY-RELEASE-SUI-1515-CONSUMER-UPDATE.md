# Roll out Sufficit.Blazor.UI 2.26.1203.1515

1. **Done** — Inventory direct NuGet, floating and sibling references and check consumer repository state.
2. **Done** — Update and validate exact NuGet references and committed package locks. Commit and push validated consumer changes.
3. **Done** — Verify consumers using floating versions or sibling references and record the results.

## Validated consumer commits

| Consumer | Commit | Local validation |
| --- | --- | --- |
| Sufficit.Blazor | [3018374a](https://github.com/sufficit/sufficit-blazor/commit/3018374a) | Server published in Packing. The local publish output's dependency manifest and stylesheet confirm the SUI NuGet package at the target version. Shared suite passed 2,760 with 23 skipped. |
| AI Genius | [dbca9d7df](https://github.com/sufficit/sufficit-ai-genius/commit/dbca9d7df) | UI, Desktop and Android restored the target package. Release solution build passed, main suite passed 6,708 with five skipped, and the Android Debug build passed with assemblies embedded in the APK to avoid device discovery. |
| Chrome Extension Phone | [bcee893](https://github.com/sufficit/sufficit-chrome-extension-phone/commit/bcee893) | Release build, npm checks, 240 .NET tests and browser tests passed. |
| Game Office | [8c47456](https://github.com/sufficit/sufficit-game-office/commit/8c47456) | Release build, OfficeTests and nine JavaScript tests passed. |
| Vestigium | [0571791](https://github.com/sufficit/sufficit-vestigium/commit/0571791) | Release publish, 120 .NET tests and three deploy-script tests passed. |
| Run Console | [6ed9bba](https://github.com/sufficit/sufficit-services-run/commit/6ed9bba) | Updated Razor type arguments to `TValue` and `TItem` for the current SUI API. Release build and 66 tests passed. |
| Ultima | [fad09c1](https://github.com/sufficit/sufficit-game-ultima/commit/fad09c1) | Release publish, RulesSmoke and 44 JavaScript tests passed. |
| Identity | [4df50a8f](https://github.com/sufficit/sufficit-identity/commit/4df50a8f), [b5afb4e1](https://github.com/sufficit/sufficit-identity/commit/b5afb4e1) | Seven lockfiles resolved the release in package mode, and locked restore passed. The main suite passed 2,338 with 20 skipped. After the CI compiler exposed nullable sequence comparisons in test assertions, the strict build and 31 focused tests passed. |

## Consumers validated without a version edit

- AI API and Web and Background UI restored the target package after forcing fresh resolution of `2.*`. AI's API and 61 web tests passed. Background's 49 tests passed.
- Fleet and Network Control passed the web builds against the target package in isolated source copies without a sibling checkout. Their normal sibling builds passed 4,249 and 31 tests respectively.
- Checkout, Cloud Mobile and Telephony Panel built against the current SUI main checkout containing the tagged revision. Checkout passed 286 tests and Telephony Panel passed 1,780 checks. Cloud Mobile's Release build passed with warnings treated as errors.

## Remote delivery

- The [Blazor server deployment](https://github.com/sufficit/sufficit-blazor/actions/runs/47144409763) finished successfully and all three production hosts passed the application health check. The [package workflow](https://github.com/sufficit/sufficit-blazor/actions/runs/47144409804) pushed `Sufficit.Blazor 1.26.1203.1609`.
- Remote CI passed for [Identity](https://github.com/sufficit/sufficit-identity/actions/runs/47145092616), [Chrome Extension Phone](https://github.com/sufficit/sufficit-chrome-extension-phone/actions/runs/47144149844), [Game Office](https://github.com/sufficit/sufficit-game-office/actions/runs/47144003410), and [Run Console](https://github.com/sufficit/sufficit-services-run/actions/runs/47144002354).
- Ultima's [Pages workflow](https://github.com/sufficit/sufficit-game-ultima/actions/runs/47144001316) stopped at the log-impact replay before deploying. The same step [had already failed on main](https://github.com/sufficit/sufficit-game-ultima/actions/runs/47142125424) before the SUI update. The two failures were distinct assertions in the same replay scenario.
- [Genius CI](https://github.com/sufficit/sufficit-ai-genius/actions/runs/47146403496) passed the source-reference, Windows, iOS simulator and browser-extension jobs. The main suite was verified locally.
- [Vestigium's hosted verification](https://github.com/sufficit/sufficit-vestigium/actions/runs/47145126368) remained queued after local equivalent checks passed.

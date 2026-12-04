# SUIMenu: Discard during startup

Final situation: corrected, integrated to main, published and validated on tablet.

Cause: OnAfterRenderAsync imported the module and called connect even after DisposeAsync. The ElementReference reference already removed reached zero JavaScript. In addition, disconnecting by ElementReference after removal could leave the listener alive.

c81386f and 3537974 correction:
- Initialization maintains ownership of the module until completion; if discarded during import/connect, it releases the late feature without publishing reference in the component.
- Discard idempotent. Disconnection and release of the module at last.
- JS refuses nulos/desconectados elements; Reconnection doesn't duplicate listeners.
- Disconnect uses stable ID, working after DOM removal.

Local evidence:
- Two life cycle tests failed before correction and passed later.
- 1.016 unit tests passed after resource ownership correction.
- After stable ID adjustment, two directed tests and Chromium test passed.
- Chromium covers null/desconectado, reconnection without duplicate navigation by arrows, focus return, disconnection and removal of the resize listener after removing the DOM.

Official publication CI 39986690442 successfully completed (Blazor ad4a87e9, UI 3537974). Public JavaScript initially checked with guard and Map. Then a later post installed 1.26.1023.1639+871e56df, restarting eveo-apps to 13:42:21; JavaScript has returned to WeakMap without guard. 13:43:36 Journal confirms old SUIMenu (OnAfterRenderAsync 24 line, JS 8 line). Tablet reproduced the error of this old version while delaying import and opening New. Therefore, there was NO end-to-end approval of the correction in production. JSInterop timesouts after the circuit crash are a consequence of the failure, not
Manual cancellation of user. Rehearsals pending were interrupted by the officer.

The main clean sufficit-blazor-ui site was advanced by fast-forward from 8a9b3a0 to 3537974 to avoid new compilations with the old library. Preserved Blazor checkout, including other EndPoint/support-access changes. New publication blocked by competition and the explicit rule of AGENTS: do not publish tree with other people's changes without user's decision. ad4a87e9 was not republished on the latest version 871e56df or created staging.

Temporary automation /tmp/sui-menu-tablet-test.py did not save ads. Evidence of failure: 2026-10-23 13:43:36 -03 eveo-apps journal. Tablet validation remains pending after coordinated republishment.

IC 39986621306 library: compilation, components, package, Firefox and WebKit passed. Chromium: 60 passed, ignored 53, a CSS budget failure (123.696 bytes > 120.832). The same failure and the same values exist on the 8a9b3a0 baseline, run39884411980, job120189946550. This task does not change CSS; has not increased budget or concealed failure. Local logs /tmp/menu-ci-chromium.log and /tmp/menu-baseline-ci.log. the previous execution was intentionally replaced after adding disconnection by the ID; no previous deploy was taken as final.


Completion of delivery after explicit user authorization:
- current Blazor/contratos integrated into the main; AI catalogue correction in 942f17a9.
- 40004375828 approved publication IC; installed 1.26.1023.1848+942f17a9 in point-apps, eveo-apps and castrum-apps, all Healthy.
- JS module hash on the three hosts identical to the corrected source: 54de0a8faebc6b384a86a741d578e9dd5c06ffe3602f926e1553847bca383f67.
- HA1NP62H Tablet, Chrome: interceptada/retardada import while the list has been removed, followed by release; return to the list remained functional.
- Twenty immediate cycles Novo/Cancelar passed without saving records.
- Mobile menu opened in 390px, without horizontal overflow or JS exceptions.
- Captura: /mnt/workspaces/sufficit/tmp/sui-menu-disposal-mobile.png.
- Journal eveo-apps since 18:56:47 UTC without SUIMenu or circuit drops.
- Temporary evidence: /tmp/sui-menu-tablet-test-final.log. The CSS limit independent of the library registered above has not been changed.

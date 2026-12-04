# Menu removed during startup

Objective: to prevent erro/circuito disconnected when SUIMenu leaves the tree while import/connect JavaScript is in progress, releasing references and listeners.

1. Finished — reproduce the race with deterministic test and examine life cycle.
2. Finished — fix component and its JavaScript and validate boot, discard and reentry.
3. Finished — integrate authorized Blazor changes, validate, publish and test on tablet.
4. Finished — record results and limits.

Known playback: ads → New immediately after list appears; SUIMenu.razor.js connect receives panel null (addEventListener). No data mutations for this test. Preserve normal menu, keyboard, focus and resize cleanup.

Regression reproduced: both MenuLifecicleTests tests failed before correction.

Validation: 1.016 unit tests and a Chromium nulos/desconectados element test, reconnection, keyboard, focus and disconnection passed.

Blocking: CI 39986690442 published correctly, but later publication 1.26.1023.1639+871e56df replaced UI with the old code. Tablet reproduced the old 13:43:36 failure. Checkout Blazor contains other people's changes; AGENTS requires decision before publishing this tree. Original UI was updated by fast-forward until 3537974.

2026-10-23: User authorized to publish and integrate everything into the main, including current Blazor tree. Order: review and test current changes; integrate by worktree; official publication; tablet validation; Final record. Previous block solved by explicit authorization.

CI 40004375828 successfully completed. Three Healthy hosts in 1.26.1023.1848+942f17a9. Tablet passed late import, 20 cycles Novo/Cancelar and mobile menu 390px without gravações/erros JS/overflow. Eveo-apps Journal without SUIMenu or circuit drops since the start of the test (18:56:47 UTC).

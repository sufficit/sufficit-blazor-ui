# Alignment learned in Identity and Fleet

`1566ff4` base, `task/identity-fleet-sui` branch. Skills sufficit-frontend and software-development. No change in pre-existing local csproj.

Identity Metrics already aligns campos/ações by base. Fleet centered the buttons including the search label. SUI already provides `SUIStack AlignItems="End"`; no other abstraction was created. Extended the Stack example, generated catalog and [composition orientation](../components/REFERENCE-FORMS-FIELD-ACTION-ALIGNMENT.md).

Validation: 68 catalog synchronized and compiled examples; host build Release; 596 unit tests; new browser test on 1280px and 390px, passing the three engines Chromium, Firefox and WebKit (6 cases). The tests await the interactive connection before editing. An initial execution used the incorrect default port; corrected `SUI_CATALOG_URL=http://127.0.0.1:5312` configuration. The minimum width of the example was adjusted to 16rem after measuring the mobile layout.

In consumers: Identity 78 tests UI/rotas/permissões, Fleet 6 console tests; filter control and pause exercised in isolated simulated Fleet, with common base and 36px height, claro/escuro themes. Identity inspected with 1.28.0 package (not with local library), six filters with 44px and no mobile overflow. Actual Vault form validated in host without storage services. Full adoption limits registered in the Identity report. No deploy on this task.

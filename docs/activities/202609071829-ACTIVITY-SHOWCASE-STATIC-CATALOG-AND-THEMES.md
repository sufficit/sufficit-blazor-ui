# Static catalogue, themes and component contracts

Status: completed locally. Remote publishing not executed.

## Entrega

Display standalone Blazor WebAssembly with 68 executable components, index by family, search, parameter documentation and copyable Razor examples. Host Server preserved; They both use the shared RCL of demonstrations. Compositions show EditForm, pagination, pending changes and dialogues. The query string navigation works on static hosting without rewrite.

claro/escuro/sistema theme follows the device, persists in the browser, offers three palettes and two densities and exports C#. Public presets SUITheme.Light/Dark and semantic contrasts complete the theme API. The provider remains global and unique, including for body portals.

The library received field integration with EditContext by composition, change notifications and parsing errors; Remote cancellation of autocomplete; RowKey and table materialization; Snackbar descarte/dispatcher; Style correction and Stack zero spacing and numerical limits not provided. Shared CSS has been split and its compatibility copies are now produced by build. No limit on the size of the bundle has been increased.

Workflow Pages delivered with gates and artifact; deploy limited to main, without publication by PR. Runbook explains Pages configuration, execution, maintenance, and recovery. README, changelog and updated formulário/tema contracts.

## Validation executed

- Build Release of 7 projects, warnings as errors: zero erros/avisos.
- component and contract tests: 548 passed. The number includes theories per file; the growth also reflects the division of the CSS, in addition to new regressions.
- Chromium Server: 45 passed, including axe, behavior, budgets and visual references. Subpath smoke executed under /app.
- Chromium from WASM published: 7 passed under /suficit-blazor-ui/ and the same 7 passed under /. Cover 68 pages, reload, search, field restoration, validation, pagination, themes and dark claro/mobile desktop accessibility.
- All 68 copyable Razor texts compiled in independent temporary RCL.
- updated generated metadata; parameters compared by reflecton with the component API. Regenerate public baseline: no signature removed.
- Checked CSS: 53.993 bytes gross, 9.890 gzip and 8.664 Brotli, within existing 54.000 / 10.000 / 8.800 bytes ceilings.
- dotnet publish Release produziu artefato WASM com trimming; preparador validou assets e base. YAML do workflow validado por parser.
- local package Sufficit.Blazor.UI.2.0.0-review.catalog.nupkg inspected and installed in RCL and temporary Blazor Web App net10.0; app run in root and /app, checking markup, CSS global/isolation and JavaScript modules.
- Independent visual review: pass after fixing Cancel in the initial form and reduce snippets to the actual members used. Desktop, mobile, component and themes captures in .impeccable/review/ (local artifacts).
- Four docs/baselines/catalog Server baselines intentionally updated for correct Layout area composition and rechecked.

## Limits and decisions

GitHub Pages and NuGet have not been published remotely. Activate Pages with GitHub Actions origin and send code to main enables delivered stream. The local package has revision version only; release follows the existing tag process.

This round executed Chromium; Firefox/WebKit and Lighthouse have not been rerun. The auxiliary visual detector operated in degraded regex mode, so the visual conclusion is based on captures, review and browser testing.

fields with ValueExpression within EditForm now notify and read messages; consumers with manual validation should review duplication of messages. The signatures and inheritance have been preserved. Isolated simultaneous themes, virtualization of tables and migration of external consumers are not part of this delivery. The previous rollout plans remain as separate work.

## Artifacts and operation

- Site publicado local: artifacts/showcase/wwwroot (base /sufficit-blazor-ui/).
- Pacote: artifacts/catalog-implementation/packages/.
- Operation: ../RUNBOOK-SHOWCASE-PAGES.md.
- Visual system: ../../DESIGN.md; product: ../../PRODUCT.md.

The temporary PLAN-catalogo-estatico.md plan was terminated after validation and replaced by this record. No commit or push performed in this activity.

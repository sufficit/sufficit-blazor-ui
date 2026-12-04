# SUI component adoption across consumers

**Status:** Implementado em `sufficit-blazor`, `sufficit-ai-genius`, nas três
superfícies de `sufficit-identity` e em `sufficit-cloud-mobile`
**Opened:** 2026-08-09
**Closed:** 2026-12-04
**Escopo:** `sufficit-blazor`, `sufficit-ai-genius`, `sufficit-identity`,
`sufficit-cloud-mobile`

## Objetivo

Adotar os componentes `SUI*` desta biblioteca nas aplicações Sufficit que têm
UI Blazor, substituindo os componentes locais (e, onde couber, reduzindo a
dependência do MudBlazor), sem quebrar o que funciona hoje.

## Consumer status at the time of adoption

| Projeto | Framework | UI | Status |
| --- | --- | --- | --- |
| `sufficit-blazor-ui` | `net10.0` | Componentes SUI autônomos (sem MudBlazor), CSS próprio (`sufficit-ui.css`), contrato `ISuiTheme` | Biblioteca |
| `sufficit-blazor` | `net10.0` | MudBlazor para componentes restantes + SUI via `ProjectReference` | **Implementado** |
| `sufficit-ai-genius` | `net10.0` | `Sufficit.AI.Genius.UI` já referencia SUI | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI.Management`) | `net10.0` | SUI adotado: `SuiThemeProvider` + `IdentitySuiTheme`, 30 páginas + 2 layouts migrados, 4 componentes promovidos | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI`) | `net10.0` | SUI referenciada; `SUISelect` adotado e assets global/isolation carregados pelo host | **Implementado** |
| `sufficit-identity` (`Sufficit.Identity.UI.Vault`) | `net10.0` | SUI adotado; componentes antigos do projeto Components removidos | **Implementado** |
| `sufficit-cloud-mobile` | `net10.0` | SUI completo (MudBlazor removido); biblioteca SUI expandida para 44 componentes + serviços Dialog/Snackbar | **Implementado** |

> Observação: as UIs pendentes vivem **dentro** do repositório
> `sufficit-identity` (em `src/ui/`), não são repositórios separados. A adoção é
> construção (nenhuma usa MudBlazor).

Um RCL Razor não atravessa a diferença de framework, então a migração para
`net10.0` é pré-requisito para qualquer consumo.

## Bloqueadores levantados

**1. Tetos de versão explícitos.** Cinco `PackageReference` no `sufficit-blazor`
usam `[*,10.0.0)`, ou seja, proíbem explicitamente 10.x:
`Microsoft.AspNetCore.Authentication.OpenIdConnect`,
`Microsoft.AspNetCore.Components.Web`,
`Microsoft.AspNetCore.Components.WebAssembly.Server`,
`Microsoft.AspNetCore.SpaProxy`,
`Microsoft.AspNetCore.SpaServices.Extensions`.

Esses tetos foram postos por alguma razão — provavelmente uma incompatibilidade
conhecida. **Antes de removê-los, vale recuperar o motivo** (histórico do git ou
memória do time). Subir o teto às cegas é o risco mais concreto deste plano.

**2. Pacotes ancorados em 2.x.** Vários `Microsoft.AspNetCore.*` estão em
`2.*` (`Authentication`, `Authentication.Cookies`, `Http.Abstractions`,
`Mvc.RazorPages`). Em projetos que referenciam o framework compartilhado, esses
pacotes standalone são redundantes desde o .NET Core 3 e costumam ser resquício.
Provavelmente devem sair, não subir de versão.

**3. WebAssembly.** Cinco projetos usam WASM (`Sufficit.Blazor.Server`,
`Sufficit.Blazor`, `Sufficit.Blazor.Client`, `Sufficit.AI.Web`,
`Sufficit.AI.Api`). É a parte mais sensível de uma troca de framework: o runtime
WASM é recompilado e problemas aparecem em execução, não na build.

**4. `MudBlazor Version="*"` no `sufficit-blazor`.** Curinga irrestrito. Durante
a migração convém fixá-lo, para não misturar duas variáveis (framework novo +
versão de UI diferente) no mesmo diagnóstico.

## Esforço de troca de componentes

`sufficit-blazor` — 84 arquivos `.razor` referenciam algum componente que a
biblioteca agora fornece:

| Antigo | Novo | Arquivos |
| --- | --- | --- |
| `TableNoRecords` | `SUITableEmpty` | 40 |
| `MudButtonEnchanted` | `SUIButton` | 16 |
| `MudNavGroupEnhanted` | `SUINavGroup` | 16 |
| `LoadingButton` | `SUILoadingButton` | 5 |
| `MudNavLinkEnchanted` | `SUINavLink` | 3 |
| `MudIconButtonEnchanted` | `SUIIconButton` | 2 |
| `SkeletonLoader` | `SUISkeletonLoader` | 2 |
| `EmptyState` | `SUIEmptyState` | 1 |
| `MudSwitchButton` | `SUISwitchButton` | 1 |

`sufficit-ai` **não usa nenhum** deles hoje. Ali é adoção, não migração — e
vale confirmar se compensa antes de investir.

## Fases

Cada fase termina com build verde e pode parar sem deixar trabalho pela metade.

### Fase 1 — `sufficit-blazor` para `net10.0`

- [x] Subir `<TargetFramework>` dos 6 projetos.
- [x] Fixar `MudBlazor` em `9.8.0` durante a transição.
- [x] Substituir os tetos incompatíveis `[*,10.0.0)` por referências `10.*`.
- [x] Remove redundant ASP.NET Core 2.x dependencies. Sufficit.Blazor commit
      [`353a73a9`](https://github.com/sufficit/sufficit-blazor/commit/353a73a9)
      removed six direct authentication references. The shared library now
      declares `WebUtilities` 10.0.15 and retains the HTTP packages needed
      to register and use `IHttpContextAccessor`. The Release suite passed
      2,760 tests, the published Packing artifact passed 12 authenticated
      transport tests, and Chromium initialized the client in WebAssembly
      against that artifact on loopback.
      [Dependency review](https://github.com/sufficit/sufficit-blazor/blob/353a73a9/docs/activities/202612032355-aspnetcore-dependency-review.md).
- [x] Build e testes verdes (`Sufficit.Blazor.Tests`,
      `Sufficit.Blazor.Provisioning.Tests`, `Sufficit.Blazor.Zabbix.Tests`).
- [x] Verify the deployed `Sufficit.Blazor.Client` in WebAssembly. On
      2026-12-03, two visits to the public home page in the same Chromium
      context returned HTTP 200. Both initialized the .NET WebAssembly runtime
      with `Sufficit.Blazor.Client` as the entry assembly, resolved
      `Sufficit.Blazor.UI.dll` through the runtime, and reported no page or
      console errors. The first visit negotiated a Blazor Server circuit while
      downloading the runtime. The second made no `/_blazor/negotiate`
      request. The deployed stylesheet matched the one in the
      `Sufficit.Blazor.UI 2.26.1203.1515` NuGet package byte for byte.
      This check covered the public home page. Authenticated screens remain
      part of the visual review below.
      [Deployment of `3018374a`](https://github.com/sufficit/sufficit-blazor/actions/runs/47144409763).

### Fase 2 — trocar os componentes no `sufficit-blazor`

- [x] Referenciar `Sufficit.Blazor.UI` e **incluir o stylesheet
      `sufficit-ui.css`** (e, se quiser dark mode, o atributo
      `data-sui-theme="dark"`). A biblioteca não traz mais o MudBlazor, então o
      `MudBlazor.min.css` deixa de ser necessário **apenas para os componentes
      SUI** — mas qualquer outro uso de MudBlazor na aplicação continua
      precisando do pacote e do próprio CSS.
- [x] **Atenção à mudança de API:** os parâmetros que antes usavam enums do
      MudBlazor (`Color`, `Variant`, `Size`, `ButtonType`, `Typo`, `Align`)
      agora usam os enums SUI equivalentes (`SUIColor`, `SUIVariant`, `SUISize`,
      `SUIButtonType`, `SUITypo`, `SUIAlign`) nos usos novos. Os controles de
      ação mantêm uma ponte temporária para os valores legados, evitando uma
      troca big-bang durante a migração.
- [x] Substituir os nomes antigos pelos `SUI*` nos 84 arquivos. Começar por
      `SUITableEmpty` (40 arquivos, componente simples): é o maior ganho com o
      menor risco.
- [x] Migrar `SUINavGroup` — é o mais complexo (flyout rail, collapse
      animado via CSS, accordion entre irmãos). Agora é CSS puro, sem JS nem
      popover portal.
- [x] Remover de `src/Components` os componentes que passaram a vir da
      biblioteca, mantendo os de domínio (`DIDTable`, `UserRolesTable`,
      `ClientView`, `Features/*`).
- [x] Review representative migrated screens in local previews and in production.
  - [x] Review representative Sufficit.Blazor screens with synthetic data
        (2026-12-04, Chromium, 1440/768/390 px). Reference the consumer's
        `DESIGN.md` collection and editor rules and the existing SUI styling.
        All four previews passed their browser checks. Protocols kept the
        list and editor on separate views and the save/discard footer visible
        on mobile, including dark mode. Outbound Routes passed search,
        URL-driven editing, simulation, and keyboard reordering. Extensions
        kept the action column usable without horizontal scrolling and passed
        the keyboard and filtering checks. Call Trace passed light and dark
        layouts, the empty and retry states, role-based visibility, and the
        200% zoom check. That preview needed a temporary fixture copy that
        registered the existing `CallRecordingClient` and returned an empty
        tag list from its loopback API.
        [Preview projects and browser checks](https://github.com/sufficit/sufficit-blazor/tree/353a73a9/validation).
  - [x] Review live data in the designated Sufficit customer context
        (2026-12-04, signed-in Genius browser). Extensions rendered 28 rows
        with a 357 px table at a 390 px viewport. The Calls listing exposed
        a trace link scoped to the same customer. Its detail page showed
        channel records and expanded a record. Outbound Assignment opened,
        and the customer Outbound Routes page loaded and opened the simulator.
        This check was read-only.
  - [x] Verify Protocols in the signed-in Sufficit customer context
        (2026-12-04). A startup regression reproduced the missing
        `ITelephonyDestinationSource` registration. After deploying
        `7ddd0281`, the Genius browser loaded the list, opened the editor,
        verified the name field at 390 px, and returned to the same list
        after discarding the unsaved draft.
        [Fix and validation](https://github.com/sufficit/sufficit-blazor/blob/ea32fedf/docs/activities/202612040307-protocols-production-render.md).

### Fase 3 — adotar nas UIs do `sufficit-identity`

As UIs vivem no repositório `sufficit-identity`, em `src/ui/`, e não usam
MudBlazor — adoção é construção.

- [x] `Sufficit.Identity.UI.Management` (UI de gestão) — **implementado**:
      `SuiThemeProvider` + `IdentitySuiTheme` (paleta vermelha), `sufficit-ui.css`
      linkado, 4 componentes promovidos (`SUIIcon`/`SUIEmptyState`/
      `SUIPageHeader`/`SUIStatusBadge`), 30 páginas + 2 layouts migrados.
      Detalhes em
      [atividade 202608092045](202608092045-completed-identity-management-adoption.md).
- [x] `Sufficit.Identity.UI` (UI pública) — `net10.0`, referência direta à SUI,
      `sufficit-ui.css`, bundle `Sufficit.Identity.Server.styles.css` e
      `SUISelect` no seletor de cultura. Os formulários de autenticação mantêm
      seus controles e CSS de produto: não há ganho em trocar toda a superfície
      apenas para aumentar a contagem de componentes compartilhados.
- [x] `Sufficit.Identity.UI.Vault` — **implementado**: 4 componentes migrados,
      `AddSufficitUI` registado, `SUIThemeProvider` no `App.razor`. Os componentes
      antigos (`AppIcon`/`EmptyState`/`PageHeader`/`StatusBadge`) foram **removidos**
      do projeto `Sufficit.Identity.UI.Components`. Detalhes em
      [atividade 202608092140](202608092140-completed-vault-adoption.md).
- [x] Adopt `SUINavLink` and `SUINavGroup` in Management. The module
      sections start expanded and preserve the permission filter and order.
      The authenticated local browser check passed at 1440 and 390 px,
      including active links, keyboard disclosure, and closing the mobile
      drawer after following a link or pressing Escape. The solution passed
      2,355 tests against the published SUI package in locked mode.
      [Identity implementation and verification](https://github.com/sufficit/sufficit-identity/blob/a499ecfa/docs/activities/202612040318-management-sui-navigation.md).
- [x] Confirmar o framework (`net10.0`) e o `ProjectReference` em cada projeto;
      um RCL Razor não atravessa diferença de framework.
- [x] Complete the visual review of the affected Identity surfaces.
  - [x] Check the public sign-in page in production (2026-12-04, Chromium
        at 1440 and 390 px). The SUI and product stylesheets loaded, the
        password field remained visible, and the page fit both widths.
        The culture selector opened with Enter, returned focus on Escape,
        and switched the page to English in an isolated browser context.
  - [x] Check the authenticated personal Vault in production (2026-12-04,
        Genius extension at 1440 and 390 px). The SUI page header and status
        badges rendered. At 390 px the shell and page header measured 366 px
        wide. The review was read-only.
  - [x] Check the new Management navigation in production. The signed-in
        page rendered four SUI navigation groups after the Identity rollout
        on 2026-12-04. The Vault stylesheet included the new desktop
        scrollbar, and the signed-in page measured a 12 px scrollbar gutter
        at 1440 px.
    - [x] Confirm cluster health, active revision, and CI for the candidate.
          On 2026-12-04 all three application nodes reported readiness at
          `3c059067`. The candidate `a499ecfa` passed the
          [Identity CI workflow](https://github.com/sufficit/sufficit-identity/actions/runs/47280284511).
          The intervening source changes affect the Management navigation
          and its tests. No database migration files changed.
    - [x] Package and verify the Identity candidate locally.
          Archive `20261204T062357Z-a499ecf.tar.gz`, SHA-256
          `6e96777041d86560a0f6eed51678b2664ef435cb8a1fa46b6d67da8c591af96f`.
    - [x] Verify CI and package the updated candidate `c185c19b`, including
          the Vault scrollbar fix. The deployment used archive
          `20261204T063151Z-c185c19.tar.gz`.
    - [x] Restore the supported release layout, then prepare and activate the
          release one host at a time. The original live directory on each node
          became the rollback release under `/opt/sufficit-identity.releases`
          by atomic exchange. The layout conversion preserved each running
          service PID. The subsequent activation deployed `c185c19b` to all
          three nodes and verified readiness, certificate, and JWKS uniformity.
          [Production rollout and browser evidence](https://github.com/sufficit/sufficit-identity/blob/f1f52895/docs/activities/202612040339-management-vault-production-rollout.md).

### Fase 3 (concluída) — `sufficit-ai-genius`

- [x] `Sufficit.AI.Genius.UI` já referencia `Sufficit.Blazor.UI` e consome os
      `SUI*` em `_Imports.razor`. (O projeto `Mobile`, em `heads/`, ainda usa
      MudBlazor — fora do escopo desta adoção web.)

### Fase 4 — contrato de temas (entregue)

- [x] Contrato `ISuiTheme` (`SuiPalette`/`SuiTypography`/`SuiLayout`) criado no
      `sufficit-blazor-ui`, com `SuiThemeProvider` que injeta as variáveis CSS.
      Cada consumidor implementa o seu tema (ex.: `IdentitySuiTheme` com
      `#cc0000`) e regista via `AddSufficitUI`. Substitui a ponte CSS frágil
      anterior. Detalhes na mesma atividade da Fase 3 do Management.
- [x] `sufficit-blazor` uses `SUIThemeProvider` in `SufficitThemeContainer`.
      `SufficitSuiTheme` defines the light and dark palettes, and `ThemeService`
      resolves and persists the user's preference. The native theme was
      [introduced in `d2ce37db`](https://github.com/sufficit/sufficit-blazor/commit/d2ce37db),
      and the legacy MudBlazor runtime and assets were
      [removed in `c1056ee7`](https://github.com/sufficit/sufficit-blazor/commit/c1056ee7).
      On 2026-12-04, the production health endpoint reported
      `Healthy` for `1.26.1204.0553+7ddd028189178d6478c3d21dbf7a573da6c117ac`.
      Both migration commits are ancestors of that revision, which contains
      no `MudThemeContainer` references in the app source or tests.
      [Production deployment](https://github.com/sufficit/sufficit-blazor/actions/runs/47275614977).
      Both `SufficitSuiThemeTests` contrast cases passed locally after a fresh
      restore, covering light and dark primary actions and body text.

## Riscos

- **Os tetos de versão são o risco principal.** Foram postos deliberadamente e
  o motivo não está documentado.
- **WASM em runtime.** Build verde não é garantia; testar as telas.
- **CSS.** A biblioteca agora traz o próprio `sufficit-ui.css` (tokens `--sui-*`,
  visual limpo, não Material). Os componentes SUI não dependem mais do
  `MudBlazor.min.css`; qualquer diferença visual é esperada e precisa de revisão
  tela a tela.
- **Mudança de tipos.** Os enums SUI são o contrato recomendado para código
  novo; os controles de ação preservam temporariamente valores legados para
  permitir migração incremental.

## Nota de método

Os números vieram da leitura dos repositórios e foram conferidos após a
migração. A solução do `sufficit-blazor` compilou com 32 projetos; os testes
executados passaram em `235 + 45 + 16` casos, além dos 3 testes específicos do
`SUINavGroup`.

Em 2026-08-14, a última reavaliação do `sufficit-identity` confirmou por build
estrito que o bundle `Sufficit.Identity.Server.styles.css` importa o CSS
isolation da SUI. A solução compilou com zero warnings/erros e os 712 testes do
consumer passaram. O plano considera adoção como cumprimento do contrato de
integração e uso onde existe sobreposição real, não como reescrita compulsória
de toda UI pública.

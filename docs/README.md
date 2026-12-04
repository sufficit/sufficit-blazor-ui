# Índice de documentação

Este diretório é organizado pelo propósito de cada documento. `README.md` é
reservado para índices; todo outro arquivo Markdown usa `TYPE-SUBJECT.md`,
com prefixo de tipo em maiúsculas e sujeito em kebab-case maiúsculo. Trabalho
concluído é arquivado em `activities/` com prefixo de timestamp
`YYYYMMDDHHmm-`.

- [Vitrine: composições, temas e desempenho](USAGE-SHOWCASE-WORKSPACE.md)

## Convenção de nomes

| Prefixo | Uso |
| --- | --- |
| `ARCHITECTURE-` | Fronteiras duráveis, propriedade e decisões técnicas |
| `DESIGN-` | Intenção de produto, interação e regras do sistema visual |
| `PLAN-` | Trabalho ativo com gates explícitos — apenas itens pendentes |
| `RUNBOOK-` | Procedimento operacional ordenado, validação e rollback |
| `USAGE-` | Configuração e uso voltado ao consumidor de um recurso implementado |
| `EVALUATION-` | Instruções de avaliação ou avaliação datada |
| `INVESTIGATION-` | Evidência com limite de tempo, diagnóstico e conclusões |

## Avaliações
- [Blazor competitors and their distinguishing features](evaluations/EVALUATION-2026-12-02-BLAZOR-COMPETITORS.md) — server-grid contracts and library profiles.

- [Revisão da biblioteca — 2026-09-11](EVALUATION-LIBRARY-REVIEW-20260911.md) —
  nota por área, achados verificados (versão calendário perde para SemVer
  legado listado, worktrees órfãos, budgets sem folga, docs e bUnit
  incompletos) e roadmap P0–P4 de atualizações

- [Avaliação independente — 2026-12-01](evaluations/EVALUATION-2026-12-01-claude-fable-5-2.md) —
  nota 6,9/10 (5,4 em 2026-09-19), comparação com 11 bibliotecas abertas e 4
  suítes comerciais, cinco apêndices detalhados em
  `evaluations/2026-12-01-appendices/`
- [Avaliação — 2026-10-04](evaluations/EVALUATION-2026-10-04-sufficit-ai-genius.md)
  e [2026-09-19](evaluations/EVALUATION-2026-09-19-claude-fable-5-1.md)

## Uso

- [Modos de renderização](USAGE-RENDER-MODES.md) — o que está provado por
  teste em cada modo (interativo, estático, pré-renderização)

## Runbooks

- [Vitrine estática e GitHub Pages](RUNBOOK-SHOWCASE-PAGES.md) — estrutura, exemplos,
  publicação, validação em raiz/subpasta e recuperação

- [Release do pacote SUI](RUNBOOK-RELEASE.md) — tag UTC Sufficit, gates, publicação,
  verificação e recuperação

## Design

- [Hierarquia visual: em que ordem a tela é lida](DESIGN-VISUAL-HIERARCHY.md) —
  papéis de leitura e a escala de cada um, por que cor sozinha não cria
  hierarquia, razão mínima perceptível, e onde a consequência de uma ação mora
- [Rampa tipográfica: duas famílias, uma direção](DESIGN-TYPOGRAPHY-RAMP.md) —
  decisão F3: papéis semânticos são a direção para telas operacionais novas, a
  família Material segue suportada até a próxima major, e o mapeamento por
  vizinho mais próximo entre as duas

## Arquitetura

- [Component simplicity, composition and inheritance](ARCHITECTURE-COMPONENT-EXTENSIBILITY.md)
- [Versionamento, compatibilidade e TFMs](ARCHITECTURE-VERSIONING-AND-TFM.md) —
  calendário Sufficit, compatibilidade, política de retirada de framework e API baseline

## Padrões (rfc/)

- [Revisão de aderência a padrões — 2026-09-19](rfc/) — um documento por
  padrão aplicável (WCAG 2.2/ARIA, HTML/Popover, Clipboard, CSP3, RFCs
  9562/3339/3986/2397) com evidências do código, gaps priorizados e
  justificativas dos padrões avaliados sem documento; processo regenerável em
  `rfc/AGENTS.md`

## Trabalho concluído (activities/)

- [Dialog recovery after Blazor Server circuit loss](activities/202612040430-dialog-circuit-recovery.md)
- [Post-evaluation backlog follow-up](activities/202612040401-post-evaluation-backlog.md) —
  completed items and the final WebKit review.
- [SUI component adoption across consumers](activities/202612040352-consumer-migration.md) —
  implementation and verification across Blazor, Identity, Genius, and Cloud Mobile.
- [Select icons in SUI and voicemail](activities/202612031521-select-icons.md)
- [Full-width form fields](activities/202610141515-form-grid-full-width.md)
- [Tabs interop lifecycle](activities/202610141545-tabs-interop-lifecycle.md)
- [Typography defaults and Material compatibility](activities/202612031508-typography-decisions.md)
- [SUI 2.26.1203.1515 consumer update](activities/202612031315-sui-1515-consumer-update.md)
- [Applied filters in server table requests](activities/202612030011-typed-table-filters.md)

- [Razor parameter compatibility](activities/202612022313-razor-parameter-contract.md)

- [Dialog focus and Lighthouse evidence](activities/202612022259-dialog-focus-and-lighthouse.md)

- [Table data and rendering](activities/202612022243-table-data-and-rendering.md)

- [December evaluation quality follow-up](activities/202612022227-evaluation-quality-followup.md)

- [September library review follow-up](activities/202609200000-library-review-followup.md)
- [Menu disposal and tablet verification](activities/202610231558-menu-disposal.md)


- [Execução do roteiro da avaliação de 2026-12-01](activities/202612021505-evaluation-20261201-followup.md) —
  item a item com evidência: correções de segurança, acessibilidade e
  comportamento, diálogos empilháveis, módulos versionados, remoção das pontes
  obsoletas, seis releases (`v2.26.1201.1701` a `v2.26.1202.1812`) e o que foi
  fechado como não adotado
- [Limpeza da API pública](activities/202609120330-completed-api-cleanup.md) —
  26 pontes removidas, `SUIItem` em PascalCase, `SUIAlert.OnClose`,
  consumidores migrados em lockstep (2026-09-11/12)
- [Versionamento Sufficit e limpeza do catálogo NuGet](activities/202609081807-sufficit-versioning-plan.md) —
  plano recuperado da worktree; padrão 1.yy.MMdd.HHmm, OIDC e deslistagem pendente

- [Seletores SUI na vitrine](activities/202609071907-completed-seletores-sui-vitrine.md) — dropdowns
  do cabeçalho/editor, contraste de seleção e retorno de foco

- [Publicação da vitrine no GitHub Pages](activities/202609071848-completed-publicacao-vitrine-pages.md) —
  deploy público, CodeQL alinhado e CI validado nos três navegadores

- [Catálogo estático e temas](activities/202609071829-completed-catalogo-estatico-temas.md) — vitrine WASM,
  GitHub Pages, 68 exemplos executáveis e contratos de componentes

- [Polimento da cor de ações primárias](activities/202608141506-completed-primary-action-color-polish.md) —
  acento âmbar separado da superfície ember, texto branco quente e contratos
  de contraste/estados nos dois temas
- [Alinhamento e ritmo do catálogo](activities/202608141448-completed-catalog-alignment-polish.md) —
  `SUIChoiceCard` sem tracks vazios, radios alinhados, headings com ritmo
  consistente e contratos geométricos desktop/mobile
- [Próxima etapa de engenharia da SUI](activities/202608141432-completed-sui-next-stage.md) —
  release determinístico, `SUIFormGrid`, regressão visual multi-browser,
  pacote executável, bundle CSS, skill desacoplada e último consumer validados
- [Independência de terceiros e hardening de testes](activities/202608141603-completed-frontend-test-hardening.md) —
  tokens CSS de terceiros removidos, guardas de convenção/tamanho/estilo,
  a11y ampliada, budgets de runtime e gate Lighthouse no CI
- [Arquitetura e hardening da biblioteca SUI](activities/202608141316-completed-sui-architecture-hardening.md) —
  famílias de componentes, CSS híbrido, módulos colocalizados, acessibilidade,
  catálogo, pacote multialvo e rollout nos consumidores concluídos
- [Adoção SUI no Vault + remoção dos componentes antigos](activities/202608092140-completed-vault-adoption.md) —
  Vault migrado, `AppIcon`/`EmptyState`/`PageHeader`/`StatusBadge` extintos do identity
- [Adoção SUI no cloud-mobile — completa](activities/202608092113-completed-cloud-mobile.md) —
  biblioteca expandida para 44 componentes + serviços, MudBlazor removido, 9 páginas migradas
- [Adoção SUI no Identity Management + contrato de temas](activities/202608092045-completed-identity-management-adoption.md) —
  `ISUITheme`/`SUIThemeProvider`, 4 componentes promovidos, Management migrado
- [Remoção do MudBlazor no Sufficit.Blazor](https://github.com/sufficit/sufficit-blazor/blob/main/docs/activities/202611172106-mudblazor-removal.md) —
  migração do aplicativo e verificação do artefato publicado

- [Correção de cópia sob política de permissões](activities/202611161533-clipboard-permissions.md)

- [Upload e reprodução de áudio compartilhados](activities/202611161727-file-upload-audio-player.md).

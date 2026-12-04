# Changelog

Todas as mudanças relevantes deste pacote serão registradas neste arquivo.

O projeto segue o calendário Sufficit `1.yy.MMdd.HHmm` em UTC, derivado de
tags Git `v1.yy.MMdd.HHmm`. Entradas SemVer anteriores são histórico; não
definem a numeração das próximas publicações.

## [Unreleased]

### Added
- Compact screens (up to 599.98px) open `SUIDialogHost` dialogs (the modal screens that open in the centre) full screen. Products give them a soft themed background through `--sui-overlay-compact-background` (default: surface). Context menus and other popovers stay anchored popovers (`SUIContextMenu.CloseLabel`, which 2.26.1204.1554 added for a full-screen menu, is removed again; no consumer used it).
- `SUIDataTable.Source` binds immutable applied filters to paging, sorting, refreshes and retries. Replace the source on Apply to return to the first page.
- `SUICheckbox.ErrorText`, matching the other fields.
- `SUITexts`: the texts the library writes with no parameter in between (close
  buttons of alert and snackbar, confirmation dialog actions, clipboard
  messages). Portuguese by default; register another language with
  `AddSufficitUI(options => options.Texts = SUITexts.English)` or a modified
  copy.
- Agent-facing documentation published with the showcase: `llms.txt` (setup,
  rules and index), `llms-full.txt` (every parameter and a compiled example
  per component) and `components.json`, generated from the demo catalog.
- `SUIContextMenu`: pointer- or trigger-anchored actions in the native top
  layer, with viewport clamping, keyboard navigation and focus restoration.
- `SUIArtwork` (namespace `Sufficit.Blazor.UI.Artwork`, folder `src/Artwork`):
  a decorative layer drawn from math, not a control. `SignalWaves` draws a
  field of signal waves as inline SVG (no image file, no generated `style`,
  safe under strict CSP), calm on one side and rising into a peak, with one
  lead line in `--sui-primary`. Parameters: `Pattern`, `Calm`
  (Start/Top/Adaptive), `Peak`, `Seed`, `Lines`, `Motion`. The containing
  element becomes the positioning and clipping box; drift on hover is off
  under reduced motion and the art hides under forced colours. Usage rules in
  README and `DESIGN-VISUAL-HIERARCHY.md`.
- `SUIVariant.Glass` and `SUICard.VariantValue`: a translucent, blurred card
  surface for cards placed over `SUIArtwork`.

### Fixed
- Snackbar and toast expiration stays paused until both pointer hover and keyboard focus leave.
- Snackbar close buttons and toast actions retain keyboard focus when an earlier notification expires.
- Rail flyouts no longer coordinate through a process-wide static event. On
  Blazor Server one user opening a rail group closed the flyout of every other
  user and touched their components outside their dispatcher. Coordination is
  now scoped to the session.
- `SUIChip` with `OnClick` is announced by its visible text. The default
  `ActionLabel` ("Selecionar") replaced that text for assistive technology;
  the parameter is now optional and empty by default.
- Icon markup: `url()` outside the fragment is rejected in every attribute
  (it was only checked in `style`), and character references are rejected so
  they cannot rebuild a blocked token.
- `SUILoadingButton` rendered as a link: `Rel` parameter with
  `noopener noreferrer` by default for another browsing context, no `href`
  while disabled, and `aria-disabled="true"` instead of an empty attribute.
- `SUIArtwork` lead line read the undeclared `--sui-primary`; it now reads
  `--sui-color-primary`.

- `SUIDateField`: the selected date is part of the trigger's accessible name
  (it was named by the label alone).
- `SUISlidingTabs`: on touch and narrow screens only tabs that have an icon
  collapse to the icon; a tab without icon keeps its text instead of
  rendering blank.
- `SUISwitch` follows the native `:checked` state, so the thumb moves without
  a re-render (static server rendering).
- `SUITooltip` can be dismissed with Escape and stays while the pointer rests
  on it (WCAG 1.4.13). `HideDelay` default is now 120 ms (was 70).
- `SUIChoiceCard` focus ring uses the full accent (the 30% tint was 1.55:1).
- Lifecycle browser calls in `SUITooltip`, `SUIDialogHost`, `SUIDrawer`,
  `SUISlidingTabs` and `SUITable` tolerate a disconnected circuit, and the
  sliding tabs, table, drawer and numeric modules ignore a null element
  instead of raising a script error that ended the circuit.

- `SUISelect` shows the item whose text value (`Value="2"`) matches a typed
  model value instead of falling back to the placeholder.
- `SUITextField` bound to a nullable number is cleared by an emptied box
  instead of reporting an invalid value.
- `SUIDataTable` with local items clamps an out-of-range `PageIndex` to the
  last page, as its pager already did.
- Snackbars and toasts raised while no host is rendered are kept (up to 8) and
  shown when a host appears, instead of being dropped. A warning names the
  missing host. A dialog still waiting for a host after 5 s is logged as an
  error, and an unknown `SUIIcon` name is logged once.

- `SUIAutocomplete`: text typed and abandoned goes back to the bound value's
  text on focus-out. The box used to keep the new text while the value (and
  the submitted form field) stayed on the previous selection.

- `SUITabs` and `SUISlidingTabs` keep the tab the user chose when the parent
  re-renders with the same one-way `ActiveIndex`; the parent still moves the
  selection by supplying a different value.
- `SUITextField<DateTime>` with `InputType="datetime-local"` shows and parses
  its value (it rendered blank).
- `SUIDateField` marks and selects "today" by the browser's calendar day, not
  the server's.
- `SUIDialogHost`: selecting text inside a dialog and releasing the pointer on
  the backdrop no longer dismisses it.

- `SUIDataTable` keeps the page and page size the user chose when the parent
  re-renders with the same one-way `PageIndex`/`PageSize`.

- Validation messages of `SUITextField`, `SUINumericField`, `SUISelect`,
  `SUIAutocomplete` and `SUIDateField` are announced (`role="alert"`), as
  the checkbox and switch already did.

### Removed
- The obsolete attribute aliases: `UserAttributes` on seventeen components and
  `Attributes` on the four card components. Use `AdditionalAttributes` (or
  plain unmatched attributes), which is what they forwarded to. No consumer in
  the Sufficit workspace used them.
- The obsolete string-severity overloads `ISUISnackbar.Add(message, "warning")`
  and `ISUIToast.Add(message, "warning", ...)`. Pass a `SUITone`
  (`"error"` and `"danger"` were both `SUITone.Danger`). The only consumer
  that used them was migrated first.
- `SUIComponentBase.MergeLegacyAttributes`, which only served those aliases.
- `SUINavLink.TabIndex` and `SUIButton.IconClass` (with `GetIconClass`): they
  were declared and never applied to the markup.

### Fixed
- Browser modules are imported with the library version in the address
  (`...razor.js?v=2.26.1202.611`). The address used to be fixed, so a browser
  that kept an old copy after an upgrade ran the new component against the
  old script; a call to a function that copy did not export ended the
  circuit. Three modules carried a hand-kept `?v=N`; all seventeen are
  versioned now, and modules that share another one load it from the same
  versioned address. `SUIDateField` also tolerates a module without
  `localToday`.

### Changed
- `SUIDialogHost` stacks dialogs. A dialog requested while another is open
  goes on top; the one underneath keeps its state, is `inert`, and stays open
  until it is closed. Before, the open dialog was completed with no result
  and replaced, so a confirmation asked from inside a dialog destroyed the
  dialog that asked. Code that opened a second dialog and relied on the first
  one disappearing has to close the first explicitly.
- The page behind an open dialog no longer scrolls.
- Every public component parameter has an XML summary (234 were missing);
  IntelliSense, the showcase and the generated agent reference show them.
- Form controls (text field, select, checkbox, choice card) draw their edge
  with the new `--sui-control-border`, derived from the theme's
  `border-strong` and `text-primary` so it reaches 3:1 against the surface in
  every palette (WCAG 1.4.11; the light default was 1.48:1). Dividers keep
  `border-strong`. Set `--sui-control-border` in consumer CSS to override.
- `.sui-field__helper` is no longer italic. Helper text reads as secondary
  copy through size and colour only; italic was the one place the library
  used slant for emphasis. Spacing, size and `aria-describedby` are unchanged.
- Showcase home: headline names the library ("Componentes Blazor que
  trabalham juntos", no trailing period), sidebar and labels drop to weights
  400-600, and the secondary hero links use the primary text colour so the
  brand accent stays on the main call to action.
- Heading weights drop from 700 to 600: `sui-text--h1`/`h2`, display,
  headline, title, dialog title and status banner title/action. Size and
  colour carry the hierarchy; `DESIGN-VISUAL-HIERARCHY.md` row 1 updated.
- Rail flyout title is sentence case at 600 without tracking (was uppercase
  700 with .04em). Card section titles and the `overline` variant keep their
  uppercase as documented species markers.

### Added
- `SUITextField.Revealable`: a `password` field gains an eye toggle at the
  inline end that switches the input to `text` and back (`aria-pressed`,
  `aria-controls`, labels from `RevealText`/`HideText`, pt-BR defaults
  "Mostrar valor"/"Ocultar valor"). Opt-in, because a statically rendered
  form cannot run the toggle. With `Clearable` the clear button steps
  inward; with an adornment as well the input reserves three slots
  (`sui-text-field__input--pad-triple`).
- `SUISection.ToneValue` (`SUITone?`): `Danger` (loss: delete, revoke) and
  `Warning` (interruption) tint only the section border and title; copy stays
  neutral, nothing grows or lifts. Null and the other tones keep the markup
  byte-identical. Classes only (`sui-section--tone sui-section--danger|warning`),
  CSP-safe. Replaces hand-made "danger zone" blocks in consumers: Title +
  Description + Actions in the header, the confirmation form as ChildContent.

### Changed
- A section header with Actions is a decision row: the copy fills the line,
  the actions sit at its end and wrap under the copy once it would shrink
  below 16rem (mobile), instead of squeezing the text into a narrow column.

### Fixed
- `SUICopyToClipboard` tries the legacy copy path when the Clipboard API rejects
  a write (including Permissions-Policy), restores focus/selection afterwards and
  reports a manual-copy hint if both paths fail.
- `SUIIcon` now renders its fallback circle when `Name` is explicitly null,
  instead of throwing `NullReferenceException` during markup detection.
- `SUIChip` semantic tints: success, warning, error and info text now mixes 80% of
  the tone with the theme's text colour. Text in the tone's pure colour reached only
  4:1 on its own tint with a consumer palette (warning `#b45309`), and 4.49:1 for the
  default info on `surface-2`. Outlined and text chips are unchanged.
- The CSSOM style initializer now also ships as `_content/Sufficit.Blazor.UI/sui-style.js`
  (stable name; `startSuiStyle()`), for hosts that load Blazor without the
  static-assets manifest and therefore never run the fingerprinted
  `lib.module.js` initializer.

### Corrigido
- CSP estrita (`style-src-attr 'none'`, como no identity): a SUI não renderiza mais atributos `style` com
  valores próprios — o navegador os ignorava e, por exemplo, `SUIFormGrid.ColumnTemplate` caía em colunas
  iguais em produção. Valores limitados viraram classes (`SUISection.Gap` → `sui-section--gap-*`,
  `SUIText.Color` → `sui-color-*`/`sui-text--secondary`, `SUIFilterTree` usa `hidden`, `SUILoadingButton`
  usa a regra `--loading` existente). Valores livres vão em `data-sui-style` e são aplicados via CSSOM por
  um inicializador JS do pacote (`Sufficit.Blazor.UI.lib.module.js`, carregado automaticamente pelo
  Blazor; cobre pré-render, SSR estático, navegação aprimorada e renders interativos):
  `SUIFormGrid.ColumnTemplate`/`MinColumnWidth`, `SUIDrawer.Width`, `SUIProgressLinear.Value`,
  `SUIStat.BackgroundImage`, `SUISkeletonLoader.Size`, `SUIPopover.MaxWidth`, `SUINavGroup.MaxHeight`.
  Antes do JS, a grade com template divide suas trilhas em colunas iguais (antes: uma coluna só).
- `ColumnTemplate`, `MinColumnWidth` e `SUISelect.MenuWidth`/`MenuMaxWidth` passam por allow-list de
  caracteres e funções; valores fora dela são ignorados (antes só `;{}` eram rejeitados).

### Adicionado
- `SUIStyleBuilder` (público) monta `data-sui-style` só com custom properties `--sui-*` validadas;
  consumidores podem usá-lo para tokens por elemento sob CSP estrita. `Style` e `SUITable.RowStyleFunc`
  continuam repassados, mas são ignorados sob CSP estrita — documentado; use `Class`.
- Teste `StrictCspBrowserTests`: catálogo com `style-src-attr 'none'` (`?csp=strict`) mede grade, menu do
  select, progresso, drawer, seção, texto, skeleton, stat, popover e nav group, e falha em qualquer
  `securitypolicyviolation`.
- Segunda rodada de lacunas da migração do Identity (aditivas; markup padrão inalterado):
  - `SUIEmptyState.ToneValue` (`SUITone`): colore o ícone (`Danger` falha, `Warning` alerta, `Neutral`/nulo
    mantém o ícone neutro atenuado) — sem reestilizar `.sui-empty__icon`.
  - `SUISwitch.AlignWithFields`: reserva o espaço de rótulo que o `SUIFormGrid` dá aos campos e centraliza o
    switch na altura do input, alinhando-o aos campos de texto vizinhos.
  - `SUIIcons`: `Key`, `Lock`, `Unlock`, `User`, `Users`, `Check`, `Info`, `Download`, `Upload`, `Eye`,
    `EyeOff`, `Calendar`, `Bell` (mesmo desenho dos nomes do `SUIIcon`).
  - `SUILoadingButton.StartIcon`/`EndIcon`, `SUINavLink.Icon`, `SUINavGroup.Icon`/`ExpandIcon` e
    `SUITableEmpty.Icon` aceitam nomes do `SUIIcon` (ex.: `"key"`), como o `SUIButton`.

### Corrigido
- Marcador `Optional` dos campos: um espaço real separa o rótulo de "(opcional)" na tela e no nome acessível.
- `SUILoadingButton`: o estado imediato `--pending` some assim que o clique é respondido sem `IsLoading`
  (resposta rápida do servidor), em vez de esperar o timeout de 8 s. Submit sem `OnClick` libera quando o
  formulário responde.
- `SUIChoiceCard` com `TrailingContent`: a coluna de texto tem prioridade; o conteúdo final ocupa só o que
  sobra e desce para baixo do texto quando o cartão (não a viewport) fica estreito. Sem `style` inline.
- `SUISelect MenuWidth`/`MenuMaxWidth`: aplicados via CSSOM no módulo JS ao abrir o menu, não mais em atributo
  `style` — funcionam sob CSP estrita (`style-src-attr 'none'`). Valores com `;`, `{` ou `}` são ignorados.

- `SUIButton`/`SUIIconButton`: `AutoLoading` (padrão `true`); `false` desliga o spinner automático para
  handlers que aguardam uma interação (ex.: resultado de diálogo).

### Corrigido
- Botões em carregamento (`SUIButton`, `SUILoadingButton` e o estado imediato `--pending`): o spinner fica
  centralizado no lugar do rótulo, que continua ocupando a largura e o nome acessível mas não é desenhado
  — o spinner não sobrepõe mais as últimas letras.
- `SUITable StackOnMobile`: célula com `DataLabel` e vários filhos (valor + linha secundária, badge + texto)
  não derrama mais o segundo filho na coluna do rótulo; o conteúdo vai numa caixa `sui-td__value`
  (`display: contents` no desktop, sem mudança visual).

- Lacunas da migração do Identity para SUI (todas aditivas; o markup padrão não muda):
  - `SUICheckbox`: `HelperText`/`HelperContent` (descrição com o estilo de helper, ligada por `aria-describedby`)
    e `ChildContent` para rótulo com markup.
  - Fields (`SUITextField`, `SUINumericField`, `SUISelect`): `WarningText` (tom de aviso, anunciado, sem
    `aria-invalid`), `LabelContent` e `HelperContent` (markup); `Optional`/`OptionalText` também no
    `SUIDateField`. `SUITextField`: `Monospace` (fonte `--sui-font-mono`, sem spellcheck) e `Suggestions`
    (`datalist` nativo, texto livre). `SUINumericField`: `Suffix` (unidade dentro do campo, anunciada).
  - `SUIButton`/`SUIIconButton`: o spinner automático só aparece se o `OnClick` ainda estiver pendente após
    `LoadingDelay` (300 ms; negativo desliga); `Loading` força o estado. Ícones aceitam nome do `SUIIcon`
    além de SVG. `SUIIconButton.FocusAsync(preventScroll)` e `SUIButton.FocusAsync(bool)`.
  - `SUIIcon`: `eye`, `user`, `unlock`, `download`, `upload`, `more-vertical` e aliases `close`, `delete`,
    `external-link`.
  - `SUIPagination`: `PreviousLabel`, `NextLabel`, `PageSizeLabel`, `PageLabel`, `RangeFormatter`,
    `EmptyText`, `Disabled` e `PageHref` (navegação por links, ex.: `?page=`).
  - `SUIProgressSteps.StepPositionLabel`; `SUITableSortLabel`: `AscendingLabel`, `DescendingLabel`,
    `UnsortedLabel`.
  - `SUIFormGrid.ColumnTemplate` (colunas desiguais, mantém o empilhamento móvel).
  - `SUITooltip`: `Title`, `Content` (markup) e `PersistentDescription` (texto sempre no DOM, oculto
    visualmente, ligado por `aria-describedby`).
  - `SUIExpansionPanel`: `KeepContentMounted` (conteúdo oculto com `hidden`) e `HeaderContent`.
  - `SUISwitchButton`: `aria-pressed` e `FullWidth` (padrão `true`).
  - `SUIChoiceCard`: modo ação com `Href` ou `OnClick` (card vira link/botão, sem rádio).
- `SUISection` ganhou `Flat`: seção sem card, título em sobrelinha e conteúdo em pilha, para listas de
  configuração e painéis estreitos. Entre duas seções planas há um divisor com o mesmo espaço (`Gap`, padrão
  16px) acima e abaixo, então ele nunca encosta nos controles. Mudança aditiva.
- `SUIStat` ganhou aparências (`Appearance`: `Plain`, `Soft`, `Gradient`, `Image`), ícone em marca d'água,
  `Unit`, `Caption`, variação (`Delta` + `Trend`, com `HigherIsBetter` para métricas em que menor é melhor),
  `Sparkline` (área sem eixos no rodapé), `BackgroundImage` (URL validada; padrão de ondas embutido) e
  `ChildContent`. Novos enums `SUIStatAppearance` e `SUITrend`. Mudança aditiva: o visual padrão continua o mesmo.
- Variações combináveis de `SUIAnimation`: `EnterFade`, `EnterRise`, `EnterZoom`, `LoadingPulse`, `ValueFlash` e
  `ValueGlow`. `Enter` sozinho continua fade + subida; o brilho do número saiu do `ValueChange` padrão e virou `ValueGlow`.
- `SUIAnimation` (`[Flags]`: `None`, `Enter`, `Loading`, `ValueChange`, `CountUp`, `Hover`, `Default`) padroniza as
  animações; padrão da aplicação em `SUIThemeOptions.Animations` (registrado como `SUIAnimationPolicy`), com
  override por componente. `SUIStat` ganhou `Loading` (esqueleto com brilho), destaque e contagem quando o valor
  muda, entrada, elevação no hover só por opção (`Hover` fora do `Default`), e bloco do ícone tingido na cor do card. Documentação em `docs/ANIMATIONS.md`
  e `docs/components/stat.md` (com as referências pesquisadas).

### Fixed

- `SUIFormGrid`: colunas, espaçamento e linhas de rótulo saem em classes (`sui-form-grid--columns-N`, `--gap-N`, `--label-lines-N`), não mais no atributo `style`. Uma página com CSP sem `style-src-attr 'unsafe-inline'` perdia o layout inteiro da grade. O `style` só aparece com `MinColumnWidth` diferente de `14rem` ou com `Style` do consumidor.

- `SUIDialogHost`: um diálogo aberto enquanto o anterior ainda fechava (chamada JS em andamento) era apagado da tela e o `Result` dele nunca completava. O host agora recheca o diálogo atual depois do `await` e só esquece o diálogo que ele mesmo fechou.

- `SUILoadingButton`: o feedback instantâneo (`sui-btn--pending`) é desfeito quando a validação nativa do formulário bloqueia o envio (evento `invalid`). Antes, um submit com campo obrigatório vazio deixava o spinner girando por 8 s sem nada acontecer.

- Cabeçalhos `SUIPageHeader` quebram as ações para outra linha antes de comprimir o título/descrição; diálogos respeitam a altura dinâmica disponível para rolagem com teclado. Consumidores Android devem usar `interactive-widget=resizes-content` na meta viewport.

- `SUIExpansionPanel`: cabeçalho expandido com fundo distinto e altura mínima de 44px; corpo com separador, padding uniforme e tipografia própria. Margens externas do conteúdo não duplicam o espaçamento do painel. `aria-expanded` publica explicitamente `true`/`false` para tecnologias assistivas.

- `SUIStack.Spacing` agora usa classes CSS da escala de espaçamento (0–6), inclusive o padrão 3, para funcionar em aplicações com CSP que bloqueia estilos inline. `Style` continua reservado ao estilo explícito do consumidor.

### Added

- `SUIDialogHost.CloseLabel`: nome acessível do botão de fechar (padrão "Fechar"); hosts em outro idioma passam o próprio texto.

- `SUIDialogOptions.Icon` e overload de `ISUIDialogService.ShowAsync`: ícone opcional no título do diálogo. Chamadas atuais continuam válidas; provedores antigos recebem fallback sem opções. `SUIIcons.Cancel` representa cancelamento com círculo e diagonal.

- `SUITable.Virtualize` (opt-in, padrão `false`): o corpo passa por
  `Virtualize` e só a janela visível de linhas existe no DOM — para listagens
  operacionais de milhares de registros em rolagem contínua. Parâmetros
  `ItemSize` (altura estimada, 44 px) e `OverscanCount` (5). Preserva
  `RowKey`, `RowTemplate`, `RowClassFunc`/`RowStyleFunc`, roving tabindex e o
  contrato de grid; o índice original viaja com cada item (valores duplicados
  não desalinham classes nem `tabindex`). Spacers são `tr` (o `div` padrão é
  expulso da tabela pelo parser HTML). O wrapper vira o contêiner de rolagem
  (`max-height` + `overflow-y`) e, em tabela somente leitura, região focável
  nomeada por `ScrollLabel` (WCAG 2.1.1, regra axe `scrollable-region-focusable`).
  A paginação por composição (`SUIPagination`) segue sendo o caminho
  recomendado para listagens discretas. `SUITable` ganhou code-behind
  (`SUITable.razor.cs`) para respeitar o orçamento de 250 linhas do `.razor`.
- Densidade sistêmica em cascata: token `--sui-density-scale` (1 = confortável,
  ~0,85 = compacta) publicado pelo tema (`SUILayout.DensityScale`) e em `:root`;
  alturas e paddings de controle (`--sui-control-h-*`/`--sui-control-px-*`)
  passam a derivar via `calc()` tanto no CSS quanto nos defaults do modelo.
  Um app inteiro (ou qualquer subárvore) aperta de forma coerente sem
  parâmetros por componente; áreas de toque de navegação seguem literais
  (48/40px) por serem piso de acessibilidade.
- `SUILayout.ZDropdown/ZSticky/ZDrawer/ZBackdrop/ZModal/ZToast/ZTooltip` e
  `SUITypography.FsField`: tokens que existiam só no CSS autoral agora fazem
  parte do modelo de tema e são publicados pelo `SUIThemeCssWriter` —
  consumidores com tipografia própria ou ordem de empilhamento própria
  conseguem tematizá-los.
- `.editorconfig` na raiz (convenções que o código já segue, agora explícitas)
  e `scripts/README.md` (papel de cada runtime: Node para pipeline CSS,
  Python para catálogo/release).
- WCAG 2.2.1 em snackbar/toast: o cronômetro de expiração pausa enquanto a
  entrada está sob hover ou foco e retoma do tempo restante (não do zero) ao
  sair. Os dois hosts (`SUISnackbarHost`/`SUIToastHost`) passaram a herdar de
  um motor único, `SUINotificationHostBase<TEntry>` (fila com teto, auto
  dismiss, teardown); `SUIToast` ganhou `OnPause`/`OnResume`. As interfaces
  públicas `ISUISnackbar`/`ISUIToast` não mudaram.

- `ThemeSwitch` (testes de navegador): helper que espera o catálogo estar sob o
  circuito interativo antes de agir. A vitrine é HTML estático pré-renderizado que
  o circuito `InteractiveServer` substitui ao conectar; um clique despachado
  antes dessa troca cai no toggle pré-renderizado sem handler e se perde, e a
  página permanece no tema claro — assim falhou o `Axe_MobileDark` só no WebKit
  (run 36931168454), com o mesmo código passando em Chromium/Firefox e no rerun.
  O Gallery agora publica `data-interactive` espelhando `RendererInfo.IsInteractive`
  (também presente no HTML pré-renderizado, como `"false"`), e os testes de
  acessibilidade, tema, baselines e ações com teclado esperam nele. Sem custo em
  runtime: é um atributo calculado a partir do próprio renderizador.
- Componente `SUIDateTime` (DataDisplay): `<span>` que formata `DateTime?` com
  `Format` (padrão `dd/MM/yyyy`, aceita qualquer string de formato do .NET),
  renderiza vazio quando `null` e aplica a classe `sui-datetime` por padrão.
  Cada token do texto formatado (a data, a hora, uma palavra literal) é
  envolto em `.sui-datetime__token` com `white-space: nowrap` sem
  `!important`: uma data ou uma hora nunca é quebrada ao meio, mas o espaço
  entre data e hora segue sendo um ponto de quebra válido (`07/09/2026` em
  cima, `14:30` embaixo), mesmo dentro de tabelas com `word-break: break-all`.
  Sobrescrevível via `Class` ou atributos extras.

- `ISUIToast`/`SUIToastService` + `SUIToastHost`: notificações assertivas
  transitórias (`role="alert"`) empilhadas no canto inferior direito, com
  variantes de tom (info/sucesso/aviso/erro), duração configurável, botão de
  ação opcional (`Add(message, severity, durationMs, actionLabel, onAction)`)
  e limite de 3 visíveis. Complementa o `ISUISnackbar` (polite, centralizado):
  erros que exigem atenção usam toast; confirmações comuns continuam no
  snackbar. Registrado em `AddSufficitUI`; renderize `<SUIToastHost />` no
  app shell junto aos demais hosts.
- Participação em formulário HTML simples: `Name` em `SUITextField`,
  `SUINumericField` e `SUISwitch` (este também com `FormValue`, como o
  `SUICheckbox`). `SUISelect` e `SUIAutocomplete` ganham `Name` e
  `ToFormValueFunc`: com `Name`, renderizam um `<input type="hidden">` com o
  valor escolhido em formato invariante (`1.5`, datas ISO), já que o gatilho
  do select é um botão e a caixa do autocomplete guarda texto de exibição.
- `SUITh.SortDirection` e `aria-sort` automático: um `SUITableSortLabel`
  dentro de um `SUITh` informa a direção ao cabeçalho, sem o consumidor
  repetir o valor.
- `SUITable.RowAriaLabelFunc`: nome acessível opcional por linha clicável.
- `SUISection` ganha ritmo vertical próprio: seções empilhadas agora se separam
  por `--sui-space-4` (16px) sem a página pedir margem. `Gap` (0–6) ajusta o
  valor por seção — `Gap="0"` remove o respiro — e `Style` permite declarações
  adicionais. Dentro de um `SUIStack` a margem é suprimida, já que o `gap` da
  pilha é quem manda, evitando espaçamento dobrado.
- `SUISection.Attached`: gruda a seção na anterior formando um bloco contínuo
  com divisões internas — sem respiro e com a emenda reta (cantos sem curva e
  uma única borda compartilhada). Continuam sendo seções distintas para
  tecnologia assistiva, cada uma com seu próprio cabeçalho.

### Removed (breaking)

- As 26 pontes `object`/`string` marcadas `[Obsolete]` foram removidas:
  `Color`, `IconColor`, `Variant`, `Size`, `IconSize`, `ButtonType`, `Edge`
  em `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUIChip`,
  `SUITimelineItem`, `SUIProgressLinear`, `SUISwitch`, `SUICheckbox`;
  `SUIAlert.Severity` e `SUIStatusBadge.Tone`. Use os parâmetros tipados
  (`ColorValue`, `VariantValue`, `SizeValue`, `ButtonTypeValue`, `EdgeValue`,
  `IconColorValue`, `IconSizeValue`, `ToneValue`). Padrões visuais inalterados.
  Última versão com as pontes: `2.26.911.2323`. Guia em
  `docs/components/api-migration.md`.
- `SUIItem`: `xs`, `sm`, `md`, `lg`, `xl` renomeados para `Xs`, `Sm`, `Md`,
  `Lg`, `Xl` (parâmetros Blazor são PascalCase). Rename duro, sem período de
  transição: o Razor casa atributos de componente sem distinguir maiúsculas,
  então o nome antigo não pode coexistir como obsoleto. Troca mecânica:
  `rg -l '<SUIItem\b' --glob '*.razor' | xargs sed -i -E 's/(<SUIItem\b[^>]*\s)(xs|sm|md|lg|xl)=/\1\u\2=/g'`
  (repetir até não haver ocorrência).
- `NavAccordionScope` renomeado para `SUINavAccordionScope` (tipo interno ao
  `SUINavGroup`; nenhum consumidor conhecido o referenciava).

### Changed

- Janela de quebra da próxima major: inventário registrado em
  [registro de tipografia](docs/activities/202612031508-typography-decisions.md) e travado por contrato
  (`BreakingWindowContractTests`) — as 21 pontes `UserAttributes`/`Attributes`
  da migração `SUIComponentBase` e as 2 sobrecargas legadas de severidade por
  string saem juntas apenas nessa janela; a família Material do `SUITypo`
  segue suportada e os defaults tipográficos internos (`SUIDrawer`,
  `SUIPagination`, `SUIStat`, `SUITableEmpty`) só migram lá, com recaptura de
  baselines visuais. Nenhuma ponte nova entra ou sai em silêncio.
- Rampa tipográfica (F3): decisão registrada em
  `docs/DESIGN-TYPOGRAPHY-RAMP.md`. Os seis papéis semânticos de `SUITypo`
  (`display`, `headline`, `title`, `body`, `label`, `mono`) são a direção para
  telas operacionais novas — tematizáveis por `SUITypography` — e a família
  Material (`h1`–`h6`, `body1/2`, …) segue suportada, sem `[Obsolete]`, até a
  janela de quebra da próxima major. Só documentação e contrato de teste
  (`TypographyRampContractTests`): nenhum membro, tamanho ou comportamento mudou.
- Migração final: `SUIDrawer` para `SUIComponentBase` (code-behind +
  interop JS de focus trap) — com ele, **todos os 72 componentes de
  `src/Components/` herdam da base única**; `SUIThemeProvider`
  (em `Themes/`, fora do escopo das famílias de componentes) permanece em
  `ComponentBase`.
- Migração da família Forms para `SUIComponentBase` (8 componentes:
  `SUIAutocomplete<TValue>`, `SUIChoiceCard<TValue>`, `SUIDateField`,
  `SUIFormGrid`, `SUINumericField<TValue>`, `SUISelectItem`, `SUISwitch`,
  `SUISwitchButton`): faltava apenas o `SUIDrawer`, concluído na entrada
  acima. `SUIAutocomplete`, `SUIDateField` e `SUINumericField`
  mantêm o dicionário legado `UserAttributes` como alias `[Obsolete]` com
  merge canônico no `OnParametersSet` existente (o destino do splat não muda:
  raiz/trigger/input, como antes); `SUIFormGrid` perde o
  `IReadOnlyDictionary` próprio em favor do dicionário da base; `SUISwitch`
  e `SUIChoiceCard` já eram canônicos e só perdem a duplicação;
  `SUISwitchButton` repassa `Class`/`Style`/splat ao `SUIButton` interno;
  `SUISelectItem` (lógico) herda por consistência.

- Migração da família Overlays para `SUIComponentBase` (5 componentes:
  `SUIConfirmDialog`, `SUIDecisionDialog`, `SUIDialogHost`, `SUIPopover`,
  `SUITooltip`): `SUIDialogHost` ganha `Class`/`Style`/splat no overlay raiz
  (`.sui-dialog-overlay`) que antes não tinha; `SUIConfirmDialog` e
  `SUIDecisionDialog` são conteúdo renderizado dentro do host (sem raiz
  próprio) e herdam a base pela consistência da família. `SUIPopover` e
  `SUITooltip` mantêm o dicionário legado `UserAttributes` como alias
  `[Obsolete]` com merge canônico (canônico vence em colisões).

- Migração da família Navigation para `SUIComponentBase` (8 componentes:
  `SUIFilterScope`, `SUIFilterTree`, `SUINavGroup`, `SUINavLink`,
  `SUISlidingTabPanel`, `SUISlidingTabs`, `SUITabPanel`, `SUITabs`):
  `SUITabs`/`SUISlidingTabs` aplicam `Style` no raiz (não publicavam) e os
  painéis (`SUITabPanel`/`SUISlidingTabPanel`) herdam `Class` da base — o
  valor continua sendo lido pelo componente pai ao montar o painel ativo.
  `SUINavGroup` (code-behind) e `SUINavLink` mantêm o dicionário legado
  `UserAttributes` como alias `[Obsolete]` com merge canônico; o grupo em
  rail mode ganha `Style`/splat no raiz (`.sui-rail-group`).
  `scripts/generate-catalog.py` passou a seguir também a herança declarada
  em code-behind (`partial class … : SUIComponentBase`).

- Migração da família Feedback para `SUIComponentBase` (11 componentes:
  `SUIAlert`, `SUIEmptyState`, `SUIPendingChangesBar`, `SUIProgressCircular`,
  `SUIProgressLinear`, `SUISkeletonLoader`, `SUISnackbarHost`,
  `SUIStatusBadge`, `SUIStatusBanner`, `SUIToast`, `SUIToastHost`): além do
  padrão das levas anteriores, `SUINotificationHostBase` (motor único dos
  hosts) passa a herdar de `SUIComponentBase`, então os dois hosts ganham
  `Class`/`Style`/splat no raiz que antes não tinham. `SUIToast` e
  `SUIStatusBanner` mantêm o dicionário legado `UserAttributes` como alias
  `[Obsolete]` com merge canônico; `SUISkeletonLoader` ganha `Style`/splat e
  `SUIStatusBadge` passa a aceitar `Class` (via `EffectiveClass`).
  `scripts/generate-catalog.py` agora segue a herança
  `@inherits SUINotificationHostBase<...>` ao coletar parâmetros herdados.

- Migração da família DataDisplay para `SUIComponentBase` (14 componentes:
  `SUIAvatar`, `SUIChip`, `SUIDateTime`, `SUIIcon`, `SUIList`, `SUIListItem`,
  `SUITable`, `SUITableEmpty`, `SUITableSortLabel`, `SUITd`, `SUIText`,
  `SUITh`, `SUITimeline`, `SUITimelineItem`): `Class`/`Style`/`AdditionalAttributes`
  vêm da base e `Style` agora aplica no elemento raiz de todos (antes só
  `SUIAvatar` publicava `Style`; no resto chegava pelo catch-all ou nem
  chegava). `SUIListItem` e `SUITableEmpty` passam a splattar atributos não
  modelados no raiz (antes um `id=` crashava em runtime); `SUITableEmpty`
  adota `EffectiveClass` no lugar da concatenação manual; `SUIIcon` combina
  o legado `CssClass` com o novo `Class` da base no `svg`. `SUITd`/`SUITh`
  mantêm o dicionário legado `UserAttributes` como alias `[Obsolete]` com
  merge na forma canônica (canônico vence em colisões).

- Migração da família Actions para `SUIComponentBase` (4 componentes:
  `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUICopyToClipboard`):
  `Class`/`Style`/`AdditionalAttributes` vêm da base e o splat canônico
  substitui o `UserAttributes` legado. `SUIButton`, `SUIIconButton` e
  `SUILoadingButton` publicam `UserAttributes` como alias `[Obsolete]` com
  merge na forma canônica (canônico vence em colisões) durante a janela de
  migração; `SUICopyToClipboard` já usava os nomes canônicos e só perdeu a
  duplicação de parâmetros.

- Migração do lote Layout para `SUIComponentBase` (13 componentes: `SUIAppBar`,
  `SUICard` + Header/Content/Actions, `SUIContainer`, `SUIDivider`, `SUIGrid`,
  `SUIItem`, `SUILayout`, `SUIPageHeader`, `SUISpacer`, `SUIStack`): `Class`,
  `Style` e `AdditionalAttributes` vêm da base e todos agora splattam atributos
  no elemento raiz (antes `SUIAppBar`, `SUIStack`, `SUIGrid`, `SUILayout` e
  `SUIDivider` descartavam atributos não modelados). A família Card mantém o
  dicionário legado `Attributes` como alias `[Obsolete]` com merge na forma
  canônica durante a janela de migração (canônico vence em colisões).

- `ISUISnackbar`/`ISUIToast`: sobrecarga tipada `Add(message, SUITone tone, …)`
  como caminho preferido; `Neutral` é renderizado como `info` (as superfícies
  de feedback não definem variante neutra em CSS). A versão `string severity`
  continua compilando como ponte `[Obsolete]` (normaliza `"error"`→`"danger"`,
  desconhecidos/vazios→`"info"`) e será removida numa futura major. A
  normalização agora vive uma única vez em `SUIToneNormalizer` interno,
  compartilhado pelos dois serviços — antes duplicada em
  `SUISnackbarService.cs` e `SUIToastService.cs`.
- `SUIAlert`: `OnClose` substitui `CloseIconClicked`. O nome antigo foi
  publicado como encaminhador obsoleto em `2.26.911.2356` e removido na
  release seguinte, depois que todos os consumidores conhecidos migraram.
- `SUITable` com `OnRowClick`: linhas deixam de ser `tr[role=button]`
  (papel inválido para linha de tabela) e a tabela vira `role="grid"` com
  foco por linha. Só uma linha fica na ordem do Tab; setas, Home e End
  movem entre linhas; Enter/Espaço ativam. Teclas pressionadas num controle
  dentro da linha não ativam mais a linha, e Espaço não rola a página.
  Testes que procuravam `tr[role=button]` precisam procurar
  `table[role=grid] tbody tr`.
- `SUILink`: `rel="noopener noreferrer"` por padrão quando `Target` abre
  outra aba e `Rel` não foi informado, como já faziam `SUIButton` e
  `SUIIconButton`.
- `SUICopyToClipboard`: em página HTTP sem `document.execCommand`, o erro
  agora diz que a cópia exige HTTPS em vez de uma mensagem opaca.
- `SUIIconButton.Title`: contrato do nome acessível documentado no
  parâmetro (obrigatório para botão só com ícone, via `Title`,
  `aria-label`/`aria-labelledby` ou texto visível).

### Packaging

- Teto de transferência de CSS do catálogo (`PerformanceBudgetBrowserTests`)
  elevado para 113 KiB: medido 111.900 B no Chromium do CI após o
  `SUIExpansionPanel` (CSS isolado + página de catálogo) — medido × 1,03
  arredondado para cima, mesma regra dos demais tetos; data e motivo no
  próprio teste.
- `src/CompatibilitySuppressions.xml`: supressão deliberada de CP0002 para
  `SUIFormGrid.AdditionalAttributes` (getter mudou de
  `IReadOnlyDictionary<string, object?>?` para o `Dictionary` da base na
  migração de família) — janela de migração, mesma prática das quebras
  anteriores registradas no arquivo.


- Pacote inclui `Sufficit.Blazor.UI.xml` (IntelliSense), publica símbolos `.snupkg` com Source Link (`PublishRepositoryUrl`, `EmbedUntrackedSources`) e deixa de usar `PackageIconUrl`, obsoleto. Todos os 320 membros públicos que faltavam receberam `<summary>` (tokens de tema com o `--sui-*` que alimentam, enums com o efeito real, parâmetros com padrões e ARIA); `CS1591` passa a valer com warnings como erro. `SUIDateField.Calendar.cs` e `SUINavGroup.Rail.cs` nascem de divisões mecânicas para respeitar o teto de 450 linhas.
- Mensagens `[Obsolete]` das pontes não prometem mais "v2.0.0": apontam para `docs/PLAN-API-CLEANUP.md` (antigo `PLAN-SUI-V2.md`).
- Budgets de assets seguem a regra "medido × 1,03, arredondado para 256 B": JS Brotli 9,75 KiB, CSS isolation 27,75 KiB, gzip do bundle 10,25 KiB, transferência de CSS no catálogo 98 KiB; valores medidos registrados ao lado de cada teto.
- ASP.NET Core Components `10.0.12`; `Microsoft.NET.Test.Sdk` unificado em `17.14.1`.

- Linha de versão movida para o major 2: Debug `2.99.0.0`, Release/Packing
  `2.yy.MMdd.HHmm` UTC. As SemVer `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1` e `2.2.1`
  foram publicadas por engano, o NuGet.org não as apaga e `dotnet restore`
  resolve versões não listadas em ranges flutuantes; `1.yy` nunca venceria.
  Consumidores devem referenciar `Version="2.*"`. Tags Git das versões legadas
  removidas.
- Restaurado o padrão de versão do Sufficit.Identity.Core: Debug `1.99.0.0`,
  Release/Packing `1.yy.MMdd.HHmm` UTC; pacote, assembly e arquivo usam a mesma versão.
- CI rejeita SemVer legado e datas inválidas; limpeza NuGet limitada às cinco
  versões com numeração incorreta, preservando restores por versão exata.

### Added

- `SUISlidingTabs` + `SUISlidingTabPanel`: navegação por abas com trilha pill e indicador deslizante (bezier de overshoot), ícones por aba com "pop" no estado ativo, painel com entrada fade/slide, `ColorValue`, `FullWidth`, `Center`, `IconOnly`, aba `Disabled` e o mesmo contrato de teclado/acessibilidade do `SUITabs`. Ícones colapsam em telas estreitas/toque; `prefers-reduced-motion` desliga as animações. Tetos de asset ajustados com justificativa (CSS isolado e módulo JS).
- `SUIThemeProvider.Nonce`: copiado para o `<style>` inline que publica os tokens, para hosts com `Content-Security-Policy: style-src` estrita. Sem o parâmetro nada muda.
- Testes de contrato de render (bUnit) para os 22 componentes que não tinham nenhum, e `ReadmeCatalogTests`, que mantém a tabela de famílias do README igual a `src/Components`.
- `docs/components` passa a mencionar os 16 componentes que faltavam (CopyToClipboard, Avatar, TableSortLabel, TableEmpty, Td, ProgressCircular, SkeletonLoader, PendingChangesBar, ProgressSteps, CardActions, ConfirmDialog, DecisionDialog, SnackbarHost, FilterTree, FilterScope, TabPanel).

- Botões: variante `Soft` com superfície tonal, peso mais leve e raio do tema; disponível em SUIButton, SUILoadingButton e SUIIconButton. Filled/Outlined/Text mantêm seus valores e padrões.

### Fixed

- `prefers-reduced-motion`: a política centralizada agora aplica
  `transition: none`/`animation: none` (não `duration: .01ms`). Uma transição
  de ~0 ms ainda devolve o valor pré-mudança dentro do mesmo frame sob
  emulação, o que igualava hover e pressed nos botões (contrato
  `Button*` da vitrine) e mantinha o `animation-name` do spinner visível ao
  teste de motion; nenhum script SUI escuta `transitionend`/`animationend`,
  então `none` é seguro. A exceção do spinner pending voltou por shorthand
  (`animation: sui-btn-pending-spin 2.4s linear infinite !important`),
  especificidade igual e fonte posterior ao bloqueio universal.
- `CompatibilitySuppressions.xml` (pack): registra as quebras deliberadas
  desta onda frente ao pacote publicado (`T`→`TValue`/`TItem`, sobrecarga
  tipada `Add(message, SUITone, …)`), permitindo que o gate de
  `dotnet pack` volte a fechar verde sem esconder quebras acidentais.

- `SUITable` interativa registrou o módulo de teclado duas vezes quando o
  primeiro render interativo do circuito chegava enquanto o `import` do módulo
  ainda estava em curso: o guard antigo (`_module is not null`) só fechava
  depois do primeiro `await`, então duas `initialize` concorrentes penduravam
  dois listeners de `keydown` e um único Enter ativava a linha duas vezes —
  dois snackbars idênticos e `strict mode violation` no
  `Table_UsesScopedHeadersFullEmptyColspanAndGridRows` (WebKit). O guard agora
  é um flag `bool` virado antes do primeiro `await`, portanto o Enter ativa a
  linha exatamente uma vez. Latente desde o primeiro dia do componente; só
  virou determinístico quando o sinal `data-interactive` fez os testes
  pararem de perder a primeira interação.
- Vitrine publicada travada na versão anterior: `ShowcaseBrowserTests` esperava um número fixo de componentes (68) e bloqueou o deploy do Pages ao adicionar o 69º/70º. A suíte agora deriva as páginas esperadas do próprio `catalog.json` (copiado junto à suíte), então adicionar componente nunca exige editar contagem; o runbook da vitrine documenta a regra de que todo componente novo precisa estar na página gerada.
- SUINavGroup e SUINavLink: `aria-disabled` era ligado a um `bool` e saía como `aria-disabled=""`; agora emite `"true"` quando desabilitado e omite o atributo caso contrário (tecnologia assistiva ignora o token vazio).

- SUIAutocomplete: o adorno (ícone de busca/loading) usa `display: flex`, para a caixa deslocada por `translateY(-50%)` ter a altura do glifo e não da linha de texto; o ícone fica centralizado no campo.

- Select e Autocomplete registram o estado enviado ao JavaScript antes de aguardar
  o retorno, evitando que chamadas concorrentes suprimam a rolagem da seleção
  por teclado ou reabram a lista (regressão reproduzida no WebKit).

- IconButton playground no longer offers a misleading “Show icon” toggle; its Add icon, accessible title and copied configuration stay consistent. The toggle remains available for text buttons.

- SUISwitch: o trilho desligado usa `--sui-color-secondary` em vez de `--sui-surface-3`, garantindo contraste mínimo de 3:1 contra a superfície nos dois temas (WCAG 1.4.11); antes o controle quase desaparecia em fundos claros. (#20)

- SUITextField helper text is slightly smaller and sits closer to its input, using component-scoped CSS and the existing caption/spacing tokens.

- Button showcase restores the Sufficit orange and automatically spaces action groups with nested stacks. Filled buttons retain the brand color with a subtle gradient; contrast is checked at both endpoints.

- Large nos botões mantém a tipografia de Medium; SUIButton usa ícone compacto por padrão, independente do alvo, respeitando IconSizeValue explícito. IconButton limita seu glifo a 1,5em.
- Filled mantém o fundo sólido com peso menor, cantos equilibrados, sombra curta e transições de estado mais discretas. O âmbar de ação da vitrine ficou menos saturado; Soft continua como alternativa.

- Alinhamento: removido o deslocamento vertical artificial dos ícones iniciais/finais dos botões. A vitrine permite comparar Suave e Preenchida e copiar a configuração.
- SUIButton respeita o alinhamento do conteúdo definido por Style e permite quebra de texto longo sem depender de seletores internos no consumidor.

- Limpeza por teclado devolve foco em TextField/Autocomplete; erros de checkbox
  referenciam o input e campos inválidos não apontam para mensagens inexistentes.
- Select e Autocomplete revelam a opção ativa sem rolar a página; Tab sai do menu.
  Autocomplete usa a camada de popover, preserva Enter do formulário durante seleção
  e cancela busca quando desabilitado.
- LoadingButton conserva largura com ícones, informa `aria-busy` e respeita Href.
  Botões acomodam texto longo; ícones herdam o contraste do texto por padrão.
- Botões semânticos usam os tokens de contraste de cada cor, inclusive em temas próprios.

- Tamanhos de botões e ícones agora reconhecem as classes `small`/`medium`/`large`
  emitidas pelos componentes; botões de ícone preservam a altura escolhida e o formato quadrado.
- `SUIChip` implementa o tamanho grande oferecido no playground; medidas são
  verificadas em navegador, com alvos mínimos de toque preservados.


### Added

- `SUIFormGrid.MinColumnWidth` (14rem): adaptação à largura do painel quando
  `StackOnMobile=true`; `false` preserva colunas fixas. Exemplos de interação
  copiáveis na vitrine cobrem painel estreito, listas longas e ações com loading.

- `SUISwitch.HelperText`, `Id`, `ErrorText` e `Invalid`: ajuda e erros associados ao checkbox, preservando nome acessível, binding e aparência sem ajuda.

- `SUITabs.Vertical` com teclado por orientação e seleção horizontal sempre visível.
- `SUIColorContrast` para verificar pares de cores opacas.
- Playground de quatro componentes, composição operacional completa, editor avançado
  com comparação isolada de temas e medição reproduzível do carregamento WASM.

- Vitrine estática Blazor WebAssembly com 68 componentes reais, busca,
  exemplos copiáveis verificados por compilação, API por componente, padrões
  compostos e publicação GitHub Pages por Actions.
- Temas claro/escuro/sistema, presets, densidade, persistência e exportação C#
  na vitrine; presets públicos `SUITheme.Light`/`Dark` e contrastes semânticos.
- Integração opcional dos campos com `EditContext` via expressão de valor,
  validação/parsing e notificação de alterações, preservando a herança atual.
- `SUIAutocomplete.SearchFuncAsync` com `CancellationToken` e `SUITable.RowKey`.

### Changed

- Drawer compacto fechado inerte, foco visível em switches e contraste secundário escuro.
- Exportações copiadas refletem o código exibido; validação e alterações pendentes
  da vitrine acompanham o estado real. Documentação mostra a versão compilada.

- Exemplos extraídos para RCL compartilhada pelos hosts Server e WebAssembly.
- CSS compartilhado dividido por responsabilidade; build também sincroniza
  arquivos de compatibilidade. Budgets existentes preservados.
- Baseline de API atualizado sem remover assinaturas existentes; referências
  visuais atualizadas para a composição corrigida do layout no catálogo Server.

- Ícones `SUIIcons.Shield`, `SUIIcons.Bolt` e `SUIIcons.Devices`, no mesmo
  traço leve dos ícones de ação, com amostra no grupo de navegação do catálogo.

### Fixed

- Seletores de tema, paleta e densidade da vitrine usam `SUISelect`, com menu
  estilizado e navegação por teclado; opção selecionada mantém contraste no escuro.
- `SUISelect` ignora fechamento por blur antigo quando o foco já voltou ao
  controle, preservando o menu ao reabrir rapidamente.

- CodeQL init/analyze alinhados na versão 4.37.9 e agrupados no Dependabot
  para evitar atualizações parciais incompatíveis.

- `SUIStack` aplica `Style` e espaçamento zero; o exemplo de layout posiciona
  appbar, drawer e conteúdo em seus eixos corretos.
- `SUINumericField` omite limites não fornecidos e reporta parsing inválido ao
  formulário. Callback de texto não tem exceções mascaradas como erro de parsing.
- Snackbar usa o dispatcher do Blazor, limita mensagens visíveis e cancela
  expirações no descarte; cores semânticas preservam contraste no escuro.
- Tabela materializa a sequência uma vez por atualização dos parâmetros;
  autocomplete cancela a busca anterior e ignora resultados obsoletos.

- `SUIThemeProvider` publica os tokens também em `.sui-root[data-sui-theme]`.
  Antes, em modo escuro, o fallback das fundações em `[data-sui-theme="dark"]`
  vencia a palette do consumidor dentro do wrapper e todo tema escuro vestia o
  âmbar padrão; a cópia em `:root` continua servindo os portais no body.

## [2.2.1] — 2026-08-30

### Changed

- O orçamento de transferência CSS do catálogo passa a 92 KiB após medição
  Chromium de 89,3 KiB, acomodando os estados responsivos do drawer e dos
  choice cards com menos de 3 KiB de margem explícita.

## [2.2.0] — 2026-08-30

### Added

- `SUIDrawer` responsivo com breakpoint configurável, modo compacto em tela
  cheia, botão de fechamento, backdrop, fechamento após navegação, safe areas,
  controle de foco e atributos ARIA de diálogo.
- Testes unitários e de navegador para o drawer responsivo e para conteúdo
  textual no slot final de `SUIChoiceCard`.

### Fixed

- `SUIChoiceCard` diferencia o indicador circular de resumos textuais: no
  desktop o resumo recebe uma trilha dimensionada pelo conteúdo e, no mobile,
  ocupa uma linha própria sem comprimir título ou descrição.
- `SUINavLink` preserva navegação quando também possui callback, dispara o
  callback antes da navegação e renderiza links desabilitados sem destino
  interativo.
- O bundle compartilhado inclui os estados responsivos do drawer, bloqueio de
  rolagem, backdrop e tratamento de movimento reduzido.

## [2.0.0] — 2026-08-27

Primeira release da linha `net10.0`-only (o pacote exige tag v2+). Inclui
tudo acumulado em main: política global de quebra de texto, ícones
financeiros e header refinado, suites de acessibilidade/visual/performance
com baselines em CI, e a correção do build do catálogo de amostras.

### Fixed

- Política global de quebra de texto: `overflow-wrap: anywhere` em `:root`
  nas foundations — tokens indivisíveis (ids, URLs, JSON) nunca mais
  transbordam cards nem forçam trilhas de grid/flex além do contêiner;
  herda para toda superfície consumidora. Orçamento brotli do bundle
  elevado 8000→8100 para acomodar a regra.
- Catálogo de amostras volta a compilar sob `-warnaserror` (o build de
  main estava vermelho desde 25e5424): `SUITableSortLabel` requer `T`
  explícito quando nenhum parâmetro tipado é passado.

### Added

- Plano da próxima etapa de engenharia da SUI.
- Primitive responsiva `SUIFormGrid` e contratos de alinhamento.
- Visual regression light/dark, matriz de browsers e forced-colors.
- Smoke executável do pacote sob raiz e `PathBase`.
- Política de versionamento/TFMs e plano explícito da v2.
- Guarda automatizada contra dependência de biblioteca visual de terceiros
  (pacote, assembly, código, classes CSS e custom properties).
- Testes de convenção (prefixo `SUI`, namespaces, parâmetros, arquivos
  colocalizados), de tamanho de arquivo com débito congelado e de contrato de
  estilo (`!important`, z-index tokenizado, foco visível, OKLCH).
- Budgets de payload em bytes brutos, gzip e Brotli para o bundle CSS e os
  módulos JS.
- Suíte de acessibilidade em viewport mobile, dark, reduced-motion, espaçamento
  de texto (WCAG 1.4.12), ordem de tabulação, foco visível, landmarks e
  hierarquia de headings.
- Budgets de runtime no navegador (requests, DOM, bytes transferidos, LCP, CLS,
  estabilidade ao abrir overlays) e gate de Lighthouse no CI com
  `eng/lighthouse-budget.json` e `scripts/check-lighthouse.mjs`.

### Changed

- A linha de desenvolvimento passa a suportar somente `net10.0`; o próximo
  pacote deve ser publicado como v2 por remover o asset `lib/net9.0`.
- O stylesheet deixa de ler custom properties de biblioteca visual de terceiros:
  os componentes resolvem exclusivamente tokens `--sui-*`. Consumidores que
  dependiam do fallback precisam fornecer o tema via `SUIThemeProvider`.

- Builds locais usam a versão não publicável `0.0.0-local`.
- O pipeline de release passa a publicar apenas tags SemVer depois de todos os
  gates obrigatórios.
- O entrypoint CSS passa a ser um bundle único e minificado, sem `@import` em
  runtime.
- `SUIChoiceCard` passa a reservar colunas somente para conteúdo opcional
  realmente renderizado, mantém título/descrição legíveis e alinha o indicador
  de seleção ao início do conteúdo detalhado.
- O catálogo adota ritmo vertical consistente entre cabeçalhos, descrições e
  grupos de conteúdo em desktop e mobile.
- A palette separa o acento primário da superfície opcional de ações
  preenchidas; temas existentes mantêm o comportamento por fallback, enquanto
  o catálogo âmbar usa ember profundo e texto branco quente nos botões.

## Histórico anterior

As versões `1.26.*` anteriores à adoção deste changelog usavam versionamento
temporal. As evidências da última versão local validada permanecem em
`docs/CONSUMER-ROLLOUT.md`.

# Sufficit.Blazor.UI documentation

Use the [repository README](../README.md#instalação) to install the package, register
services, and load the stylesheets. Use the [component reference](components/README.md)
for the API and the examples in each component family.

<a id="uso"></a>

## Use SUI in an application

| Task | Guide |
| --- | --- |
| Choose a supported render mode or configure prerendering | [Render modes](USAGE-RENDER-MODES.md) |
| Build a list, editor, or record management workflow | [Record management](USAGE-RECORD-MANAGEMENT.md) |
| Configure a responsive dialog | [Responsive dialogs](USAGE-RESPONSIVE-DIALOGS.md) |
| Configure mouse wheel, keyboard, or buttons for numeric fields | [Numeric fields](numeric-wheel.md) |
| Choose animation defaults and respect reduced motion | [Animations](ANIMATIONS.md) |
| Migrate to typed component parameters | [API migration](components/api-migration.md) |
| Adopt the package or recover a consumer rollout | [Consumer rollout and rollback](CONSUMER-ROLLOUT.md) |
| Integrate SUI controls into Genius | [Genius integration](GENIUS-CONTROL-INTEGRATION.md) |

<a id="runbooks"></a>
<a id="arquitetura"></a>

## Maintain the library

- [Composition, inheritance, and extension points](ARCHITECTURE-COMPONENT-EXTENSIBILITY.md)
- [Versioning, compatibility, target frameworks, and the public API baseline](ARCHITECTURE-VERSIONING-AND-TFM.md)
- [Package release runbook](RUNBOOK-RELEASE.md). UTC tags, validation gates, publication, and recovery.
- [Showcase runbook](RUNBOOK-SHOWCASE-PAGES.md). Local execution, executable examples, root and subpath validation, GitHub Pages, and recovery.
- [Showcase guide](USAGE-SHOWCASE-WORKSPACE.md). Compositions, themes, and WebAssembly loading measurements.
- [Visual regression baselines](baselines/catalog/). Catalog screenshots used in browser tests.

## Design

- [Design system](../DESIGN.md)
- [Visual hierarchy](DESIGN-VISUAL-HIERARCHY.md). Reading order, perceptible scale, and placement of action consequences.
- [Typography ramp](DESIGN-TYPOGRAPHY-RAMP.md). Semantic roles for new operational screens, Material compatibility, and the mapping between the two scales.
- [Linear-inspired theme](THEME-LINEAR-INSPIRED.md). Visual contract, usage, and the Genius example.
- [Frontend review](FRONTEND-REVIEW.md). Compatibility, asset costs, and checks for spacing and alignment.

<a id="avaliações"></a>

## Evaluations

- [Evaluation procedure](EVALUATION-PROMPT.md)
- [Independent evaluation, 2026-12-02](evaluations/EVALUATION-2026-12-02-gpt-6-codex.md). Score of 7.7/10 at the evaluated revision.
- [Blazor competitors, 2026-12-02](evaluations/EVALUATION-2026-12-02-BLAZOR-COMPETITORS.md). Server table contracts and library profiles.
- [Independent evaluation, 2026-12-01](evaluations/EVALUATION-2026-12-01-claude-fable-5-2.md). Score of 6.9/10, with 11 open-source libraries, four commercial suites, and [five technical appendices](evaluations/2026-12-01-appendices/).
- [Genius evaluation, 2026-10-04](evaluations/EVALUATION-2026-10-04-sufficit-ai-genius.md)
- [Independent evaluation, 2026-09-19](evaluations/EVALUATION-2026-09-19-claude-fable-5-1.md). Score of 5.4/10.
- [Library review, 2026-09-11](EVALUATION-LIBRARY-REVIEW-20260911.md). Scores by area, legacy SemVer precedence, worktrees, budget headroom, documentation and bUnit coverage, and the P0–P4 roadmap.
- [Catalog and theme analysis, 2026-09-07](ANALISE-CATALOGO-TEMAS-20260907.md)

<a id="padrões-rfc"></a>

## Standards

The 2026-09-19 review documents code evidence, gaps, and the reasons for omitting individual standards. See the [review procedure](rfc/AGENTS.md).

- [WCAG 2.2 and WAI-ARIA](rfc/w3c-wcag22-wai-aria-component-accessibility.md)
- [HTML forms and Popover](rfc/whatwg-html-forms-and-popover.md)
- [Clipboard APIs](rfc/whatwg-clipboard-apis.md)
- [Content Security Policy Level 3](rfc/w3c-csp3-nonce-theme-provider.md)
- [RFC 2397 and RFC 3986 URI handling](rfc/rfc-2397-3986-uri-and-data-url-handling.md)
- [RFC 3339 date field values](rfc/rfc-3339-date-field-form-value.md)
- [RFC 9562 identifiers](rfc/rfc-9562-guid-identifiers.md)

<a id="trabalho-concluído-activities"></a>

## Work history

- [All activity records](activities/), ordered by date.
- [December evaluation backlog closure](activities/202612040401-post-evaluation-backlog.md)
- [Consumer adoption across Blazor, Identity, Genius, and Cloud Mobile](activities/202612040352-consumer-migration.md)

<a id="convenção-de-nomes"></a>

## Documentation conventions

Use `README.md` for an index and `TYPE-SUBJECT.md` for new topical documents.
Use uppercase kebab-case for the subject. Archive completed work in
`activities/YYYYMMDDHHmm-description.md`. Update links when archiving a plan.

| Prefix | Purpose |
| --- | --- |
| `ARCHITECTURE-` | Durable boundaries, ownership, and engineering decisions |
| `DESIGN-` | Product intent, interaction, and visual system rules |
| `PLAN-` | Active work with explicit completion criteria |
| `RUNBOOK-` | Ordered operating procedures, validation, and rollback |
| `USAGE-` | Configuration and examples for consumers |
| `EVALUATION-` | Evaluation instructions or a dated assessment |
| `INVESTIGATION-` | Scoped evidence, diagnosis, and conclusions |

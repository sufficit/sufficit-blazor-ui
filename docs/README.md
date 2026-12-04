# Sufficit.Blazor.UI documentation

Use the [repository README](../README.md#installation) to install the package, register
services, and load the stylesheets. Use the [component reference](components/README.md)
for the API and the examples in each component family.

<a id="uso"></a>

## Use SUI in an application

| Task | Guide |
| --- | --- |
| Choose a supported render mode or configure prerendering | [Render modes](USAGE-RENDERING-RENDER-MODES.md) |
| Build a list, editor, or record management workflow | [Record management](USAGE-WORKFLOWS-RECORD-MANAGEMENT.md) |
| Configure a responsive dialog | [Responsive dialogs](USAGE-OVERLAYS-RESPONSIVE-DIALOGS.md) |
| Configure mouse wheel, keyboard, or buttons for numeric fields | [Numeric fields](USAGE-FORMS-NUMERIC-WHEEL.md) |
| Choose animation defaults and respect reduced motion | [Animations](USAGE-MOTION-ANIMATIONS.md) |
| Migrate to typed component parameters | [API migration](components/REFERENCE-MIGRATION-TYPED-API.md) |
| Adopt the package or recover a consumer rollout | [Consumer rollout and rollback](RUNBOOK-CONSUMERS-ROLLOUT.md) |
| Integrate SUI controls into Genius | [Genius integration](USAGE-CONSUMERS-GENIUS-CONTROLS.md) |

<a id="runbooks"></a>
<a id="arquitetura"></a>

## Maintain the library

- [Composition, inheritance, and extension points](ARCHITECTURE-COMPONENTS-EXTENSIBILITY.md)
- [Versioning, compatibility, target frameworks, and the public API baseline](ARCHITECTURE-RELEASE-VERSIONING-AND-TFM.md)
- [Package release runbook](RUNBOOK-RELEASE-PACKAGE-PUBLICATION.md). UTC tags, validation gates, publication, and recovery.
- [Showcase runbook](RUNBOOK-SHOWCASE-GITHUB-PAGES.md). Local execution, executable examples, root and subpath validation, GitHub Pages, and recovery.
- [Showcase guide](USAGE-SHOWCASE-WORKSPACE.md). Compositions, themes, and WebAssembly loading measurements.
- [Visual regression baselines](baselines/catalog/). Catalog screenshots used in browser tests.

## Design

- [Design system](../DESIGN.md)
- [Visual hierarchy](DESIGN-LAYOUT-VISUAL-HIERARCHY.md). Reading order, perceptible scale, and placement of action consequences.
- [Typography ramp](DESIGN-TYPOGRAPHY-RAMP.md). Semantic roles for new operational screens, Material compatibility, and the mapping between the two scales.
- [Linear-inspired theme](DESIGN-THEMES-LINEAR-INSPIRED.md). Visual contract, usage, and the Genius example.
- [Frontend review](EVALUATION-FRONTEND-COMPATIBILITY-AND-LAYOUT.md). Compatibility, asset costs, and checks for spacing and alignment.

<a id="avaliações"></a>

## Evaluations

- [Evaluation procedure](EVALUATION-LIBRARY-PROMPT.md)
- [Independent evaluation, 2026-12-02](evaluations/EVALUATION-LIBRARY-2026-12-02-GPT-6-CODEX.md). Score of 7.7/10 at the evaluated revision.
- [Blazor competitors, 2026-12-02](evaluations/EVALUATION-MARKET-2026-12-02-BLAZOR-COMPETITORS.md). Server table contracts and library profiles.
- [Independent evaluation, 2026-12-01](evaluations/EVALUATION-LIBRARY-2026-12-01-CLAUDE-FABLE-5-2.md). Score of 6.9/10, with 11 open-source libraries, four commercial suites, and [five technical appendices](evaluations/2026-12-01-appendices/).
- [Genius evaluation, 2026-10-04](evaluations/EVALUATION-CONSUMERS-2026-10-04-GENIUS.md)
- [Independent evaluation, 2026-09-19](evaluations/EVALUATION-LIBRARY-2026-09-19-CLAUDE-FABLE-5-1.md). Score of 5.4/10.
- [Library review, 2026-09-11](EVALUATION-LIBRARY-REVIEW-20260911.md). Scores by area, legacy SemVer precedence, worktrees, budget headroom, documentation and bUnit coverage, and the P0–P4 roadmap.
- [Catalog and theme analysis, 2026-09-07](EVALUATION-SHOWCASE-CATALOG-AND-THEMES-20260907.md)

<a id="padrões-rfc"></a>

## Standards

The 2026-09-19 review documents code evidence, gaps, and the reasons for omitting individual standards. See the [review procedure](rfc/AGENTS.md).

- [WCAG 2.2 and WAI-ARIA](rfc/REFERENCE-ACCESSIBILITY-WCAG22-WAI-ARIA.md)
- [HTML forms and Popover](rfc/REFERENCE-WEB-HTML-FORMS-AND-POPOVER.md)
- [Clipboard APIs](rfc/REFERENCE-WEB-CLIPBOARD-APIS.md)
- [Content Security Policy Level 3](rfc/REFERENCE-SECURITY-CSP3-THEME-NONCE.md)
- [RFC 2397 and RFC 3986 URI handling](rfc/REFERENCE-WEB-URI-AND-DATA-URL-RFC2397-RFC3986.md)
- [RFC 3339 date field values](rfc/REFERENCE-FORMS-DATE-FIELD-VALUES-RFC3339.md)
- [RFC 9562 identifiers](rfc/REFERENCE-IDENTIFIERS-GUID-RFC9562.md)

<a id="trabalho-concluído-activities"></a>

## Work history

- [All activity records](activities/), ordered by date.
- [December evaluation backlog closure](activities/202612040401-ACTIVITY-EVALUATION-POST-EVALUATION-BACKLOG.md)
- [Consumer adoption across Blazor, Identity, Genius, and Cloud Mobile](activities/202612040352-ACTIVITY-CONSUMERS-CONSUMER-MIGRATION.md)

<a id="convenção-de-nomes"></a>

## Documentation conventions

Use `README.md` for an index and `TYPE-FAMILY-SUBJECT.md` for new topical documents.
Write documentation in English. Keep identifiers, paths, commands, exact UI
labels, and quoted evidence in their original form. Use uppercase kebab-case
for topical filenames. The family names the area and the subject names the
specific contract or procedure.

Archive completed work in
`activities/YYYYMMDDHHmm-ACTIVITY-FAMILY-SUBJECT.md`. Historical records dated
only to the day retain their date-only prefixes. Keep standard entry points
such as `README.md`, `AGENTS.md`, and `SKILL.md` at their expected paths.
Update inbound links when archiving a plan or renaming a document. Use the
canonical filename in links from other repositories.

| Prefix | Purpose |
| --- | --- |
| `ARCHITECTURE-` | Durable boundaries, ownership, and engineering decisions |
| `DESIGN-` | Product intent, interaction, and visual system rules |
| `PLAN-` | Active work with explicit completion criteria |
| `RUNBOOK-` | Ordered operating procedures, validation, and rollback |
| `USAGE-` | Configuration and examples for consumers |
| `EVALUATION-` | Evaluation instructions or a dated assessment |
| `INVESTIGATION-` | Scoped evidence, diagnosis, and conclusions |
| `REFERENCE-` | API contracts, component families, and standards |
| `APPENDIX-` | Detailed evidence accompanying an evaluation |

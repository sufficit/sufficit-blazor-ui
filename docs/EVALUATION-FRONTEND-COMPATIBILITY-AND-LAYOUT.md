# SUI frontend review

The setembro/2026 review uses a sufficit-frontend and the 68 component catalog as a starting point. The matrix distinguishes new corrections from existing contracts that need to remain stable. Tests exercise behaviour and geometry; do not represent comprehensive certification of accessibility.

| Área | Evidence and decision | Validation |
| --- | --- | --- |
| texto/número/checkbox Fields | Keyboard cleaning should return focus; errors shall refer to existing elements; preserving parsing and EditContext | bUnit and keyboard in browser |
| Select/autocomplete | Active item needs to remain visible; Tab should be off the list; Enter the autocomplete must not submit a form; list must escape container clipping | long list, keyboard, form and overflow |
| Buttons and variants | LoadingButton Link Locked; removal of icons changes width; long text must not leave the box; Busy status needs to be exposed | navigation, dimensions idle/busy and long text |
| Theme and icons | info/success/warning/error colours have their own contrasts, ignored by the CSS button; Filled icon should not disappear in the background | styles computed in customizado/claro/escuro theme |
| Composition and spacing | Grid in narrow desktop panel conserves two columns by viewport; adaptation should consider available space | painel de 340 px com viewport de 1440 px e mobile de 390 px |
| Abas/drawer/navegação | Maintain guidance, focus, PathBase, visible selection and responsive closure | Server regression suite |
| Diálogos/tooltips/portais | Preserve layer, focus, inherited contrast and discard of listeners | Server regression suite |
| Tabela/paginação/filtros | Preserve keys, focus, empty state, pagination and line identity | existing tests and display |
| Feedback/animações | Preserve preference reduced-motion in skeleton, progress, toast, drawer and tabs; avoid mandatory decorative animation | motion and accessibility tests |
| Distribution | Executable examples, copyable code, styles and modules in the package and under subpath | catalog generated, pack/consumer, Pages |

## Compatibility

Improvements preserve existing callbacks, names and variants. There is no dependence on external visual framework. Geometry changes are limited to faulty states: loading with icons, content that requires breaking and fields in narrow containers. Validation covers Cloud as a reference consumer, without publishing changes in business rule.

## Cost of resources

In the initial review, the global CSS went from 53.984 to 54.339 bytes gross (+355). Gzip (9.969 bytes) and Brotli (8.730 bytes) versions remain within the original limits. The raw limit was adjusted to 54.500 bytes, and the CSS isolated to 26 KiB, accommodating the adaptive grid. The aggregate budget of JavaScript Brotli has gone from 8 KiB to 8,5 KiB to the autocomplete keyboard, which reuses the position of the select. The CSS transfer test from the catalog considers 94 KiB to the combined styles of the library and host.

## How to check

In the window, open **Padrons → Forms and actions in small spaces**. Examples allow you to focus on cleaning, narrow panel form, lists with 30 options, loading with icons, link and custom contrast. The full code is available to copy on the same page. The `/interaction-review` route of the Server catalog exercises the same composition in the tests.

The catalog reference images need to be recaptured in the IC: the removal of the reservation of two label lines on the mobile phone intentionally alters the height of the forms. The update does not replace the functional tests or the subsequent comparison with the new references.

## Soft buttons and alignment

`VariantValue="SUIVariant.Soft"` is available for SUIButton, SUILoadingButton and SUIIconButton. It uses opaque tonal background derived from color and surface, text of greater contrast, weight 500 and `--sui-radius-lg` on buttons with text. SUIIconButton preserves the geometry configured by its shape modifiers. Hover/pressionado reinforce the tone; focus, disabled and reduced movement follow existing contracts. Filled/Outlined/Text values and patterns were preserved; Soft is not an announced variant for other components.

The iniciais/finais icons share the vertical center of the group without the ancient displacement of 1px. This adjustment replaces the compensation described in the 02/09 activity, which proved inadequate in the current typography. The display offers “Smooth” on the variant selector and allows you to compare it with the filled one.

The Soft variant added 235 bytes raw, 41 gzip and 14 Brotli after deduplication: total 54.574 / 10.010 / 8.744 bytes. brutos/gzip limits have passed to 54.600/10.050; the Brotli limit of 8.800 remains.

In the following proportion review, Filled was refined without being replaced by Soft: less heavy typography, intermediate radius and short shadow. Large starts using the Medium font; automatic icons fail to monitor target increase. Current contracts are in `docs/components/REFERENCE-ACTIONS-OVERVIEW.md`.

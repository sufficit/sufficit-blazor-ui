# EUI components — catalogue and conventions

Load when building or migrating UI. Unique `Sufficit.Blazor.UI.Components` namespace.

## Contents
- Principles
- Own Enums
- Class builder
- Catálogo
- Especiais: `SUIChoiceCard`, `SUISelect`
- Layout and alignment of forms
- Semantic headers with `SUITextTag`
- Coexistence with MudBlazor
- Migration mapping

## Principles

- **`SUI`**prefix; classes**`.sui-*`**; **`--sui-*`** in `:root`.
- **Is Not Material Design:** flat, soft shadows, generous rays. Our components in pure Blazor (HTML+CSS), no third-party lib inheritance.
- Dark mode via `[data-sui-theme="dark"]` in a root element.
- The **library does not depend on a third-party visual library** (neither package, nor vendor, nor CSS tokens from another lib).

## Own Enums

Use **estes**, never enums from another visual library:

`SUIColor`, `SUIVariant` (Text/Outlined/Filled), `SUISize` (Small/Medium/Large), `SUIButtonType`, `SUIEdge`, `SUITypo` (h1–h6, subtitle1/2, body1/2, button, caption, overline), `SUITextTag`, `SUIAlign`, `SUIOrigin`, `SUITone`. Definidos em `src/Components/SUIEnums.cs`.

New visual parameters use the typed suffix `Value`: `ColorValue`, `VariantValue`, `SizeValue`, `ButtonTypeValue`, `EdgeValue` and `ToneValue`. Ancient names without suffix are obsolete bridges for external values and exit on v2; Don't use them in new code.

## Class builder

`src/Utilities/SUIClassBuilder.cs`. `.Slug(valor)` turns enum into kebab-class.

```csharp
SUIClassBuilder.Default("sui-btn")
    .AddClass("sui-btn--sm", () => size == SUISize.Small)
    .Slug(color)              // SUIColor.Primary -> "sui-btn--primary"
    .Build();
```

## Catalog

Actions: `SUIButton`, `SUILoadingButton`, `SUIIconButton`, `SUILink`. Forms: `SUITextField`, `SUISelect`/`SUISelectItem`, `SUINumericField`, `SUIAutocomplete`, `SUIChoiceCard<T>`, `SUISwitch`, `SUISwitchButton`. Tables: `SUITable`, `SUITh`, `SUITd`, `SUITableEmpty`. Layout: `SUICard`, `SUIStack`, `SUIGrid` (+ `SUIItem`, 12 col responsive `sui-item--{bp}-{n}`), `SUIContainer` (sm/md/lg/xl/xxl), `SUILayout`, `SUIDivider`, `SUISpacer`. Shell: `SUIAppBar`, `SUIDrawer`, `SUINavGroup`, `SUINavLink` (CSS collapse; rail with module placed for posicionar/descartar flyout), `SUIPageHeader`. Tab navigation: `SUITabs`, `SUITabPanel`.
Collections: `SUITimeline`/`SUITimelineItem`, `SUIList`/`SUIListItem`/`SUIItem`, `SUIChip`. Feedback/estado: `SUIStatusBadge`, `SUIEmptyState`, `SUISkeletonLoader` (+ `SUISkeletonType`), `SUIAlert`, `SUIToast`, `SUIProgressLinear`. Texto/mídia: `SUIText`, `SUIIcon` (+ `SUIIcons.cs` paths SVG), `SUILink`. Overlay/serviços: `SUIDialogHost` (+ `SUIConfirmDialog` + `ISUIDialogService`), `SUISnackbarHost` (+ `ISUISnackbar`).

## Especiais

### `SUIChoiceCard<TValue>`

Turn an entire option into an accessible touch target: native radio + title + description + contextual icon + selected state without docking the domain. Checkout uses the same for PIX/cartão/boleto.

```razor
<SUIChoiceCard TValue="PaymentMethod" Value="PaymentMethod.Pix"
               SelectedValue="SelectedMethod" SelectedValueChanged="SelectMethod"
               Name="payment-method" Title="PIX"
               Description="Confirmação rápida, a qualquer hora" LeadingTone="SUITone.Success">
    <IconContent><SUIIcon Name="pix" Size="20" /></IconContent>
</SUIChoiceCard>
```

Optional slots: `IconContent`, `LeadingTone`, `LeadingClass`, `TrailingContent`, `Class`.

### `SUISelect` (customized listbox)

Renders own listbox (even tema/espaçamento in every consumer). Keep track of the content, never smaller than the field, respects the viewport. Full keyboard (↑↓ Home End Enter Space Esc). Use native `<select>` only when HTML post or OS menu is deliberate.

```razor
<SUISelect T="string">...</SUISelect>                  <!-- largura pelo conteúdo -->
<SUISelect T="string" MenuWidth="22rem">...</SUISelect> <!-- fixa, reduz em telas pequenas -->
<SUISelect T="string" MenuMaxWidth="36rem">...</SUISelect> <!-- fluido até 36rem -->
```

## Semantic Headings

`SUIText` with `Tag=Auto` map `SUITypo.h1`–`h6` for the corresponding native header. Page title:

```razor
<SUIText Typo="SUITypo.h1">Visão geral</SUIText>
```

When the visual does not match the level of the outline, declare both: `<SUIText Typo="SUITypo.h5" Tag="SUITextTag.H1">`. `Div`, `Span` and `P` are also explicit. If you use custom header, reset the AU margin in the shell.

## Assets, isolation and interop

Load the RCL global entrypoint and `{Consumer}.styles.css`; the second brings the isolated `.razor.css`. Tooltip uses global portal in `sui-portals.css`. Select, Tooltip, NavGroup, Tabs and Dialog import and discard their own ES modules; there is no global `sufficit-ui.js` and the host does not include scripts.

Fields are controlled (`Value`/`ValueChanged`), not `InputBase<T>`: the caller passes `Invalid`/`ErrorText` from its EditContext/validador.

## Layout and alignment of forms

SUI components control the internal rhythm of label, control and helper. For equivalent column fields, use `SUIFormGrid`: it applies `min-width: 0`, top alignment, even label reserve, stacking to `44rem` and `data-sui-align-row`. In Grid/Flex mixed or legacy:

- apply `min-width: 0` and `align-self: start` to `.sui-field` wrappers;
- neutralize flow margins like `.field-group + .field-group` within the line; These rules serve vertical stacking, not columns;
- reserve equal height for labels that can occupy two lines and remove this reserve after stacking breakpoint;
- also compare the height of the controls — top aligned with 40px input and 44px select is still defective;
- mark the line with `data-sui-align-row` and run `references/alignment-audit.md`. A report with no closed comparisons.

Do not correct misalignment with `transform`, negative offsets or field-specific values; this breaks with language, zoom and validation messages.

## Coexistence with legacy visual library

Consumers can have a residual third-party visual lib during migration. Rules:
- In **new code**, use SUI + enums SUI. The action components have temporary bridge to legacy visual values (immigration without big-bang).
- **No mixing** classes of another lib in SUI components waiting for styling SUI.
- The stylesheet SUI **no longer reads third-party tokens**: all `var(--mud-*)` has been removed, the components solve only `--sui-*`. A test-guard (`NoThirdPartyUiFrameworkTests`) fails if any comes back. Practical consequence: applying theme to a consumer requires defining `--sui-*` tokens, it is not enough to have the theme of the legacy lib loaded.

## Migration mapping (Legated lib → SUI)

| SUI | Replace (in `sufficit-blazor`) |
|---|---|
| `SUIButton` | `MudButtonEnchanted` |
| `SUINavGroup` | `MudNavGroupEnhanted` |
| `SUITableEmpty` | `TableNoRecords` |
| `SUILoadingButton` | `LoadingButton` |
| `SUINavLink` | `MudNavLinkEnchanted` |
| `SUIIconButton` | `MudIconButtonEnchanted` |
| `SUISkeletonLoader` | `SkeletonLoader` |
| `SUIEmptyState` | `EmptyState` |

`GenericTable` has been discarded (zero uses). `Layout`/`UI/FilterControl` from `sufficit-blazor` have not yet entered the lib because they are linked to domain (telephony, finance, messagery, logs).

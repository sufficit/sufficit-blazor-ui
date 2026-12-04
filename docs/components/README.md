# SUI components

This directory documents the public API of `Sufficit.Blazor.UI` per family and components whose lifecycle or integration requires a contract of their own.

## Common installation

Follow the [host setup](../../README.md#installation) to register `AddSufficitUI()` and load `_content/Sufficit.Blazor.UI/sufficit-ui.css` and the host's `{Assembly}.styles.css` bundle. Put the default `SUIThemeProvider` at the interactive root. See the [provider contract](REFERENCE-THEMES-PROVIDER.md#provider-scope) for isolated themes. Leave `.razor.js` module loading to the components.

## Component families

- [Actions](REFERENCE-ACTIONS-OVERVIEW.md)
- [Forms](REFERENCE-FORMS-OVERVIEW.md)
- [Data display](REFERENCE-DATA-DISPLAY-OVERVIEW.md)
- [Feedback](REFERENCE-FEEDBACK-OVERVIEW.md)
- [Layout](REFERENCE-LAYOUT-OVERVIEW.md)
- [Navigation](REFERENCE-NAVIGATION-OVERVIEW.md)
- [Overlays](REFERENCE-OVERLAYS-OVERVIEW.md)
- [Theming](REFERENCE-THEMES-OVERVIEW.md)
- [Typed API migration](REFERENCE-MIGRATION-TYPED-API.md)

## Component contracts

- [Dialog](REFERENCE-OVERLAYS-DIALOG.md)
- [Field action alignment](REFERENCE-FORMS-FIELD-ACTION-ALIGNMENT.md)
- [Form grid](REFERENCE-LAYOUT-FORM-GRID.md)
- [NavGroup](REFERENCE-NAVIGATION-NAV-GROUP.md)
- [Select](REFERENCE-FORMS-SELECT.md)
- [Stat](REFERENCE-DATA-DISPLAY-STAT.md)
- [ThemeProvider](REFERENCE-THEMES-PROVIDER.md)
- [Tooltip](REFERENCE-OVERLAYS-TOOLTIP.md)

<a id="csp-estrita"></a>

## Strict CSP

Hosts with `style-src-attr 'none'` (identity, for example) make the browser ignore every `style` attribute, pre-rendered or later defined by Blazor. The SUI does not write own values in this attribute:

- limited values turn classes: `SUISection.Gap` (`sui-section--gap-0…6`) and `ToneValue` (`sui-section--danger|warning`), `SUIText.Color` (`sui-color-*`), `SUIFormGrid` columns and gap, `SUILoadingButton` label, `SUIFilterTree` hidden group (`hidden` attribute);
- free values go to `data-sui-style="--sui-…:valor"` and the package's JavaScript initializer (`Sufficit.Blazor.UI.lib.module.js`, automatically loaded by Blazor) applies them with `element.style.setProperty`, which the policy does not block: `SUIFormGrid.ColumnTemplate`/`MinColumnWidth`, `SUIDrawer.Width`, `SUIProgressLinear.Value`, `SUIStat.BackgroundImage`, `SUISkeletonLoader.Size`, `SUIPopover.MaxWidth`, `SUINavGroup.MaxHeight`; `SUISelect.MenuWidth`/`MenuMaxWidth` use the component module itself. Before the JS runs, CSS uses the default (the `ColumnTemplate` grid divides its tracks into equal columns; the progress bar starts empty).

`data-sui-style` only accepts custom properties `--sui-*`; values go through a list of characters and functions (`SUIStyleBuilder.IsSafeValue`) on the server and are revalidated in the browser, so the attribute is not used to inject other properties. Consumers can use it for tokens (`data-sui-style="--sui-color-info:#0b6"`), assembling the value with `SUIStyleBuilder`.

The `Style` (and `SUITable.RowStyleFunc`) parameter is passed from the consumer: under strict CSP it **is ignored**. Use `Class` with a rule in the CSS of the application. The `StrictCspBrowserTests` test loads the catalog with this policy and fails if any component starts relying on `style` again.

Components with semantic or interactive root forward unrecognized HTML attributes to this root. Old APIs called `UserAttributes` or `Attributes` remain supported for compatibility; new components and hardened components in this version use `AdditionalAttributes`.

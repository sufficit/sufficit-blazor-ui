# Theme

The theme is brand-agnostic: `ISUITheme` provides palette, typography and layout. Global tokens use `--sui-*`; consumer identity stays on the topic, not on the components. Light/dark are selected by `IsDark` and also published as `color-scheme`. See [ThemeProvider](REFERENCE-THEMES-PROVIDER.md).

`Primary` is the brand accent used by links, focus and contours. `PrimaryAction` is the optional surface of filled primary controls; `PrimaryActionContrast` defines your texto/ícone. When the two action tokens are not informed, the palette retreats to `Primary`/`PrimaryContrast`, preserving existing themes. This separation allows you to keep an amber alive in the details and use a deeper tone with clear text on the buttons, without hardcode in the component.

Legacy hosts that already alternate the `.theme-dark` class in the root element also receive the dark tokens from the foundations. The provider attribute remains the preferred contract for new applications.

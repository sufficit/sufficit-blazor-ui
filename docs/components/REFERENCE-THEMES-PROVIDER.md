# SUIThemeProvider

Configure por DI:

```csharp
builder.Services.AddSufficitUI(options => options.Theme = new MeuTema());
```

and involve the interactive root:

```razor
<SUIThemeProvider><Routes /></SUIThemeProvider>
```

The `Theme` parameter wins the DI theme. The provider renders an `data-sui-theme` root, publishes valid tokens in `:root` **e** at the root itself (`.sui-root[data-sui-theme]`) and defines `color-scheme`; Gates on the body get the same palette. The root copy exists because the foundations declare a dark fallback in `[data-sui-theme="dark"]`, and custom properties resolve by the nearest ancestor: published only in `:root`, the consumer palette would lose to this fallback in dark mode. Keep an instance per application and do not code tag within RCL. Without configuration, `DefaultSUITheme` is fallback.

The provider also publishes `--sui-color-primary-action` and `--sui-color-primary-action-contrast`. They receive the optional values `SUIPalette.PrimaryAction`/`PrimaryActionContrast` or, by compatibility, they retreat to `Primary`/`PrimaryContrast`.

## Presets e contraste

`SUITheme.Light` and `SUITheme.Dark` provide complete palettes. Customize with `with { Palette = preset.Palette with { Primary = "..." } }` and keep the `PrimaryContrast` pair readable. The same goes for `Info`/`InfoContrast`, `Success`/`SuccessContrast`, `Warning`/`WarningContrast` and `Error`/`ErrorContrast`. Contrast semantic tokens are used in the completed notifications. `PrimarySoft` accompanies `--sui-color-primary` without fixing a brand color.

`SUITheme.LinearInspiredLight` and `SUITheme.LinearInspiredDark` are optional presets of more discrete structure. They separate focus and action color with `SUIPalette.Focus`/`PrimaryAction` and replace the field halo with the internal `SUILayout.FocusShadow`. [Visual contract and use](../DESIGN-THEMES-LINEAR-INSPIRED.md).

## Provider scope

Use one global provider per application. Global providers with different themes compete for the same tokens. Use `<SUIThemeProvider Scoped>` for isolated previews. Each scoped provider publishes tokens for its own subtree and its detached tooltips. The [catalog example](../../samples/Sufficit.Blazor.UI.Catalog/Components/Pages/ScopedThemes.razor) shows sibling and nested scopes.

The host owns the light, dark, and system preference and its persistence. The showcase implements that policy in `ShowcaseTheme.cs` and `wwwroot/theme.js`.

## Content Security Policy

The provider publishes the tokens in an inline `<style>`. A host with `Content-Security-Policy: style-src 'self'` blocks this block and all components fall into blue light fallback. Pass the nonce of the response by the `Nonce` parameter:

```razor
<SUIThemeProvider Theme="Theme" Nonce="@CspNonce">
    <Routes />
</SUIThemeProvider>
```

The same value needs to be in the `style-src 'nonce-…'` header directive. Without `Nonce`, the attribute is not emitted and the previous behavior is maintained.

# Marca e tema — Sufficit Blazor

Reference of committed tokens and the SUI theme contract. Click when designing or auditing a Sufficit UI.

## Contents
- Library is brand-agnostic
- Theme contract (`ISUITheme`)
- Primary colour Sufficit (amber)
- Color model: hex + `color-mix` (NO OKLCH)
- Neutros e surfaces
- Raio e layout
- Typography (known trap)
- Dark mode
- Key files per project

## Library is brand-agnostic

SUI **does not impose a** mark. Each consumer app implements `ISUITheme` and registers in DI. Active identities:

| Consumer | Primária | Notas |
|---|---|---|
| `sufficit-blazor` (app principal, MudBlazor 9.8) | `#ee6321` (âmbar) | tema authoritative em `MudThemeContainer.razor` |
| `sufficit-cloud-mobile` (SUI, puro) | `#ee6321` (âmbar) | `CloudMobileSUITheme` |
| `Sufficit.Identity.UI.Management` | `#cc0000` (vermelho) | `IdentitySUITheme` |

**Identity-preservation wins.** If the project already has color committed, use it; Don't run palette generator.

## Theme contract (`ISUITheme`)

Namespace `Sufficit.Blazor.UI.Themes`. Implement and register:

```csharp
// Program.cs do consumer
builder.Services.AddSufficitUI(opts => opts.Theme = new CloudMobileSUITheme());
```

```razor
<SUIThemeProvider>
    <Routes />
</SUIThemeProvider>
```

`SUIThemeProvider` injects an `<style>` with all `--sui-*` variables in `:root` from the active theme. Without providing, it falls in `DefaultSUITheme` (blue `#2563eb`, of course). Composition: `SUIPalette`, `SUITypografia`, `SUILayout` (records).

> Real housing in code: `ISUITheme`, `SUIThemeProvider`, `SUIPalette`, `SUITypography`, `SUILayout`, `DefaultSUITheme`. (The library README sometimes uses `ISuiTheme`/`SuiThemeProvider`; The code is `SUI*`.)

Exemplo (`CloudMobileSUITheme.cs`):

```csharp
public sealed class CloudMobileSUITheme : ISUITheme
{
    public SUIPalette Palette { get; } = new()
    {
        Primary = "#ee6321",
        PrimaryContrast = "#ffffff",
        PrimaryAction = "#b7440e",
        PrimaryActionContrast = "#fff7ed",
        PrimarySoft = "color-mix(in srgb, #ee6321 14%, transparent)",
        Secondary = "#475569",
        Info = "#0284c7", Success = "#15803d", Warning = "#b45309", Error = "#b91c1c",
        Surface = "#ffffff", Surface2 = "#f8fafc", Surface3 = "#e2e8f0",
        TextPrimary = "#111827", TextSecondary = "#475569", TextDisabled = "#94a3b8",
        Border = "#e2e8f0", BorderStrong = "#cbd5e1",
        Overlay = "rgba(15, 23, 42, .45)"
    };
    public SUITypography Typography { get; } = new()
    {
        FontFamily = "\"Open Sans\", -apple-system, BlinkMacSystemFont, \"Segoe UI\", sans-serif",
        FontFamilyMono = "ui-monospace, SFMono-Regular, Menlo, Consolas, monospace"
    };
    public SUILayout Layout { get; } = SUILayout.Default with { Radius = "10px", RadiusLg = "14px", /* shadows */ };
    public bool IsDark => false;
}
```

## Primary colour Sufficit (amber)

`#ee6321` — "âmbar Sufficit". Token canonical `--sufficit-amber`. O SUI lê via `--sui-color-primary: var(--sufficit-amber, #ee6321)`.

Rampa (brand CSS):

```css
--sufficit-amber: #ee6321;
--sufficit-amber-hover: #d1530e;
--sufficit-amber-light: color-mix(in srgb, #ee6321 10%, white);
--sufficit-amber-subtle: color-mix(in srgb, #ee6321 8%, transparent);
```

| Token | Claro | Escuro |
|---|---|---|
| Primary | `#ee6321` | `#f4854a` |
| Primary action (opcional) | `#b7440e` | `#b7440e` |
| Primary action contrast | `#fff7ed` | `#fff7ed` |
| Primary hover/darken | `#d1530e` | `#d1530e` |
| Primary lighten | `#f58a4b` | `#f69a66` |
| Secondary | `#3a3f45` | `#9aa1a9` |

## Color model: hex + `color-mix` (NO OKLCH)

CSS Sufficit uses **hex + `color-mix(in srgb, …)`**at all.**There is no OKLCH.** When extending tokens, keep the model — do not enter `oklch()` just because generic design rules prefer. Translucent Overlays: `color-mix(in srgb, var(--sui-color-primary-contrast) 86%, transparent)` instead of fixed `rgba(255,255,255,.86)`. Contrast mathematics continues to be worth (≥4.5:1 body).

## Neutros e surfaces

| | Claro | Escuro |
|---|---|---|
| Background/canvas | `#f7f8fa` | `#0e0f12` |
| Surface | `#ffffff` | `#1f2226` |
| Surface-2 / drawer | `#f4f5f7` | `#15171a` |
| Text primary (ink) | `#1f2226` | `#f9fafb` |
| Text secondary | `#475569` | `#9ca3af` |
| Muted / action | `#6b7178` | `#9ca3af` |
| Divider (Amber dye) | `#ebdbd5` | `#453933` |

Amber-painted edges are intentional — they are hot, not neutral gray.

`Primary` is the brand live accent for links, focus, tabs and contours. `PrimaryAction` is an optional, deeper surface for filled primary buttons; use `PrimaryActionContrast` for your text and icon. The provider retreats to `Primary`/`PrimaryContrast` when these fields are not defined, so existing consumers do not need to migrate. Do not solve black-over-Amber with a hardcode per button: state the role in the theme.

## Raio e layout

- Default `0.75rem` (`MudThemeContainer` / `SUILayout.Radius`).
- Escala CSS: `--radius-sm 4px` · `--radius-md 8px` · `--radius-lg 12px` · `--radius-full 9999px`.
- Drawers (main app): left `260px`, mini `60px`, right `300px`.

## Typography (known trap)

Three layers **discordam** — signal, do not account:

- **MudTheme (C#, app MudBlazor):** Poppins (headings) + Open Sans (corpo).
- **Brand CSS tokens:** Ubuntu (headings) + Roboto (corpo).
- **Google Fact Fonts loaded on `App.razor`:** Roboto, Ubuntu, Montserrat.
- **SUI default:** system stack.

**Poppins and Open Sans are referenced by MudTheme but not loaded** — fall to fallback. When playing typography: either press the referenced font in `App.razor`, or align the theme to the loaded one. For titles, a clean option is `font-family: "Poppins", var(--sui-font)` over `h1/h2/h3` (and load Poppins). Monospace: JetBrains Mono / Fira Code.

## Dark mode

- `CloudMobileSUITheme.IsDark => false` (hardcoded). No `prefers-color-scheme`. No toggle.
- The foundation CSS has a dark amber palette, but `DefaultSUITheme` remains brand-agnostic and blue. When connecting dark to a brand consumer, provide `Primary` and when filled buttons need deeper surface, `PrimaryAction`/`PrimaryActionContrast` in the consumer theme.
- `.theme-dark` remains as compatibility aliases on old hosts; new applications should prefer `SUIThemeProvider`/`data-sui-theme`.

## Key files per project

- `sufficit-blazor`: `src/Components/Layout/MudThemeContainer.razor` (tema authoritative), `src/wwwroot/assets/css/mudblazor-customize.min.css` (tokens âmbar).
- `sufficit-cloud-mobile`: `src/Sufficit.Cloud.Mobile.Web/CloudMobileSUITheme.cs`, `wwwroot/cloud-mobile.css`.
- `sufficit-blazor-ui` (this lib): `src/Themes/`, components grouped into `src/Components/{Actions,DataDisplay,Feedback,Forms,Layout,Navigation,Overlays}`, `src/Utilities/SUIClassBuilder.cs`, `src/wwwroot/sufficit-ui.css` and `src/styles/`; build generates the only public asset `src/wwwroot/sufficit-ui.css`. The host also loads its `{Consumer}.styles.css`.

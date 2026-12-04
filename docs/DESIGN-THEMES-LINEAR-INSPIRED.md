# Discreet theme inspired by Linear

This preset translates to the Sufficit.Blazor.UI the approved visual direction for the composer of Genius. It is a proper interpretation, **not** a mirror of the palette, components or Linear brand. The main reference is the [explanation of the Linear visual review in 2026](https://linear.app/now/behind-the-latest-design-refresh): auxiliary elements give attention to the content, separators become smooth and icons avoid unnecessary decorative treatments.

## Contrato visual

| Papel | Claro | Escuro | Regra |
| --- | --- | --- | --- |
| Area | `#ffffff` | `#1f2329` | Clear main content |
| Secondary area | `#f6f7f8` | `#191d23` | Backboards, without decorative shadows |
| Main text | `#202630` | `#f0f2f5` | Contrast preserved |
| Common border | `#e3e6ea` | `#343b45` | Perceptible structure without competing with content |
| Foco | `oklch(55% .055 262)` | `oklch(72% .06 262)` | Edge + internal line: 2 px visual, without external halo |
| Action completed | `#35435a` | `#c7d0df` | Separated from focus color to not weaken CTA |

The focus of fields and selectors uses `--sui-focus-color` and `--sui-focus-shadow`. The standard library ring remains available and is preserved in current presets. The discrete option uses `inset 0 0 0 1px var(--sui-focus-color)` beyond the edge of 1 px. This area is consistent with the [W3C Focus Appearance](https://www.w3.org/WAI/WCAG22/Understanding/focus-appearance) perimeter example; the compliance of a full screen depends on the real states and funds of the consumer. Keyboard focus on buttons and other controls continues with visible contour.

## Usage

```csharp
builder.Services.AddSufficitUI(options =>
    options.Theme = SUITheme.LinearInspiredLight);
```

```razor
<SUIThemeProvider Theme="@CurrentTheme">
    <Routes />
</SUIThemeProvider>

@code {
    private SUITheme CurrentTheme = SUITheme.LinearInspiredLight;
    private void SetDark(bool dark) => CurrentTheme = dark
        ? SUITheme.LinearInspiredDark
        : SUITheme.LinearInspiredLight;
}
```

The host decides whether to use light, dark or system preference and persists this choice. The provider is global: do not use two presets simultaneously on the same page. `SUITheme.Light`/`Dark` remains the existing standards.

## Genius application

Genius consumes SUI for shared components and keeps the composer in CSS itself. The composer's focus uses the same colors and the same geometry as 2 px. The typed text is in 14 px; chat messages continue at 15 px. The SVGs in `media/attachment-icon.svg`, `microphone-icon.svg`, `pause-icon.svg` and `send-*.svg` belong to Genius and retain their shape and behavior: they are the deliberate difference in relation to the Linear reference.

## Ledger

| Decision | Fonte | Motivo |
| --- | --- | --- |
| Smooth structure and discrete auxiliary controls | Linear | Prioritize user work |
| Light focus, no external brightness | Passed preview + W3C | Reduce noise without hiding keyboard navigation |
| Primary action separated from focus | Contrato `SUIPalette.PrimaryAction` | Maintain contrast of filled actions |
| Genius' own icons | User request | Preserve local identity and features |

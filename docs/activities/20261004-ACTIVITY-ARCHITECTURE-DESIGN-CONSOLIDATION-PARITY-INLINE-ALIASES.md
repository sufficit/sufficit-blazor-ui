# Design consolidation — V6/L2/P5: dark parity, inline styles and aliases of size

**Data:**2026-10-04**Branch:**`work/design-consolidation`**Scope:** `SUITheme`/`SUIThemeCssWriter` × `sui-foundations.css` (V6), Forms/DataDisplay/Feedback/Navigation components (L2), internal marking + CSS (P5), contract tests.

## Problema

- **V6** — the dark palette existed in two places (`SUITheme.Dark` in C# and the CSS `[data-sui-theme="dark"]` block) without divergence protection.
- **L2** — 13 styles `style="..."` static hardcoded on components contradicted the strict library CSP support.
- **P5** — duplicate class aliases (`--sm/--small`, `--md/--medium`, `--lg/--large`) coexisted without documented election.

## Implementado

**V6 — parity test (`ThemeParityTests`, new file):**
- Render `SUITheme.Light`/`SUITheme.Dark` via `SUIThemeCssWriter.Write` and compare, token to token, each literal color with the corresponding authorial block (`:root` / `[data-sui-theme="dark"]`).
- The **test found a real divergence**: the CSS dark block did not declare `--sui-color-secondary`/`-contrast` (herds the clear slate of `:root`) while `SUITheme.Dark` publishes `#cbd5e1`. Corrected in CSS — fallback without now providing conversation with the preset.
- Standardization: expanded short hex (`#fff` ≡ `#ffffff`), comments removed before parse, computed values (`var()`, `color-mix()`) outside the scope.

**L2 — migration from inline styles to classes:**
- `SUITextField`: textarea multiline (`--multiline`), wrapper `position:relative`, botão clear e adornments → classes em foundations; padding dinâmico do input (`3rem`/`5rem`) vira `InputClassname` com classes `--pad-trailing`/`--pad-clear`.
- Reserva de altura do slot de erro (`min-height:1.3em`) → `sui-field__error--reserve` (TextField + NumericField).
- `SUIPagination` (nav + controls), `SUIStat` (card layout), `SUIProgressSteps` (lista/item/botão); `li.sui-progress-steps__item` with calculated specificity to beat `.sui-spacer` in the cascade), `SUISkeletonLoader` (table line margin) → classes in `sui-shared-base.css`/`sui-shared-skeleton.css`.
- **survived deliberately**: `style="width: @Size; height: @Size"` of circular skeleton and other Razor expressions (`style="@..."`) — values per instance that no class expresses.
- Save: `Components_DoNotShipStaticInlineStyles` fails if any `style="literal"` appears again in `.razor`.

**P5 — canonical names of size:**
- `--small/--medium/--large` elected canon (marry `SUISize`); `--sm/--md/--lg` marked as legacy in removal comment in the next break window.
- Migrated internal marking: `SUITableEmpty` (`--lg`→`--large`), `SUIButton`/`SUILoadingButton` (`sui-icon--sm`→`--small`), `SUIDateField` + Calendar (`sui-btn--sm`→`--small`), `SUIProgressSteps`.
- Guard: `InternalMarkup_UsesCanonicalSizeClasses_NotLegacyAliases` prohibits short shapes in internal `.razor`/`.cs`.

**Test organisation:** foco/motion/nav/inline/alias contracts have left the `StyleContractTests` (the 400 lines budget) for the new `DesignTokenContractTests`.

**Budgets** (regra de headroom ×1,03, medidos 58.993/10.848/9.476 B): `build-css.mjs` 58.368→59.136 raw, 10.752→11.008 gzip, 9.472→9.728 brotli; `AssetBudgetTests` 58.624/11.008/9.472 → 60.928/11.264/9.984.

## Validation

- `node scripts/build-css.mjs`: passou (raw=58993, gzip=10848, brotli=9476).
- `dotnet test`: 910 passed, 0 failures (907 before the new guards + 2 parity + 1 aliases).
- `dotnet build` da library e dos BrowserTests: 0 erros.

## Next steps

Step P1: `SUIComponentBase` with Class/Style/AdditionalAttributes (P1/P2).

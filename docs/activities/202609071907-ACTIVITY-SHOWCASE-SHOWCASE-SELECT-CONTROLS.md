# SUI selectors in the display

Status: completed and published. The user identified in the capture that the theme dropdown was native and did not follow the appearance of the library.

## Amendments

- Header and theme editor use SUISelect/SUISelectItem on all four selectors: theme, palette, appearance and density. Local CSS only takes care of the layout.
- Preserved sistema/claro/escuro modes, persistent preference, filled form, presets, density, accessible labels and keyboard navigation.
- Selected SUISelect option uses theme text on soft background. The filled action color was inadequate on the dark surface of the amber palette.
- Old Blur no longer closes a reopened menu after focus is back in control. A focus version invalidates the previous asynchronous closure.
- Updated visual documentation and changelog. No public API removal.

## Evidence

Implementation commit: 9646e62, sent directly to main as per the persistent permission of this session.

- Build/publish Release without notice; 548 component tests have passed.
- 9 Chromium static artifact tests passed, including open menus in desktop/mobile, keyboard, persistence and preservation of the form.
- Contrast measurement composes the color-mix bottom in canvas and requires 4,5:1; it covers a state that the isolated axe analysis did not point out. Axe passed, too.
- Checked CSS: 53.960 bytes gross, 9.884 gzip, 8.655 Brotli; budgets kept.
- CI completo passou: Chromium, Firefox, WebKit, Lighthouse, pacote, build e CSS. https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34165255992
- CodeQL passou: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34165256002
- Publication Pages pass: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34165256042
- 4 seletores/acessibilidade tests run again in the public URL passed. claro/escuro open menu captures inspected; local artifacts in artifacts/selects-light.png and artifacts/selects-dark-mobile.png.

Published site: https://sufficit.github.io/sufficit-blazor-ui/

temporary plan closed and removed; local check server terminated.

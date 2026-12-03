# Select icons in SUI and voicemail

The voicemail selectors needed reusable field and option icons with their existing color semantics. `SUISelect` gained `StartIcon` and `IconColorValue`, and `SUISelectItem` gained `Icon` and `IconColorValue`. The field icon uses success green or warning amber. Option icons identify the default and silence choices. The component and catalog tests cover dynamic updates and selection. The voicemail CSS relies on SUI icons and theme tokens.

The placement follow-up added `EndIcon` before the dropdown indicator and preserved the leading `StartIcon` behavior. The option icon stays next to its text. The greeting and farewell audio fields use the trailing slot. Both placements use the public component API.

## Validation and delivery

- The first delivery passed 1,135 library tests, the consumer and fixture builds, and browser checks at 1440, 768 and 390 px. The browser checks covered icons, keyboard interaction, selection and a single scrolling menu. They did not exercise the persistence API.
- The placement follow-up included library tests, the catalog baseline and the voicemail fixture in desktop and mobile layouts. SUI commits `d52c4ae` and `da2583b` delivered the initial API, and `d2622b6` delivered `EndIcon`. Blazor commits `227d54a7` and `dc86cd0c` delivered the consumer changes.
- The earlier authorized deployment verified the initial icons in production at `1.26.1029.0214`. Its local predecessor at `1.26.1029.0121` used a project reference and verified artifact hashes.
- The placement change is in Blazor revision `3018374a`, and both selectors still use `EndIcon`. The [deployment of that revision](https://github.com/sufficit/sufficit-blazor/actions/runs/47144409763) passed health checks on all three hosts. That rollout used the listed [SUI package 2.26.1203.1515](https://www.nuget.org/packages/Sufficit.Blazor.UI/2.26.1203.1515), whose tag contains the initial API and placement commits. The deployment evidence establishes artifact delivery. The browser interaction evidence comes from the fixture.

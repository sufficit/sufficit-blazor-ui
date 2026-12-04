# Activity completed — Public API cleaning (formerly "v2" plan)

Finished at 2026-09-12. Original plan: `PLAN-SUI-V2.md` (agosto/2026), renamed `PLAN-API-CLEANUP.md` in 2026-09-11 and filed here.

## Entregue

| Item | Release | Touched consumers |
| --- | --- | --- |
| 26 bridges `object`/`string` removed (`Color`, `IconColor`, `Variant`, `Size`, `IconSize`, `ButtonType`, `Edge`, `Severity`, `Tone`) | `v2.26.911.2356` | Background and Network Control migrated to `*Value`/`ToneValue` (with `ToneMapping.Parse` for API strings); the others no longer used |
| `NavAccordionScope` → `SUINavAccordionScope` | `v2.26.911.2356` | nenhum |
| `SUIAlert.OnClose` (with obsolete `CloseIconClicked` forwarding) | `v2.26.911.2356` | Fleet, AI, Services Run, Blazor, Cloud Mobile (main e ramo google-accounts) |
| `SUIItem.xs/sm/md/lg/xl` → `Xs/Sm/Md/Lg/Xl` (rename duro) | `v2.26.912.328` | Blazor (4 arquivos), AI (3), Cloud Mobile main (12) e ramo google-accounts (11), samples (4) |
| `CloseIconClicked` removido | release seguinte a `v2.26.912.328` | none (all already in `OnClose`) |

Last version with the bridges: `2.26.911.2323`. Last with tiny `SUIItem.xs` and `CloseIconClicked`: `2.26.911.2356`.

## Why the `SUIItem` rename had no transition

The Razor houses component attributes without distinguishing capitals; `xs` obsolete next to `Xs` would make every call ambiguous. The rename was done in lockstep on consumers on the same day, each compiled against the new source before the commit.

## Debit Lists

`NamingConventionTests.LegacyParameterNames` was empty and `PrefixExemptTypes` lost `NavAccordionScope`. `PublicApiCompatibilityTests` now states that **non** bridges exist.

## Out of scope (remains)

- rename the `SUI` prefix;
- transform the library into Material Design;
- incorporate visual identity of a consumer into the default theme;
- remove `sufficit-ui.css` or require global scripts;
- change controlled fields to inherit `InputBase<T>`.

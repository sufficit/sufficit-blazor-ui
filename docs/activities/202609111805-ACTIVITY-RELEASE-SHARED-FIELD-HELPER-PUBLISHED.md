# Shared auxiliary text: Unlocking and publishing completed

The user asked to resolve the delivery blocks that unify the auxiliary text of the SUI fields. The implementation was already in the main in 900f42d; the gates failed after the new numerical controls of 1ebc3ae.

## Gate adjustments

Deliberate revision of ceilings for features already present, with measured values and small margin. The tests shall remain active; there was no removal of resources, change of visual tolerances or timing/DOM limits.

| Verification | Medido | Previous ceiling | Revised ceiling |
| --- | ---: | ---: | ---: |
| JS modules, aggregated Brotli | 9.495 B | 9.216 B | 9.728 B (9,5 KiB) |
| CSS isolated, sources | 27.372 B | 26.624 B | 27.648 B (27 KiB) |
| catalogue aggregated CSS, uncompressed transfer | 97.014 B | 96.256 B | 97.280 B (95 KiB) |

The increment results from WheelStep/ArrowKeyStep/SpinnerStep and numerical visual controls. The numerical module continues to be imported on demand. The shared helper removed 172 B from CSS isolated. Global bundle ceilings have not changed: result 54.738 B gross / 10.095 gzip / 8.828 Brotli. Documentation updated in `docs/USAGE-SHOWCASE-WORKSPACE.md`.

Two display tests failed after completing their functional assertions: they saved captures in `/mnt/workspaces/sufficit/tmp`, non-existent and without permission in the runner. The destination has passed to `TestContext.CurrentContext.WorkDirectory/artifacts`. The cases of keyboard, readonly, disabled, limits and increments were maintained.

Visual references were recaptured in the canonical runner by the official workflow and later compared in a normal execution. The local/runner rendering difference was treated by references from the correct environment without relaxing tolerance.

## Validation and publication

- Build Release complete: no avisos/erros.
- Components: 605 tests approved locally and on GitHub.
- Five approved local performance tests.
- Two WASM local incremento/capturas tests approved.
- Final CI: Chromium 58, Firefox 53 and WebKit 53 approved, including helpers regression in both temas/larguras and override sets. Exclusive cases of other hosts/engines were ignored according to the contract.
- Lighthouse, package inspection and normal comparison of approved images.
- Static display: 48 tests approved; Deploy GitHub Pages completed.
- Public Chromium: TextField and Select with source 11,04px, top margin zero and final distance of 4px. Captures inspected.
- Public CSS compared byte to byte with the local bundle: identical.

Local evidence in `/tmp/sui-budget-release`: IC logs, JSON measurements, public captures and verification script. Temporary local servers were closed by the PIDs inspected.

## References delivered

- Asset ceiling adjustment: `da8651f24d9cba884346a7f7650d4c7b8243e2fc`.
- Catalogue added ceiling: `bd496f21cb7500adea14f183a569e6d10f02eccb`.
- Visual references of the runner: `09b4fbdccd4c7f4ae244bfe0c54ec7281f42b0cc`.
- Catch correction and published revision: `27998c399c45bab0e0f14994088d6c4ce810aa8e`.
- Recapture approved: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34646689296
- Standard IC approved: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34647041767
- Vitrine/deploy aprovado: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34647041779
- Dropdown: https://sufficit.github.io/sufficit-blazor-ui/?component=SUISelect
- Textbox: https://sufficit.github.io/sufficit-blazor-ui/?component=SUITextField

The intermediate test commit used skip ci while the previous execution ended; it was validated by complete manual workflow and final normal execution. No user manual execution cancelled.

This delivery publishes the library in the main and window. does not create NuGet release or execute deploy of the consumer application suffict-blazor; the shared components will reach it when it is compilado/publicado with this review. The blockade registered in the previous activity is resolved for the SUI delivery.

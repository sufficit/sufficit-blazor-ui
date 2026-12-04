# Vertical alignment of button labels

## Objective

Fix in the shared component `SUIButton` the vertical misalignment perceived in the buttons “Regenerate”, “Previous” and “Next” of the token screen of the Sufficit Blazor, preserving sizes, icons, states and multiline labels.

## Diagnosis

The flexible container and the label box were already geometrically centralized. The visual difference came from the typographic box produced by `line-height: 1.35` inherited by all SUI buttons. In Chromium, the text was approximately 0,45 px above the control center, although the label box was centralized.

## Amendment

- The shared `line-height` from `.sui-btn` has gone from `1.35` to `1.3`.
- Public CSS artifacts were regenerated from `src/styles`.
- A browser test has been added that measures the actual text box and requires maximum deviation of 0,25 px from the center of the button.
- The solution does not use specific transformations or displacements by icon.

After the change, the deviation measured in the catalog dropped to approximately 0,094 px, keeping the reading and breaking of longer labels.

## Validation

- `npm run build:css`: completed; Bundle regenerated.
- `npm run check:css`: completed; sources and bundle synchronized.
- Library bUnit tests: 596 approved, 0 failures.
- Chromium alignment tests: 2 approved, 0 failures.
- Build Consumer Debug `Sufficit.Blazor`: 0 warnings and 0 errors.
- Consumer token screen tests: 17 approved, 0 failures.
- Impeccable detector for layout: no occurrence.
- `git diff --check` in library and consumer repositories: no errors.

## Entrega

Correction remains local, without commit, push or deploy, as these operations were not requested at this stage.

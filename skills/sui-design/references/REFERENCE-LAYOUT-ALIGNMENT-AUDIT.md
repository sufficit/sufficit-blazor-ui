# Horizontal alignment audit

Click when building or reviewing forms with fields side by side.

## Contrato

- Audit only equivalent fields in the same visual line; action button, switch-group and auxiliary text are not pairs of an input just because they occupy the same Grid.
- Align the top of wrappers and labels, the top of the controls and the height of the controls. Input and select with the same top, but different heights fail.
- Accept maximum `2px` difference by default; increase tolerance only for documented optical correction.
- Compare desktop width and breakpoint immediately prior to stacking. After stacking, the fields cease to be horizontal pairs and should not be compared.
- `pt-BR` and `en-US` test: A line-breaking label should extend the line to all pairs or cause stacking, never shift only one control.
- Repeat with helper, validation error and disabled. Content below control may increase wrapper, but should not shift the top of neighboring control.
- Look for leaking adjacent selectors, for example `.field-group + .field-group { margin-top: ... }`, inside Grid/Flex.
- Treat zero containers or zero horizontal pairs as instrumentation failure. A gate that didn't measure anything can't approve the screen.

## Favorite structural correction

Correct the context of the line, not each field with offsets. For SUI fields, use the public prime — it already applies this contract and instrument the gate:

```razor
<SUIFormGrid Columns="2" LabelLines="2">
  <SUITextField T="string" Label="Nome" @bind-Value="Model.Name" />
  <SUISelect T="string" Label="Região" @bind-Value="Model.Region">...</SUISelect>
</SUIFormGrid>
```

In mixed layouts, legacy or outside a SUI RCL, reproduce the structure:

```css
.form-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  align-items: start;
  gap: 1rem;
}

.form-grid > :is(.sui-field, [data-sui-align-field]) {
  min-width: 0;
  align-self: start;
  margin-block: 0;
}

/* Reserve duas linhas quando labels traduzidos puderem quebrar. */
.form-grid .sui-field__label { min-block-size: 2.4em; }

/* Neutralize uma regra válida somente no fluxo vertical. */
.form-grid > .field-group + .field-group { margin-block-start: 0; }

@media (max-width: 44rem) {
  .form-grid { grid-template-columns: minmax(0, 1fr); }
  .form-grid .sui-field__label { min-block-size: auto; }
}
```

For MudBlazor, apply the same idea to wrapper `.mud-input-control` and `.mud-input-label`. Do not use `transform`, negative margin or `id` adjustment: these corrections break with translation, zoom, helper and error.

## Instrumentation

Mark each container whose direct children form a line of fields. `SUIFormGrid` already issues that mark; do not duplicate it:

```html
<div class="form-grid" data-sui-align-row>
  <label class="field-group">...</label>
  <label class="field-group">...</label>
</div>
```

The auditor recognizes direct children `.field-group`, `.sui-field`, `.mud-input-control` or `[data-sui-align-field]`. In each field, it searches SUI/Mud/HTML labels and SUI/Mud/HTML controls. When a component creates an additional wrapper, check the wrapper with `data-sui-align-field`; for marketup out of these patterns, use `data-sui-field-label` and `data-sui-field-control`. The auditor shall identify the field by `id` of wrapper/controle; when none exist, use `data-sui-align-name="nome-estável"` to produce useful evidence.

`data-sui-align-*` is instrumentation, should not be used to compensate for CSS.

## Gate in browser

Inject `scripts/audit-field-alignment.js` into the rendered page and run:

```js
const report = SUIAlignmentAudit();
if (!report.pass) throw new Error(JSON.stringify(report.failures, null, 2));
```

With Playwright/Puppeteer, load the file by `addScriptTag({ path })` and turn the call above in `page.evaluate`. For an unmarked screen, inform `containerSelector`, `fieldSelector` and, if necessary, label and control selectors. Example:

```js
SUIAlignmentAudit({
  containerSelector: ".filters-grid",
  fieldSelector: ":scope > .filter",
  labelSelector: ".filter__label",
  controlSelector: ".filter__control",
  tolerance: 2
});
```

By default, `requireContainers`, `requireComparisons` and `requireControls` are `true`; `requireLabels` is `false` to allow deliberate mixed lines, but missing labels appear in `diagnostics`. Activate `requireLabels: true` when all pairs must have a visible label.

The report includes containers, measured fields and `pairs`: each approved or failed pair identifies the two fields and their deltas by dimension (`field`, `label` or `control`) and metric (`top`/`height`). Don't just accept the boolean; register `comparisons` and the pairs measured in the gate evidence. Consider the approved audit only when `pass === true`, `comparisons > 0` and the expected diagnoses are explained in:

1. viewport desktop;
2. last viewport still horizontal;
3. supported languages with the largest realistic label;
4. normal state and state with helper/erro validation.

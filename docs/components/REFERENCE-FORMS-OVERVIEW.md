# Forms

Family: `SUITextField<T>`, `SUINumericField<T>`, `SUIDateField`, `SUISelect<T>`, `SUIAutocomplete<T>`, `SUIFileUpload`, `SUIChoiceCard<TValue>`, `SUICheckbox`, `SUISwitch` and `SUISwitchButton`. `SUIFormGrid` organizes equivalent fields in columns.

## Localised date

`SUIDateField` replaces `input type="date"` when the calendar needs to follow the theme and culture of the application. The value is `DateOnly?`; the presentation, mês/dia names and popover actions use `Culture` or, when omitted, `CultureInfo.CurrentUICulture`:

```razor
<SUIDateField Label="Cadastro inicial"
              Name="registeredFrom"
              @bind-Value="Model.RegisteredFrom" />
```

The calendar uses a non-modal `dialog` in the top layer, closes by clicking off and accepts arrows, Home/End, PageUp/PageDown, Enter, Space and Escape. `Min`, `Max`, `Required`, helper and error preserve the same controlled contract as the other fields. The value sent by `Name` remains ISO (`yyyy-MM-dd`), regardless of the visible format.

## Checkbox

`SUICheckbox` keeps the contract controlled `Value`/`ValueChanged` on a native checkbox, with visible focus, accessible name and minimum target of 44px on views touch:

```razor
<SUICheckbox Value="_selected"
             ValueChanged="OnSelectedChanged"
             AriaLabel="Selecionar provider" />
```

## Layout horizontal

Use `SUIFormGrid` when two or more SUI fields share a line:

```razor
<SUIFormGrid Columns="2" LabelLines="2">
    <SUITextField TValue="string" Label="Nome público" @bind-Value="Model.Name" />
    <SUISelect TValue="string" Label="Região" @bind-Value="Model.Region">
        ...
    </SUISelect>
</SUIFormGrid>
```

The primer applies `minmax(0, 1fr)` columns, aligns children at the top, reserves equivalent height for labels and stacks in a column to `44rem`. It also emits `data-sui-align-row`, allowing the geometric auditor of the skill valve labels and rendered controls. Use `data-sui-align-field` only in additional wrappers that hide the real field of the direct child.

`Columns` accepts 1–4, `Spacing` uses the `--sui-space-0`–`6` scale and `LabelLines` reservation 1–3 lines. Values outside the limits are normalized. Set `StackOnMobile="false"` only when there is evidence that columns are still usable in narrow viewport and 200% zoom.

## Options with `SUIChoiceCard`

`SUIChoiceCard<TValue>` reserves icon columns and final content only when `IconContent`, `TrailingContent` or the default indicator are actually rendered. No icon, title and description occupy the entire main column. Long texts break line instead of being truncated. Icon, textual block and indicator remain vertically centered on the card, including when there is description.

Options of the same group should share `Name`. Use `Description` for decision-making only and maintain `ShowSelectionIndicator="true"` when there is no other `TrailingContent` that communicates the selected state.

## Value and validation contract

Fields remain controlled by `Value`/`ValueChanged` without inheriting `InputBase<T>`. Within `EditForm`, a value expression associates the field to `EditContext`: changes notify the form and the first message of the validator appears in the field. `@bind-Value` provides `ValueExpression` by binding Razor; with explicit callbacks, pass `ValueExpression="() => Model.Name"`. `SUIChoiceCard` uses `SelectedValueExpression` with `@bind-SelectedValue`.

```razor
<EditForm Model="Model" OnValidSubmit="SaveAsync">
    <DataAnnotationsValidator />
    <SUITextField TValue="string" Label="Nome" @bind-Value="Model.Name" />
    <SUINumericField TValue="int" Label="Tentativas" @bind-Value="Model.Attempts" />
    <SUIButton ButtonTypeValue="SUIButtonType.Submit">Salvar</SUIButton>
</EditForm>
```

The model and its validator define rules such as `[Required]` and `[Range]`. `Required` on control alone does not replace the model rules. Parsing errors of texto/número fields enter `ValidationMessageStore` and prevent valid submission. `Min`/`Max` numbers only generate HTML attributes when provided. `Invalid` and `ErrorText` remain available for external validation; outside `EditForm`, the component remains controlled.

This integration changes notifications and messages from fields with expression already used in `EditForm`; review consumers who combine manual validation and DataAnnotations to avoid duplicate messages.

All fields produce stable IDs and ARIA associations of label, helper and error. See the [Select](REFERENCE-FORMS-SELECT.md) specific contract.

## Remote Search

`SUIAutocomplete.SearchFuncAsync` receives `(texto, cancellationToken)` and has priority over legacy `SearchFunc` callback. Send the token to your HTTP client. The component cancels the previous search and ignores obsolete results; legacy callback remains compatible, but does not receive token.

### SUITextField Help

Help text uses 92% token `--sui-fs-caption` and the spacing of the field itself, without additional upper margin. In the default theme, this corresponds to approximately 11 px and 4 px between textbox and help. The adjustment belongs to the CSS isolated from the component; label, value, error messages and association `aria-describedby` maintain their contracts.

### Immediate update and mouse wheel

`SUINumericField<T>` accepts `Immediate="true"`, such as `SUITextField<T>`: Convertible values are published in `ValueChanged` for each `input` event without expecting blur. The default remains `false` (`change` event). The blur does not repeat callback when Immediate is active. Unable types accept empty field; entries that cannot be converted keep the last value and follow field validation.

`ChangeOnWheel="true"` enables incremento/decremento by wheel only in focused and enabled field. Uses `Min`, `Max` and `Step` natives; `Step="any"` does not increase. Do not capture gestures with Ctrl/Meta (zoom). The default is `false`: it does not install the wheel's own treatment, preserving the browser's behavior. Each step publishes for the same event contract, including when Immediate is disabled.

```razor
<SUINumericField TValue="int" Label="Espaçamento" @bind-Value="spacing"
                 Min="2" Max="6" Immediate ChangeOnWheel />
```

Immediate does not add debounce or remote save: the application decides what to run in ValueChanged. The theme editor publishes values within the configured track, allowing you to enter intermediate values without rewriting the field.

## Field States and Slots

- `WarningText` (`SUITextField`, `SUINumericField`, `SUISelect`): warning that does not block. Uses the error rhythm with the warning tone, enters the `aria-describedby` and never defines `aria-invalid`.
- `LabelContent` / `HelperContent`: markup on the label and helper (e.g. `<code>`), on the same slot and with the same `Label`/`HelperText` ids.
- `Optional` + `OptionalText` (default "(optional)"; also in `SUIDateField`: secondary marker inside the label, instead of the consumer editing the label text.
- `SUITextField Monospace="true"`: ids, tokens, URIs e JSON (`Multiline`) em `--sui-font-mono`, sem spellcheck.
- `SUITextField Suggestions="@scopes"`: suggestions by native `datalist`; the text remains free.
- `SUINumericField Suffix="min"`: drive inside the field, announced by `aria-describedby`.
- `SUICheckbox HelperText="…"` (or `HelperContent`) describes the option without switching to `SUISwitch`; `ChildContent` accepts markup label.
- `SUISwitchButton` exposes `aria-pressed`; `FullWidth="false"` adjusts the width to the content.
- `SUIChoiceCard` with `Href` or `OnClick` becomes an action card (link/botão with chevron), without radio, for "choice and follow" lists.

```razor
<SUITextField TValue="string" Label="Redirect URI" Monospace="true" @bind-Value="Model.Uri"
              WarningText="@(Model.Uri?.StartsWith("http:") == true ? "Sem HTTPS." : null)" />
<SUINumericField TValue="int" Label="Validade" Suffix="min" Optional="true" @bind-Value="Model.Ttl" />
```

## Icons on selector

`SUISelect.StartIcon` displays a fixed icon before the value. `SUISelectItem.Icon` displays the option icon in both the menu and the selected value. Both accept reliable `SUIIcon` or SVG names; do not provide marketup of users. `IconColorValue` (`SUIColor`, `Inherit` standard) color only the icon. Icons are decorative and do not replace the accessible textual label. No icon, no space is reserved. Changes in the icon/color of an option update the visible selection.

```razor
<SUISelect TValue="string" Label="Áudio" StartIcon="phone" IconColorValue="SUIColor.Success" @bind-Value="audio">
    <SUISelectItem Value='@("system")' Icon="settings" IconColorValue="SUIColor.Info">Padrão do sistema</SUISelectItem>
    <SUISelectItem Value='@("custom")' Icon="volume">Áudio personalizado</SUISelectItem>
</SUISelect>
```

### Field geometry per application

`--sui-field-height` (`var(--sui-control-h-md)` standard) controls text, number, autocomplete, date and select without changing the height of the buttons. `--sui-field-padding-inline` (`var(--sui-space-3)` standard) controls its lateral indentation. `--sui-fs-field` defines the value typography. Set the tokens in the theme loaded after SUI. Multiline maintains automatic height and its own minimum size; adornos/limpeza reserve space on the corresponding side.

Consumer Sufficit.Blazor adopts 44px, 12px and 0.875rem respectively, adapting legacy fields of a line to the same tokens. Library standards for other consumers remain compatible.

`SUISelect.StartIcon` puts the fixed icon at the beginning; `EndIcon` puts it after value, before arrow. Both use `IconColorValue` and are decorative. `SUISelectItem.Icon` remains next to the text of the option, including the selected value. To change the position, pass the icon only to the desired parameter.

## File Selection

`SUIFileUpload` keeps the native selector accessible, with SUI appearance. Use `@bind-Value` (`IBrowserFile?`); set `null` also cleans native input. `Label`, `ChooseText`, `EmptyText`, `HelperText`, `ErrorText` and `FileTooLargeText` allow you to adapt the texts. `Disabled` blocks the selection. `Accept` is a suggestion to the browser; `MaxFileSize` rejects larger files in client and notifies `ValueChanged(null)`. The server must repeat the validation. The selection does not open streams or sends files. The consumer decides when to confirm, call `OpenReadStream` with its limit and send the content.


## Form and rules typed

`SUIForm` combines DataAnnotations (`Model` or `EditContext`) with `SUIValidatedField<TValue>` rules. `ValidateAsync()` updates `IsValid` and shows errors without running business action. The native submit calls `OnValidSubmit` only when all rules pass; `OnInvalidSubmit` receives invalid attempts. `IsValidChanged`/`IsTouchedChanged` allow reflecting the state in the actions.

The validator field observes `Value`, `Required`/`RequiredText`, `Disabled`, `Validator` and `AsyncValidator`. Your `ChildContent` gets the error to provide the `ErrorText` of the SUI control. The rules don't change the model. Asynchronous rules receive cancellation and old results do not replace the current state; discard the component cancels the validation. Each form isolates your record.

`SUITextField` supports native controls editable with `InputType="date"` (`DateOnly`, `DateTime` and nullable versions) and `InputType="time"` (`TimeOnly`, `TimeSpan` from zero to less than 24 hours, including nullable). The value in the DOM is ISO, independent of culture; dates do not pass through UTC and an `DateTime` edited back at midnight with `Kind=Unspecified`. Timetables have millisecond accuracy in the native control. Clear a nullable returns null; invalid values do not update the template and participate in EditContext validation. For a custom SUI calendar, continue using `SUIDateField`. Input `range` conserves the
Invariable numerical conversion, and `min`/`max`/`step` follow native attributes.

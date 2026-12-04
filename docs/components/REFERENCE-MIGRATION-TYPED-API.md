# Typed API Migration

The `object`/`string` bridges were **removed** bridges in the API cleaning release (2026-09-11, `2.26.911.x` line). Only typed parameters exist:

| Bridge removed | Current parameter |
| --- | --- |
| `Color`, `IconColor` | `ColorValue`, `IconColorValue` (`SUIColor`) |
| `Variant` | `VariantValue` (`SUIVariant`) |
| `Size`, `IconSize` | `SizeValue`, `IconSizeValue` (`SUISize`) |
| `ButtonType` | `ButtonTypeValue` (`SUIButtonType`) |
| `Edge` | `EdgeValue` (`SUIEdge`) |
| Alert `Severity`, Badge `Tone` | `ToneValue` (`SUITone`) |

Affected components: `SUIButton`, `SUIIconButton`, `SUILoadingButton`, `SUIChip`, `SUITimelineItem`, `SUIProgressLinear`, `SUISwitch`, `SUICheckbox`, `SUIAlert`, `SUIStatusBadge`. Visual patterns have not changed: an `SUIButton` without `ColorValue` continues `Primary`, an `SUIIconButton` without `VariantValue` continues `Text`, an `SUIAlert` without `ToneValue` continues `Info`.

Mapping of old string values for `SUITone`: `"success"` → `SUITone.Success`, `"warning"` → `SUITone.Warning`, `"danger"` and `"error"` → `SUITone.Danger`, `"info"` → `SUITone.Info`, any other → `SUITone.Neutral`. When the tone arrives as an API string, convert to the consumer (a five-line `SUITone Parse(string)` function) and keep the string to the CSS classes themselves.

Search to locate old call sites (review in context):

```bash
rg -n '<SUI(Button|IconButton|LoadingButton|Chip|TimelineItem|ProgressLinear|Switch|Checkbox|Alert|StatusBadge)\b[^>]*\s(Color|IconColor|Variant|Size|IconSize|ButtonType|Edge|Severity|Tone)=' --glob '*.razor'
```

`SUISelectItem.Value` remains `object` on purpose: the Razor item is non-generic and records its value in the parent `SUISelect<T>`, which makes the comparison in the `T` type.

`SUIAlert.CloseIconClicked` has been replaced by `OnClose`. `SUIItem` uses `Xs`, `Sm`, `Md`, `Lg`, `Xl` (before tiny).

Adapters for third-party visual libraries do not enter the base components; If still needed, they should be in a separate legacy pacote/camada.

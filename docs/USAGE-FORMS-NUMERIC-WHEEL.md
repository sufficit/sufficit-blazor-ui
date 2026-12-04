# Configurable mouse and keyboard in numerical fields

`SUINumericField` separates input accuracy (`Step`) from mouse wheel increments (`WheelStep`), keyboard arrows (`ArrowKeyStep`) and clickable arrows (`SpinnerStep`). The `ChangeOnWheel` and `ChangeOnArrowKeys` permissions are independent and do not block clickable buttons.

```razor
<SUINumericField TValue="decimal" Step="0.01" Min="50" Max="2500"
                 ChangeOnWheel="@AllowWheel" WheelStep="@Increment"
                 ChangeOnArrowKeys="@AllowArrows" ArrowKeyStep="@Increment"
                 SpinnerStep="@Increment"
                 Immediate @bind-Value="Amount" />
```

- `WheelStep` is optional. Without it, existing behavior continues using `Step`.
- With `WheelStep`, `ChangeOnWheel=false` also blocks the native wheel increment without removing focus.
- Changes of these parameters update the same field immediately, without recreating it.
- The increment is symmetrical and preserves the decimal part: `360,37 + 10 = 370,37`.
- `ChangeOnArrowKeys` is true by default. False blocks only ArrowUp/ArrowDown, not typing, Tab or horizontal navigation.
- Without `ArrowKeyStep`, enabled arrows maintain native `Step` behavior. With it, they use the specific increment. The billet application passes the same value to WheelStep and ArrowKeyStep.
- Typing continues using `Step` accuracy; the increments do not impose multiples to the value typed.
- `SpinnerStep` adds SIU clickable arrows instead of natives. Uses the jump configured even with roda/teclado disabled. Null preserves the native spinner. `IncreaseText`/`DecreaseText` allows you to locate accessible labels. Clicks respect Disabled, readyly, disabled fieldset and Min/Max; Enter/Espaço activate the buttons. Jump configuration should not depend on the two switches.
- Scrolling only changes a focused and enabled field. Ctrl/Meta are not intercepted; empty values are not filled automatically. Min/Max are respected.
- This component does not persist preferences. The application is responsible for loading and saving your settings.

Executable example: `?component=SUINumericField` catalog. Regressions: `NumericWheelSettingsTests` and `ShowcaseBrowserTests.MoneyWheel` (four independent combinations on desktop and mobile, live configuration exchange, limits and pennies preservation).

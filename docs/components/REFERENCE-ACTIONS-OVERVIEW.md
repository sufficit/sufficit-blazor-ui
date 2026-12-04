# Actions

`SUIButton`, `SUIIconButton`, `SUILoadingButton` and `SUILink` preserve native HTML: button when there is no `Href`, anchor when there is navigation. Disabled state does not fire callback; external links receive `noopener noreferrer` by default.

Use `ColorValue`, `VariantValue`, `SizeValue`, `ButtonTypeValue` and, on the icon button, `EdgeValue`. The old parameters without suffix accept `object` only as obsolete bridge up to v2. Critical targets pass to 44 px in viewport touch without changing desktop density.

For actions with icon and text, use `StartIcon` or `EndIcon` instead of manually positioning an SVG next to the content. The button aligns text and frame of the icon by the center, without artificial displacements; this also applies during the loading state.

## Alignment and long content

`SUIButton` maintains centralized content by default. Use the public property `Style="justify-content:flex-start;text-align:start"` for menu actions, or `justify-content:space-between` when the content has text and a side indicator. The button wrapper inherits this alignment, grows with `FullWidth` and allows for long word wrap. No need to select `.sui-btn__label` from the consumer.

## Proportion and filling

`SizeValue="SUISize.Large"` increases altura/padding and conserves `FsButton` such as Medium. The SUIButton automatic icon uses 1,25em; `IconSizeValue` continues to allow explicit button independent size. SUIIconButton limits the automatic design to 1,5em without changing the scale of the isolated SUIIcon component. SUILoadingButton follows the same button typography.

Filled maintains opaque filling with discrete gradient: 500 weight, 1,25×`--sui-radius` radius, 1 shadow and subtle edge derived from action and its contrast. Soft keeps the alternative tonal bottom. The display tone is set by `PrimaryAction`; the library respects the colours of each consumer.

### Automatic organisation

Group actions in `<SUIStack Row Wrap>`: the container distributes the space between buttons and breaks lines according to the available width. For multiple groups, use an external `<SUIStack Spacing="4">` stack; thus the space between groups remains independent of the number of buttons or lines. The copyable example of SUIButton demonstrates this composition, including with long label. Avoid individual margins on the buttons.

Filled uses discrete vertical gradient derived from the theme action color; hover and active keep this finish. The window Sufficit palette retrieves the orange `#c2410c`.

## Copy to clipboard

`SUICopyToClipboard` places `Text` (required) in the clipboard and warns by `ISUISnackbar`: `SuccessMessage` or "`Title` copied to the clipboard."; `ErrorMessage` failure (default "Error when copying") followed by the first line of the motive. Without `ChildContent`, it renders a small `SUIIconButton` whose accessible name is `AriaLabel` or "Copy `Title`". With `ChildContent`, wrapper is a semantically transparent `span` without role or tabindex; the click goes up from the child, and keyboard access is his responsibility — involve a real button. `FullWidth` stretches the wrapper.
The component imports its own ES module on demand: uses `navigator.clipboard` in safe context and drops to `textarea` + `execCommand("copy")` out of it. The warning only appears if there is an `SUISnackbarHost` at the root.

## Spinner, focus, and icons by name

`SUIButton` and `SUIIconButton` only show automatic spinner when `OnClick` remains pending after `LoadingDelay` ms (300 standard); Negative shuts down). Synchronous or short handlers — a navigation toggle — no longer blink. `Loading="true"` forces the state. `StartIcon`/`EndIcon`/`Icon` accept the name of `SUIIcon` (`"arrow-left"`, `"trash"`) and the SVG constants of `SUIIcons`. `SUIIconButton.FocusAsync(preventScroll)` allows two toggles to focus on each other.

`AutoLoading="false"` shuts down the auto spinner (the repeat click remains blocked while the handler runs) — use in handslers waiting for the user as the result of a dialogue. When loaded, the spinner occupies the center of the button and the label becomes transparent, keeping width and name accessible.

# SUISelect

`SUISelect<T>` is controlled by `Value`/`ValueChanged`; options are declared as `SUISelectItem`. `Label`, `HelperText`, `Invalid` and `ErrorText` build the full ARIA contract. Set `Id` when external tests or links require a predictable identifier.

Keyboard: ArrowUp/Down opens and navigates, Home/End jump, Enter/Space select, Escape closes and Tab moves to the next control. The menu uses Popover API and is not overflowed. `MenuWidth`/`MenuMaxWidth` accept CSS lengths with viewport guard; the JS module applies them via CSOM when opening (insurance under strict CSP, without `style` attribute).

The `SUISelect.razor.js` module positions the popover, cancels only the keys that the listbox has and removes listeners/ResizeObserver in the layout. Relative import works in root and PathBase; do not add `<script>`.

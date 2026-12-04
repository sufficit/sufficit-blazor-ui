# Escape on selectors within dialogs

The SUI host lets Escape reach the selector when there is an open popover within the dialog. The next key can close the dialog according to the host options. Behavior avoids discarding the draft when closing an open calendar.

The library suite passed with 1.246 tests. The consumer fixture of tokens confirmed that Escape closes the calendar without closing the generation and that the same shortcut closes the dialogue without open selector. Correction is in the library code. The publication NuGet follows the release pipeline.

# Dialog recovery after Blazor Server circuit loss

The catalog now exercises three real connection-loss paths with stacked
`SUIDialogHost` dialogs. The browser test closes the native SignalR WebSocket
and temporarily blocks new SignalR requests.

- A short interruption reconnects to the same circuit. Escape closes the
  confirmation and the editor in order, restores focus to both openers, and
  releases the page scroll lock.
- When only the original circuit has expired, Blazor resumes from persisted
  state in the same browser document. The page component gets a new instance,
  the old dialogs are gone, and a new dialog can open and close with Escape.
  The page can scroll after that dialog closes.
- When the server has evicted both the disconnected circuit and its
  persisted state, the catalog reloads. The old dialogs are gone and a new
  dialog opens and closes normally. The test uses a mouse wheel on a
  scrollable page to verify that the document can scroll.

The catalog uses short retention periods for the two expiry stages. During
investigation, allowing only the disconnected circuit to expire exercised
ASP.NET Core's persisted-state resume rather than its reload path. The
browser suite now waits for both retention periods before reconnecting in the
expiry case. The runtime library and its public API required no changes.

The three recovery cases and three existing dialog regressions passed on
Chromium, Firefox, and WebKit. The Release component suite passed 1,530
tests, and the catalog check compiled all 86 examples. These results cover
the local Interactive Server catalog.

The [first hosted WebKit run](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/47289746880/job/144895828810)
rendered the reopened dialog before its keyboard handler was ready. The test
now waits for the dialog to take focus and acquire its scroll lock before
pressing Escape. The same assertions still verify dismissal, focus restoration
and actual page scrolling.

[Browser tests](../../tests/Sufficit.Blazor.UI.BrowserTests/DialogCircuitRecoveryBrowserTests.cs)
· [Catalog host](../../samples/Sufficit.Blazor.UI.Catalog/Program.cs)

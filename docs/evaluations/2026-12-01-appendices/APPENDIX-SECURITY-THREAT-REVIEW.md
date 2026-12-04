# Sufficit.Blazor.UI — security and JavaScript-interop audit

- Repository: `/mnt/sufficit/sufficit-blazor-ui`, revision `01f6953`
- Date: 2026-12-01
- Method: read-only source review. Every finding below was traced through the code path by reading it. Nothing was built, executed or tested (another process owns that), so browser-side behaviour is derived from the code and from platform semantics, and is flagged where it was not observed.
- Sources read: all 17 `.razor.js` modules plus `wwwroot/sui-style.js` and `wwwroot/Sufficit.Blazor.UI.lib.module.js`; all C# under `Services/`, `Utilities/`, `Themes/`; every `.razor`/`.cs` that renders raw markup, splats attributes or does interop; `.github/workflows/*`, `.github/dependabot.yml`, `scripts/*`, `package.json`, `package-lock.json`, all `*.csproj`, `Directory.*.props`, `eng/`.
- Not used as truth: README, `docs/`, DESIGN.md, PRODUCT.md, CHANGELOG.md, AGENTS.md, `skills/`. XML doc comments were treated as claims and compared with the code.
- One fact comes from outside the repo: the GitHub repository settings were read through `gh api` (read-only) to check release gating. It is marked where used.

Paths are relative to `/mnt/sufficit/sufficit-blazor-ui/`.

## Summary

| # | Severity | Area | Finding |
|---|----------|------|---------|
| F1 | High | Delivery | A `v*` tag publishes to NuGet.org with no human gate, no branch restriction, and with the workflow taken from the tagged commit |
| F2 | Medium | Server state | `static event` in `SUINavGroup` couples every Blazor Server circuit in the process |
| F3 | Medium | Injection | `SUIIconMarkup` accepts `url(...)` in presentation attributes and does not account for HTML character references; the "cannot fetch a remote resource" claim does not hold |
| F4 | Medium | Interop | Nine components call JS from `OnAfterRenderAsync` with no exception handling and no disposed guard; two JS entry points dereference a possibly-null element |
| F5 | Low | Interop | Document-level capture listeners (dialog, drawer, date field) have no self-healing when the .NET side disappears without running disposal |
| F6 | Low | Injection | `sui-style.js` trusts any `data-sui-style` in the document and validates with a deny list weaker than the C# side |
| F7 | Low | Defaults | Global CSS reaches outside the `.sui-*` namespace (`:root { overflow-wrap: anywhere }`, `.theme-dark`, `body:has(...)`) |
| F8 | Low | Injection | `SUILoadingButton` anchor: `target` without `rel`, and `href` kept while disabled/loading |
| F9 | Low | Injection | Attribute splatting order is inconsistent; a splatted `id` silently breaks `SUIContextMenu`; `SUINavLink` has three attribute bags |
| F10 | Low | Injection | `Href`/`Src`/`Source`/`NavigateTo` pass any URL scheme through |
| F11 | Low | Delivery | Hand-maintained `?v=N` cache busting on 3 of 17 modules, with one cross-file literal that must match |
| F12 | Low | Supply chain | No NuGet lock file, floating SDK/Node, unlocked transitive tree for `npx lighthouse`, package validation has no allow list |
| F13 | Info | Docs vs code | Three comment/code disagreements (`AddUrl` data URIs, `SUIStat` comment, `SUIIcon.Name` doc) |
| F14 | Info | Misc | `SUIArtwork` static id counter, tooltip style channel outside the allow list, theme writer accepts `!important`, clipboard error text |

No Critical finding. No script-execution path was found that does not require the consumer to hand attacker-controlled data to a parameter.

---

## Findings

### F1 — High — A tag is the only thing between a commit and every consumer

**Where**
- `.github/workflows/publish.yml:12-13` (trigger `push: tags: ["v*"]`)
- `.github/workflows/publish.yml:71-84` (gates reused from the same ref)
- `.github/workflows/publish.yml:86-95` (`environment: production`, `id-token: write`)
- `.github/workflows/publish.yml:146-158` (OIDC login, push)
- `.github/workflows/publish.yml:126-128` (the workflow itself states that every consumer on `2.*` receives a stable tag on next restore)

**What the code does**
Any push of a tag matching `v*` runs the gates from `build.yml` and then mints a NuGet Trusted Publishing credential and pushes. The only non-code gate declared is `environment: production`.

**What the repository settings are** (read through `gh api` on 2026-12-01, not from the repo):
- `environments/production`: `protection_rules: []`, `deployment_branch_policy: null`.
- `rulesets`: empty. Tag protection: none.
- `branches/main/protection`: `required_status_checks: null`, `required_pull_request_reviews: null`, `enforce_admins: false`.

So the environment is a label, not a gate.

**Why it matters**
1. The tag does not have to point at a commit on `main`. Nothing in `publish.yml` checks ancestry.
2. On a tag push GitHub runs the workflow file from the tagged commit. NuGet Trusted Publishing binds to repository + workflow file name (the header comment at `publish.yml:5-10` says so), not to its content. A tag on a commit whose `publish.yml` has the `needs: gates` line removed still gets a valid credential.
3. Consumers float on `2.*` (stated at `publish.yml:126-128`), so a published stable version reaches them at next restore without any action on their side.

**Scenario**
A credential or automation with push scope on this repository (a collaborator token, a CI bot, an agent with write access) pushes `v2.26.1201.2359` pointing at a commit that never went through `main`. Roughly twenty minutes later the package is on NuGet.org and every application that restores with `2.*` builds with it. NuGet.org versions cannot be deleted (the csproj comment at `src/Sufficit.Blazor.UI.csproj:19-23` records that this already happened once with accidental SemVer versions).

**Precondition, stated plainly**: write access to the repository. This is not exploitable by an outsider.

**Remedy (design level)**
- Make the environment a real gate: required reviewer on `production`, plus a deployment tag policy restricted to `v*`. This is where the credential is minted, so it is the one control a modified workflow file cannot remove.
- Add a tag ruleset restricting who can create `v*`.
- In `publish.yml`, before login: `git merge-base --is-ancestor "$GITHUB_SHA" origin/main` after a full-depth fetch, failing otherwise. This is defence in depth only, because the file comes from the tagged commit.
- Trade-off: a required reviewer turns a one-command release into a two-step one. For a package with floating consumers that is the intended cost.

Related, smaller: the publish job re-packs instead of publishing the artifact the gates inspected (`publish.yml:135-143` versus `build.yml:128-136`). Both run `validate-package.sh` and the build is deterministic (`src/Sufficit.Blazor.UI.csproj:36`), so this is acceptable, but there is no provenance attestation or SBOM tying the published nupkg to the run.

---

### F2 — Medium — `static event` shared by all circuits

**Where**
- `src/Components/Navigation/SUINavGroup.Rail.cs:42` — `private static event Action<SUINavGroup>? RailFlyoutOpened;`
- `src/Components/Navigation/SUINavGroup.Rail.cs:50-55` — `OpenFlyout()` invokes it
- `src/Components/Navigation/SUINavGroup.Rail.cs:85-95` — handler mutates the receiving instance
- `src/Components/Navigation/SUINavGroup.razor.cs:31` — every `SUINavGroup` subscribes in `OnInitialized`, rail or not, nested or not
- `src/Components/Navigation/SUINavGroup.razor.cs:81-85` — unsubscribe in `DisposeAsync`

**What the code does**
The event is process-wide. On Blazor Server (and during server prerendering) every nav group of every connected user is in one invocation list. When any user's pointer enters a rail trigger, `OpenFlyout()` runs `OnAnotherRailFlyoutOpened` on every other group in the process, synchronously, on the hovering user's circuit thread.

**Failure scenarios**
1. Cross-user interference: user A hovers a rail icon; user B's open flyout closes (`_flyoutOpen = false; InvokeAsync(StateHasChanged)` at `Rail.cs:93-94`). No data crosses, but one user's input changes another user's UI.
2. Off-dispatcher mutation: lines `90-93` write `_flyoutCloseCts`, `_pointerWithinRail`, `_pointerWithinFlyout`, `_flyoutOpen` of a component that belongs to another circuit, from a thread that is not that circuit's synchronization context. Only the `StateHasChanged` is marshalled. Those fields are also written by the owner's own event handlers, so this is a data race.
3. Fault propagation: `_flyoutCloseCts?.Cancel()` at line `90` on an instance that is concurrently in `DisposeAsync` (`razor.cs:95-96` disposes the CTS) can throw `ObjectDisposedException`. The exception surfaces in the hovering user's event handler, which on Blazor Server terminates that user's circuit. The window is narrow, but it is cross-user.
4. Cost: each hover is O(number of nav groups in the process), not O(groups on the page).

On WebAssembly there is one user per process and none of this applies.

**Remedy**
Replace the static with a per-layout coordinator, the same shape the file already uses for accordions (`SUINavAccordionScope`, `razor.cs:281-303`): a small object cascaded by the rail host (or registered scoped in `AddSufficitUI`), holding the "currently open group". Lands in `SUINavGroup.Rail.cs` plus whichever component cascades `SufficitRailMode`. Trade-off: rail groups rendered outside a host that cascades the coordinator need a fallback (a scoped service covers that with no markup change).

A guard worth adding to the test suite: fail on any `static event` or non-readonly `static` field in `src/` outside an allow list.

---

### F3 — Medium — Icon validator lets a fragment fetch a remote resource

**Where**
- Claim: `src/Components/DataDisplay/SUIIconMarkup.cs:6-7` ("cannot introduce script or fetch a remote resource") and `:249` ("No attribute on a drawing element legitimately carries a scheme").
- Code: `src/Components/DataDisplay/SUIIconMarkup.cs:228-252` (`IsSafeAttributeValue`), allow list at `:57-68`.
- Tests: `tests/Sufficit.Blazor.UI.Tests/IconInjectionTests.cs:14-34` — the hostile list covers `url(` only inside `style`.

**What the code does**
- `url(` is rejected only when the attribute is `style` (`:239-247`).
- For every other attribute the only value checks are: no `<`, `>`, control characters (`:230-231`), and no `javascript:` / `data:` substring (`:250-251`).
- `fill`, `stroke`, `mask`, `clip-path` are in the allow list (`:61-62`).
- `&` is not rejected and the value is never entity-decoded before it is inspected.

Two consequences, both verified by reading the validator:

(a) Plain bypass. `<path d="M0 0" mask="url(https://attacker.test/p.png)"/>` and `<path d="M0 0" fill="url(//attacker.test/x.svg#g)"/>` pass `IsSafe`: the element and attributes are allowed, the value has no `<`/`>`/control character, and contains neither `javascript:` nor `data:`.

(b) Encoded bypass of the `style` rules. The checks at `:243-246` look at the raw text, but the HTML parser decodes character references in attribute values afterwards. `style="cursor:&#117;rl(https://attacker.test/c.png),auto"` contains no literal `url(`, `@` or `\`, passes, and reaches the DOM as `cursor:url(...)`. The same applies to `&#64;` and `&#92;`.

**Impact**
An outbound request to a host chosen by whoever controls the icon string, issued when the icon renders (or on hover, for `cursor`). That discloses the viewer's IP address, user agent, time and origin. No script execution: the element allow list, the `on*` rejection and the `#`-only rule for `href` hold. Whether a given engine actually issues the request for each property differs by browser and was not observed here; a `Content-Security-Policy` with `img-src`/`default-src` restricted would block it.

**How much this matters**
The parameter is typed `string` and documented as accepting markup, so a consumer must route untrusted data into it. But that is exactly the case the validator exists for: its own remarks (`:15-19`) describe an `icon` column in a database as the threat. So this is a gap in a control that is relied upon, not a consumer misuse.

**Remedy**
- In `IsSafeAttributeValue`: reject `&` outright (no icon in a path-data set needs a character reference), and apply one rule to all attributes: a value containing `(` must be exactly `url(#id)` for the reference attributes (`fill`, `stroke`, `mask`, `clip-path`), or a known transform function for `transform`/`gradientTransform`. Drop the `javascript:`/`data:` substring test in favour of that.
- Consider removing `style` from the allow list: it is ignored anyway under `style-src-attr 'none'`, which the library otherwise goes out of its way to support.
- Add the cases above to `IconInjectionTests.HostileFragments`.
- Longer term the remarks already name the end state (`:25-27`): a typed icon reference, so that raw markup is an explicit opt-in type rather than a string that happens to start with `<`. Trade-off: a signature change across many call sites.

Minor, same file: `id` and `class` are allowed (`:60`), so a hostile fragment can introduce duplicate ids (DOM clobbering of `getElementById` lookups such as `SUITooltip.razor.js:96`) and pick up arbitrary page classes. Low on its own.

---

### F4 — Medium — Interop in `OnAfterRenderAsync` without failure handling

**Where** (import and first call, no `try`, in the render path)

| Component | Lines | Disposed guard after `await import` |
|---|---|---|
| `src/Components/Overlays/SUITooltip.razor` | 180-192 | no |
| `src/Components/Overlays/SUIPopover.razor` | 112-138 | yes (`_disposed`) but no `try` |
| `src/Components/Overlays/SUIDialogHost.razor.cs` | 46-70 | only at entry |
| `src/Components/Layout/SUIDrawer.razor.cs` | 80-96 | only at entry |
| `src/Components/Forms/SUIDateField.razor.cs` | 203-230 | no |
| `src/Components/Forms/SUISelect.Interop.cs` | 9-56 | no |
| `src/Components/DataDisplay/SUITable.razor.cs` | 166-181 | no |
| `src/Components/Navigation/SUISlidingTabs.razor` | 146-162 | no |
| `src/Components/Navigation/SUINavGroup.razor.cs` | 62-76 | no |

All nine have a `catch` only in `DisposeAsync`.

JS entry points that dereference the element without checking it:
- `src/Components/Navigation/SUISlidingTabs.razor.js:27-28` → `position(root, true)` → `root.querySelector` (`:7`)
- `src/Components/DataDisplay/SUITable.razor.js:1,14` → `root.addEventListener`

**What happens**
On Blazor Server an exception escaping `OnAfterRenderAsync` is unhandled and terminates the circuit. The triggers are ordinary:
- The component is removed between its render and the arrival of the interop call (fast navigation, a conditional that flips). The `ElementReference` resolves to `null` in the browser; `SUISlidingTabs` and `SUITable` then throw a `TypeError`, which returns as `JSException`.
- The module import fails (404 during a rolling deploy, wrong path base, a `script-src` policy that does not cover it).
- `SUINavGroup` caches the import as a `Task` (`Rail.cs:155-158`); a failed import is cached as a faulted task for the lifetime of the component.

When disposal happens during the `await import`, `DisposeAsync` sees `_module == null` and returns (`SUITooltip.razor:196-199` and equivalents); the continuation then stores the module and nobody disposes it. That is a small per-circuit leak of JS object references, not a correctness problem.

**The correct pattern is already in the repository**
`SUIMenu.razor:44-67`, `SUIContextMenu.razor:42-64`, `SUIPopup.razor:42-66`, `SUITabs.razor:141-181` and `SUILoadingButton.razor.cs:16-41` all do it properly: guard after each `await`, release a late module, swallow the disconnect. `SUITabs.razor.js:2,16` validates `root instanceof HTMLElement && root.isConnected`.

**Remedy**
One internal base or helper (for example `SUIInteropComponentBase` with `ImportAsync(path)` and `TryInvokeAsync(...)`) that owns: lazy import, the disposed check after every `await`, catching `JSDisconnectedException`/`JSException`/`OperationCanceledException`, releasing a module that arrives after disposal, and `DisposeAsync`. On the JS side, every exported function starts with the same `instanceof Element && isConnected` guard. Trade-off: swallowing `JSException` can hide real contract bugs, so the helper should log at warning level rather than drop silently.

---

### F5 — Low — Document-level listeners with no self-healing

**Where**
- `src/Components/Overlays/SUIDialogHost.razor.js:71-107` — capture `keydown` on `document`; on Escape it calls `preventDefault`, `stopPropagation` and `dotNetReference.invokeMethodAsync` (`:78-80`) with no `.catch`; on Tab with no focusable it calls `preventDefault` and `dialog.focus()` (`:89-92`).
- `src/Components/Layout/SUIDrawer.razor.js:8-33` — capture `keydown` on `document`; `r.invokeMethodAsync` at `:6` and `:17` with no `.catch`.
- `src/Components/Forms/SUIDateField.razor.js:108-115,139` — capture `pointerdown` on `document`; `invokeMethodAsync('CloseFromJs')` with no `.catch`.
- `src/Components/Overlays/SUIMenu.razor.js:2,20` and `SUIContextMenu.razor.js:2` — strong `Map` keyed by id holding closures over elements.

**What the code does**
Removal of these listeners depends entirely on .NET calling `closeDialog` / `dispose` / `disconnectDateField`. Every C# `DisposeAsync` swallows `JSDisconnectedException` (correct), which means that when the circuit is gone the browser-side cleanup simply does not run. None of the handlers checks `element.isConnected`.

**Scenario**
Any flow where the document outlives the .NET side: a circuit that is evicted and then resumed or replaced without a full reload, or an interactive root torn down while disconnected. If a dialog was open, its `keydown` handler stays on `document` bound to a detached element: Escape is swallowed for the whole page and Tab is redirected to a detached node. The `invokeMethodAsync` calls reject and surface as unhandled promise rejections. Not observed at runtime; it follows from the listener lifetime and is conditional on the host's reconnection behaviour, hence Low.

**Remedy**
One `AbortController` per instance (already the pattern in `SUIContextMenu.razor.js:25-26` and `SUINumericField.razor.js:15`), every `document`/`window` handler begins with `if (!element.isConnected) { controller.abort(); return; }`, and every `invokeMethodAsync` has a `.catch` that aborts the instance. `SUIContextMenu.razor.js:84` and `SUIPopup.razor.js:32` already catch.

By design and fine: `SUILoadingButton.razor.js:21-57` installs three document/window listeners once and never removes them; they are stateless and keyed off a data attribute.

---

### F6 — Low — `sui-style.js` is a second, weaker validator

**Where**
- `src/wwwroot/sui-style.js:23-25` (name pattern and deny-list regex), `:29-42` (parse), `:83-93` (observer on the whole document, `attributeFilter: ['data-sui-style', 'style']`).
- Claim: `:20-21` ("markup injected into the page cannot use the attribute to restyle arbitrary properties") and `src/Utilities/SUIStyleBuilder.cs:19-22` ("Only `--sui-*` custom properties are accepted, on both sides… validated against an allow-list").

**What the code does**
The C# builder uses an allow list of characters and functions (`SUIStyleBuilder.cs:93-108`). The JS side accepts any `--sui-*` name from any element in the document and filters values with a deny list. The deny list blocks `url(` except on `-image` names (`:38`) but does not know about the string form `image-set("https://…")`. "On both sides" is true for the name, not for the value.

**Impact**
Small. The attribute is honoured wherever it appears, so markup that reaches the DOM by another route (a consumer's own `MarkupString`, CMS content) can set any `--sui-*` token on its own subtree: recolour, resize, or point a `-image` token at any http(s) host. It cannot set real properties, cannot use `!important`, `;`, `{}`, `@` or `\`. Someone who can already inject markup has stronger options, which is why this is Low.

**Remedy**
Port the C# allow list to the JS side (same character class, same function list, `url("…")` only for `-image`), so the two cannot drift, and add a shared fixture file that both test suites read. Trade-off: a few hundred bytes in a module that loads on every page.

Related cost, not security: the observer is attached to `documentElement` with `subtree: true` and fires for every `style` attribute mutation in the application. `repair` is a `WeakMap` lookup so the cost is small, but it is a global, always-on observer that a consumer gets by referencing the package.

---

### F7 — Low — CSS that leaves the namespace

**Where** (`src/styles/`, mirrored byte-for-byte in `src/wwwroot/styles/` and bundled into `src/wwwroot/sufficit-ui.css`)
- `sui-foundations.css:215` — `:root { overflow-wrap: anywhere; }`
- `sui-foundations.css:163-165` — dark tokens on `[data-sui-theme="dark"], :root.theme-dark, .theme-dark`
- `sui-shared-app-shell-layout-appbar-drawer-container-main-content.css:93` — `body:has(.sui-drawer--compact…--open) { overflow: hidden; }`
- `sui-shared-snackbar-host.css:43` — `body:has(.sui-pending-changes-bar) .sui-snackbar-host`
- `sui-artwork.css:10,15` — `:where(:has(> .sui-artwork))` positions any parent of an artwork

**What the code does**
The first rule changes an inherited property for the entire host document: every element of the consuming application, SUI or not, wraps long tokens anywhere. The comment above it (`:207-214`) says this is deliberate. `.theme-dark` is an unprefixed class name that any host or third-party stylesheet may already use; an element carrying it gets the whole SUI dark token set.

**Failure scenario**
A host with a table of fixed-width identifiers, or a third-party widget that relies on `min-content` sizing, changes layout when the SUI stylesheet is linked, with nothing in the markup pointing at SUI.

**Remedy**
Move the wrap policy to `.sui-root` (the provider wrapper already exists, `SUIThemeProvider.razor:6`) and to the body-level portals; rename the hook to `.sui-theme-dark` with the old name kept for one release. Consider wrapping the bundle in `@layer sui` so host rules win without specificity fights. Trade-off: hosts that came to depend on the global wrap policy need the class on their root.

Everything else checked is clean: a scan of every selector in `src/styles` and the component `.razor.css` files found no element selector, no reset, and no unprefixed class other than the ones above; all 13 `@keyframes` are `sui-` prefixed; there is no `@font-face`, no remote `@import`, no `url()` to another origin.

---

### F8 — Low — `SUILoadingButton` rendered as a link

**Where**: `src/Components/Actions/SUILoadingButton.razor:26-30`

**What the code does**
- `target="@Target"` with no `rel`. `SUIButton.razor:23,114-122`, `SUIIconButton.razor:26` and `SUILink.razor:35-38` all default to `noopener noreferrer` when a target is set; this one does not.
- While `Disabled || IsLoading`, `href` stays in the DOM and only `@onclick:preventDefault` blocks it. `SUIButton.razor:23` removes `href` in the same state.

**Scenario**
Current browsers imply `noopener` for `_blank`, so the first point mainly leaks the referrer and matters for named targets. The second is functional: middle-click, "open in new tab", and any click before the interactive runtime attaches (static SSR, prerender) still navigate a link that is presented as disabled or busy.

**Remedy**: share the anchor rendering with `SUIButton` (one internal fragment that owns `href`/`rel`/`tabindex`/`aria-disabled`), which removes the drift.

---

### F9 — Low — Attribute splatting is inconsistent

**Where**
- Splat first, so component attributes win: `SUITooltip.razor:9`, `SUIPopover.razor:7`, `SUINavLink.razor:6`, `SUIFormGrid.razor:4`, `SUINavGroup.razor:9,60`.
- Splat last, so a consumer attribute replaces `class`, `id`, `role`, `href`, `aria-*`: about fifty components, for example `SUIButton.razor:25`, `SUIDialogHost.razor:11`, `SUIToast.razor:4-5`.
- `SUIContextMenu.razor:6-8`: `id="@PanelId"` precedes the splat. The JS keys its binding on the real `panel.id` (`SUIContextMenu.razor.js:13-14,87`) while C# closes by `PanelId` (`SUIContextMenu.razor:60,73`). A splatted `id` makes `CloseAsync` a silent no-op.
- `SUINavLink.razor:78` declares a third bag, `Attributes`, applied to the inner link after `href` and `class` (`:158-160,179-181`); on `SUICard` and siblings the same name is the obsolete alias for the root (`SUICard.razor:28`).

**Assessment**
The dictionary is developer-supplied, so this is not an attacker surface unless a consumer forwards an untrusted dictionary, in which case `onclick="…"` string values become inline handlers in any Blazor component, not just these. The real cost is predictability: whether `class="x"` adds to or replaces the component classes depends on which component it is.

**Remedy**
Decide one rule (component-owned structural attributes always win: `id` when JS depends on it, `role`, `aria-*` it manages, `data-sui-*`) and enforce it in the base class with a filtered view, for example `SUIComponentBase.SplatAttributes(params string[] owned)`. Add an architecture test that fails when a `.razor` file places `@attributes` after an owned attribute.

The legacy alias itself is fine: `SUIComponentBase.cs:52-61` merges with the canonical bag winning and does not mutate the caller's dictionary.

---

### F10 — Low — URL parameters are passed through unchanged

**Where**: `SUILink.razor:4`, `SUIButton.razor:23`, `SUIIconButton.razor:26`, `SUILoadingButton.razor:26`, `SUIChoiceCard.razor:15`, `SUIStatusBanner.razor:32`, `SUINavLink.razor:158,179,226` (`NavigateTo(Href, forceLoad: true)`), `SUIAvatar.razor:7`, `SUIAudioPlayer.razor:7,16`.

Blazor attribute-encodes the value but does not restrict the scheme, so `javascript:` in an `Href` runs on click, and on `SUINavLink` with `ForceLoad` it is assigned to the location. This is the standard behaviour of a plain `<a href>` and requires the consumer to pass an attacker-controlled URL into a parameter named `Href`. Rated Low for that reason.

**Remedy if the library wants to own it**: one `SUIUrl.Sanitize(string?)` (allow relative, `http`, `https`, `mailto`, `tel`; everything else renders no `href`) applied at those ten sites, with an explicit opt-out parameter. `SUIStyleBuilder.AddUrl` (`SUIStyleBuilder.cs:58-71`) already does the equivalent for CSS images.

---

### F11 — Low — Manual module versioning

**Where**
- `src/Components/Forms/SUISelect.Interop.cs:18` — `SUISelect.razor.js?v=3`
- `src/Components/Forms/SUIAutocomplete.razor.js:1` — re-exports from `./SUISelect.razor.js?v=3`
- `src/Components/Navigation/SUITabs.razor:153` — `?v=3`
- `src/Components/Navigation/SUISlidingTabs.razor:151` — `?v=1`
- The other 13 imports carry no version.

**What the code does**
A module's identity in the browser is its full URL. `SUISelect` and `SUIAutocomplete` share module state (`activeMenu`, `SUISelect.razor.js:3`) only because two string literals in two files happen to be identical. If one is bumped and the other is not, the browser loads two instances and an open select no longer closes an open autocomplete. For the unversioned modules, a host that serves `_content` with long-lived caching can run new .NET code against a cached old module.

**Remedy**: one constant for the query (the assembly version is available) appended by the import helper proposed in F4, and relative imports between modules that do not carry a query at all.

---

### F12 — Low — Supply-chain gaps (the baseline is good, see Strengths)

- No `packages.lock.json` and no `RestoreLockedMode`; `dotnet restore` (`build.yml:70`, `publish.yml:133`) resolves transitive packages at run time. Direct references are exact (`src/Sufficit.Blazor.UI.csproj:85-86`, test projects).
- No `nuget.config` in the repo, so sources and source mapping come from the machine.
- `dotnet-version: "10.0.x"` and `node-version: "22.x"` float, there is no `global.json`, and runners are `ubuntu-latest`.
- `build.yml:459` — `npx --yes lighthouse@12.8.2` pins the top-level package only; its dependency tree is resolved fresh with no integrity check. The job holds a read-only token and no secrets, so exposure is limited to that job's results.
- `scripts/validate-package.sh:30-75` checks that required entries are present but has no allow list: an unexpected file under `src/wwwroot` ships without notice. Likewise `scripts/build-css.mjs:115-127` verifies that each source file has an identical legacy copy but not that `wwwroot/styles` has no orphan.
- Version skew: the library references `Microsoft.AspNetCore.Components` 10.0.14 while `samples/Sufficit.Blazor.UI.Showcase` references `Microsoft.AspNetCore.Components.WebAssembly` 10.0.15 and `…DevServer` 10.0.14. A web search found no advisory against `Microsoft.AspNetCore.Components`/`.Web` 10.0.14; the two 2026 advisories found for the 10.x line concern `Microsoft.AspNetCore.Components.WebAssembly.Server` (not referenced here) and are fixed at or below 10.0.14. No advisory was found for `lightningcss` 1.33.0. This was a search, not an `npm audit` / `dotnet list package --vulnerable` run.

**Remedy**: `RestorePackagesWithLockFile` + `--locked-mode` in CI, a checked-in `nuget.config` with a single source, `global.json`, lighthouse added to `package.json` so the lock file covers it, and an entry allow list in `validate-package.sh`.

---

### F13 — Info — Comments that disagree with the code

1. `src/Utilities/SUIStyleBuilder.cs:53-56` says `AddUrl` accepts "http(s), data or relative" URLs. Line `62` rejects `;`, so every `data:…;base64,…` URI is dropped, and `<`/`>` are rejected too, which removes inline SVG data URIs. In practice data URIs do not work. The comment at `src/Components/DataDisplay/SUIStat.razor:160` says "http(s)/relative" only. Three statements, one behaviour.
2. `src/Components/DataDisplay/SUIIcon.razor:127-128` says "only library-defined, trusted markup belongs here", while `SUIIconMarkup.cs:15-19` describes the same parameter as a sink for database-sourced values that the validator makes safe. With F3 open, the `SUIIcon` wording is the accurate one.
3. `src/wwwroot/sui-style.js:20-21` and `SUIStyleBuilder.cs:19-22` — see F6.

### F14 — Info — Smaller observations

- `src/Artwork/SUIArtwork.razor:34,42` — a process-wide `static int` (incremented with `Interlocked`) generates gradient ids. Safe, but ids restart per process, so a server-prerendered artwork and a WebAssembly-rendered one on the same page can both be `sui-artwork-ink-1` and resolve to the wrong gradient. A `Guid` as used in the other 23 id sites would avoid it.
- `src/Components/Overlays/SUITooltip.razor.js:76-89` — `TooltipClass` and seven style parameters travel through `data-*` and are applied with `classList.add` / `style.setProperty` without the `SUIStyleBuilder` allow list. The consuming rules (`src/styles/sui-portals.css:17-25`) use them inside `color-mix`, `border`, `box-shadow`, `padding`, none of which fetches, so there is no exposure today; it is the one style channel outside the gate.
- `src/Themes/SUIThemeCssWriter.cs:70-92` — `!` is not rejected, so a token value may end in `!important`. It stays inside its declaration; it only changes cascade priority.
- `src/Components/Actions/SUICopyToClipboard.razor:102-105` — the first line of the exception message (up to 160 characters) is shown to the user in a snackbar. For interop failures that is a JS error string.
- `src/Components/Actions/SUICopyToClipboard.razor.js:2-9` — on Blazor Server the clipboard write happens after a network round trip, so the user activation may have expired; the module then falls back to `execCommand`. Reasonable, and the only permission-bearing API in the package.
- Static SSR: every JS-backed behaviour is attached in `OnAfterRenderAsync`, which never runs without an interactive render mode. Tooltips, selects, menus, date fields and the dialog host are inert there, and `data-sui-style` is applied only if a Blazor script loads the initializer.

---

## Checked and found solid

**Theme tokens to `<style>`**
- The only raw-markup emission of consumer data into a style block is `src/Themes/SUIThemeProvider.razor:9`, and all of it goes through `SUIThemeCssWriter.Write`.
- Every one of the 87 tokens is routed through `Append` (`SUIThemeCssWriter.cs:119-207`, `:214-221`); `color-scheme` is derived from a `bool` (`:209`). No token bypasses validation.
- `IsSafeValue` (`:70-92`) rejects `<`, `>`, `;`, `{`, `}`, `@`, `\`, NUL, all control characters, comment delimiters, unbalanced quotes or parentheses, values over 400 characters, and any function not on an allow list that contains no fetching function (`:55-61`, `:257-279`). A value cannot close the declaration, the rule or the element, and cannot build a blocked character through a CSS escape.
- A rejected value falls back to the library default per token (`:216`), and the default is re-validated (`:219`).
- CSP nonce support exists as a parameter (`SUIThemeProvider.razor:24-30`) and is attribute-encoded.

**Other raw markup**
- Only four `MarkupString` sites exist in `src/`. `SUIDateTime.razor:24-28` HTML-encodes every token. `SUILoadingButton.razor:133-136` validates before interpolating. `SUIIconMarkup.Render` is the single gate for the remaining icon sites (`SUIClickLoading.cs:58-64`, `SUIEmptyState.razor:9`, `SUIProgressCircular.razor:20`, `SUIButton.razor:171`, `SUIIconButton.razor:166`).
- `SUIIconMarkup` holds against script execution: element allow list without `script`, `style`, `image`, `foreignObject`, `a`, `animate`, `set` (`:46-51`); any attribute starting with `on` rejected before the allow list (`:204`); `href`/`xlink:href` must start with `#` (`:236-237`); comments, CDATA, doctypes and processing instructions rejected (`:144`); text content rejected (`:99-104`), which also neutralises the `title`/`desc` HTML integration points; quoted values only (`:214-215`); nesting must balance (`:109`).

**JavaScript**
- No `innerHTML`, `outerHTML`, `insertAdjacentHTML`, `document.write`, `eval`, `new Function`, `fetch`, `XMLHttpRequest`, `sendBeacon`, `localStorage` or `sessionStorage` anywhere in `src/**/*.js` (searched; the only `navigator.` use is the clipboard at `SUICopyToClipboard.razor.js:2-4`).
- Nothing is assigned to `window` or `globalThis`. State is module-scoped, mostly in `WeakMap`s keyed by element (`SUIPopover.razor.js:40`, `SUISelect.razor.js:1-2`, `SUIDateField.razor.js:1`, `SUINumericField.razor.js:1`, `SUIPopup.razor.js:2`, `SUINavGroup.razor.js:1`, `SUITooltip.razor.js:4`).
- Tooltip text is written with `textContent` (`SUITooltip.razor.js:185`); rich content is moved as cloned DOM nodes, never as a string (`:184`).
- Listener add/remove pairs match on type, handler and capture flag in every module checked (for example `SUITooltip.razor.js:271-279` vs `:292-300`, `:131-133` vs `:142-144`; `SUIPopover.razor.js:65-80,202-204`; `SUISelect.razor.js:143-144` vs `:54-55`; `SUINavGroup.razor.js:76-77` vs `:97-98`). `AbortController` teardown in `SUIContextMenu.razor.js:25-26,78` and `SUINumericField.razor.js:15`.
- Numeric options coming from the DOM are parsed and clamped (`SUIPopover.razor.js:30-35`, used at `SUITooltip.razor.js:44,91,198,205`) and clamped again in C# (`SUITooltip.razor:167-174`, `SUIPopover.razor:133-135`, `SUIPopup.razor:62`).
- The one selector built from a .NET string, `SUIDateField.razor.js:157`, receives an invariant `yyyy-MM-dd` (`SUIDateField.Calendar.cs:48`). `SUILoadingButton.razor.js:46` uses `CSS.escape`.

**Interop lifetime**
- Every `DotNetObjectReference` is disposed: `SUIContextMenu.razor:95`, `SUIPopup.razor:90`, `SUIDialogHost.razor.cs:195`, `SUIDrawer.razor.cs:166`, `SUIDateField.razor.cs` (end of `DisposeAsync`).
- Every `DisposeAsync` tolerates a dead circuit (`JSDisconnectedException` caught in all 17 interop components).
- `[JSInvokable]` surface is six methods, all UI-state only and all guarded: `SUIDialogHost.DismissFromKeyboardAsync` honours `CloseOnEscape` (`SUIDialogHost.razor.cs:135-136`), `SUIContextMenu.NotifyDismissed` checks a generation counter (`SUIContextMenu.razor:82-84`), `SUIPopup.DismissAsync`, `SUIDrawer.SetCompactStateAsync` / `CloseFromKeyboardAsync`, `SUIDateField.CloseFromJs` check disposed/open state. A hostile browser calling them can only change its own UI.
- Prerendering is safe by construction: no JS call outside `OnAfterRenderAsync` or an event handler, and disposal with `_module == null` returns early.

**Server state**
- Services are scoped, so per circuit: `ServiceCollectionExtensions.cs:34-36`. The singleton `SUIAnimationPolicy` is immutable (`Services/SUIAnimationPolicy.cs:6-9`). Theme presets are immutable records (`Themes/SUITheme.cs:4-13`).
- Apart from F2 and the id counter in F14, there is no static mutable state in `src/`.
- `SUIDialogService.cs:15-50` guards its subscriber list and pending queue with a lock; `SUINotificationHostBase.cs` cancels every countdown on dispose (`:219-231`).

**Strict CSP**
- The library writes no inline `style` attribute of its own. The only `style=` values in `src/` are the consumer's `Style` parameter and `RowStyleFunc` (`SUITable.razor:18`). Computed geometry goes through `data-sui-style` and CSSOM (`SUIStyleBuilder.cs`, `sui-style.js:45-55`).
- `SUIStyleBuilder.IsSafeValue` is a character allow list plus a function allow list (`SUIStyleBuilder.cs:93-122`); `AddUrl` rejects quotes, parentheses, backslash, separators, whitespace and non-http(s) schemes (`:58-71`). `SUISelect` menu widths are validated by the same function before reaching JS (`SUISelect.razor.cs:178-179`).
- No `eval`; all scripts are same-origin ES modules, compatible with `script-src 'self'`.
- There is a strict-CSP fixture and browser test (`samples/Sufficit.Blazor.UI.Catalog/Program.cs:28-36`, `tests/Sufficit.Blazor.UI.BrowserTests/StrictCspBrowserTests.cs`). Not run here.

**Other**
- `SUITabs.Query.cs:14-26,36-43` matches the query value only against known panel slugs; it is never rendered or used as a selector.
- `SUIFileUpload.razor.cs` never opens a stream; it enforces `MaxFiles` and the optional `MaxFileSize` before reporting files.
- `SUILink`, `SUIButton`, `SUIIconButton` default `rel="noopener noreferrer"` when a target is set.

**Delivery**
- Every third-party action in all four workflows is pinned to a commit SHA with the version in a comment.
- Default token is `contents: read` in every workflow (`build.yml:19-24`, `publish.yml:33-34`, `codeql.yml:15-17`, `pages.yml:7-8`). The one writing job installs nothing and opens a pull request instead of pushing (`build.yml:350-399`). Jobs that mint the NuGet credential hold only `contents: read` + `id-token: write`.
- No long-lived secret: NuGet auth is OIDC Trusted Publishing, requested after validation and immediately before push (`publish.yml:145-158`). No `secrets:` are passed to the reusable workflow.
- Generated assets are verified against sources in CI: `npm run check:css` (`build.yml:49-50`, `pages.yml:26`) rebuilds the bundle and byte-compares it with the committed `src/wwwroot/sufficit-ui.css` and each legacy copy (`scripts/build-css.mjs:107-127`). The gate also runs on tags through `workflow_call`.
- npm is fully locked with integrity hashes (`package-lock.json`), installed with `npm ci`, and has one dev dependency.
- The shipped package has two dependencies, both Microsoft, both exact versions (`src/Sufficit.Blazor.UI.csproj:85-86`).
- The packed artifact is installed into a generated consumer and a generated Blazor app and exercised over HTTP at root and under a path base before publishing (`scripts/validate-package.sh:108-262`); the list of required JS modules is derived from the source tree (`:43-46`).
- Version strings are validated against a strict pattern and a real calendar date before they reach `dotnet pack` (`scripts/release_version.py:22-35`).
- Deterministic build, Source Link, symbol package, warnings as errors, package validation against a published baseline (`src/Sufficit.Blazor.UI.csproj:36,62,66-71`, `Directory.Build.props:19-20`).
- CodeQL for C# and JavaScript on push, pull request and weekly (`codeql.yml`); Dependabot for npm, NuGet (source, tests, samples) and actions (`dependabot.yml`).
- No expression interpolation of untrusted event data into `run:` blocks; the two interpolations (`build.yml:204,269`) use a static matrix value.

---

## Limits of this audit

- Nothing was executed. Browser fetch behaviour for F3, the reconnection scenario in F5, and nonce handling on the dynamically created `<style>` element were not observed.
- Repository settings in F1 were read once through the API on 2026-12-01 and can change independently of the code.
- Dependency advisories were checked by web search only.
- The `samples/`, `tests/` and `skills/` trees were read only where they bear on a finding.

Sources for the advisory check:
- https://osv.dev/vulnerability/CVE-2026-96230
- https://corgea.com/advisories/vulnerabilities/CVE-2026-102870
- https://advisories.gitlab.com/pkg/nuget/microsoft.aspnetcore.components.webassembly.server/
- https://security.snyk.io/package/npm/lightningcss
- https://socket.dev/npm/package/lightningcss/overview/1.33.0

# Navigation

Includes NavLink, NavGroup and Tabs. Links keep anchor/NavLink native and expose `aria-current`; ListItem actionable renders native button.

Tabs implements tablist/tab/tabpanel, associated IDs, roving tabindex, ArrowLeft/ArrowRight, Home/End and focus. The module placed only cancels the native scroll of these keys and is discarded with the component. See [NavGroup](REFERENCE-NAVIGATION-NAV-GROUP.md) for rail and accordion.

`SUITabPanel` is the son of `SUITabs`: it registers in the father by cascade and `Text` is the tab label. Your template yields nothing; the father instantiates the panels in an `hidden` container and displays the `ChildContent` of the active panel in the `tabpanel`.

`SUISlidingTabs` + `SUISlidingTabPanel` is the variant with micro-interactions: the pill trail floats on an `surface-2` and an indicator slides to the active tab with overshoot bezier. Each panel accepts `Icon` (`SUIIcon` key or `SUIIcons` markup); the active icon receives a "pop" and the panel enters with short fade/slide. `ColorValue` changes the highlight, `FullWidth` distributes the tabs, `Center` centralizes the track and `IconOnly` collapses the labels ( narrow screens or touch do this via CSS, keeping the `aria-label` button). The keyboard follows the same contract as the `SUITabs` (roving tabindex, arrows, Home/End) and panels
`Disabled` are not activable. The placed module positions the indicator by `offsetLeft/offsetWidth` (ResizeObserver + `document.fonts.ready`) and repositions without animation in the first paint, resize and font change; `prefers-reduced-motion` turns off transitions and animations.

`SUIProgressSteps` is an `nav` (`AriaLabel`, default "Configuration progress") with an `ol` of buttons. `Steps` brings the labels, `ActiveIndex` is clamped to the collection and `ActiveIndexChanged` publishes the selection; Without this callback no step is clickable. `MaxReachableIndex` (default = current step) keeps the completed revisitable and disables future ones. The current step receives `aria-current="step"`, and each button announces "N Etapa n: label, status" with `CompletedStatusLabel`, `CurrentStatusLabel` and `PendingStatusLabel`.

`SUIFilterScope` shell `FilterText` (nil or empty shows everything) for the `SUIFilterTree` below it; the cascade is not fixed, so re-evaluate each key — match with `SUITextField Immediate`. A home `SUIFilterTree` sheet when any of its `Tags` contains the text, without distinguishing capital letters; sheet without tags never home while there is filter. With `Group`, the node remains visible as long as any child marries and hides with `display:none` instead of dismounting, so that the children continue reporting. `IsMatch` and `IsFiltering` are public for groups that expand during the search.

`SUIProgressSteps.StepPositionLabel` (`(n, total) => $"Step {n} of {total}"`) locates the accessible prefix; the pattern continues "Etapa {n} from {total}".

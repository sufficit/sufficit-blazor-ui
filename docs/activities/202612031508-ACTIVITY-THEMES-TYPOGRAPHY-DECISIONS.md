# Typography defaults and Material compatibility

## Decision

Keep the Material family supported. Keep the shipped roles of `SUIDrawer`, `SUIPagination`, `SUIStat`, and `SUITableEmpty`. Use semantic roles for new operational screens. Adopt one role at a time when revising an existing screen, with an explicit heading tag where the text serves as a heading. Compare compact and comfortable layouts and test the consumer's theme overrides before accepting a replacement. The [typography guide](../DESIGN-TYPOGRAPHY-RAMP.md) records the role mappings. Require measured zero usage before removing a legacy API.

## References and evidence

The [approved design](../../DESIGN.md#typography) establishes system fonts, compact operational text, and distinct component roles. Refero's typography guide informed the focus on scanability, weight and line height within each component. The consumer source references were Quick Recharge, Representative Panel and Recurring Quota Checkout in Sufficit.Blazor, plus the paginated lists in Identity Management.

A Chromium fixture loaded the published `2.26.1203.1515` package and used the consumer labels with sample data. It compared existing component markup against candidate role classes at 390 and 1280 CSS pixels, using the default light theme. The fixture tested typography in isolation from the authenticated workflows.

| Component text | Current size / weight / line height | Candidate size / weight / line height | Reason to keep the default |
| --- | --- | --- | --- |
| Drawer title | 16 px / 500 / 24 px | `title` 16 px / 600 / 19.2 px | The candidate changes the emphasis and tightens the drawer header. |
| Pagination summary and page | 12 px / 400 / 18 px | `label` 12 px / 500 / 14.4 px | The current metadata weight keeps attention on the table. |
| Stat value | 18.4 px / 600 / 21.16 px | `title` 16 px / 600 / 18.4 px | The current size makes the numeric value the first thing to read. |
| Stat label | 12 px / 400 / 18 px | `label` 12 px / 500 / 14.4 px | The current weight keeps the metric name secondary to the value. |
| Empty-table title | 16 px / 600 / 24 px | `title` 16 px / 600 / 19.2 px | The current line height gives wrapped text more room. |

The measured elements fit at both widths. A caption-size override of `.8125rem`, also present in Identity UI source, changed the pagination caption to 13 px. The candidate still used the 12 px label token. A switch would change which theme setting that text follows.

A source scan under `/mnt/sufficit` included hidden directories and excluded compiled outputs, package caches, dependencies and minified CSS. Outside the SUI repository folder it found 2,747 explicit Material enum matches and 2,564 legacy CSS class or size-token matches, including copies in temporary trees. These are literal matches and some are duplicates. The primary Sufficit.Blazor tree alone had 1,164 enum matches. Its source also contains 9 drawer, 15 pagination, 22 stat and 73 empty-table component tags, which establishes that a default change would reach active consumers.

## Completed API migrations

The [December 2 activity](202612021505-ACTIVITY-EVALUATION-EVALUATION-20261201-FOLLOWUP.md) records the removal of the 21 attribute bridges and two string-severity overloads. The replacements are `SUIComponentBase.AdditionalAttributes` and `SUITone`. It also records the unused `SUINavLink.TabIndex` and `SUIButton.IconClass`. `SUILayout.DrawerOpenChanged` remains available for two-way binding. `SUISelectItem.Value` retains its object type under the [versioning contract](../ARCHITECTURE-RELEASE-VERSIONING-AND-TFM.md).

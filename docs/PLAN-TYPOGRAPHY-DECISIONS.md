# Typography decisions

Two decisions remain from the [typography ramp](DESIGN-TYPOGRAPHY-RAMP.md).

1. Review the defaults of `SUIDrawer` (subtitle1), `SUIPagination` (caption),
   `SUIStat` (h5 and caption) and `SUITableEmpty` (h6 via TitleTypo).
   Compare the current and semantic roles on real consumer screens. Changing
   size or weight requires reviewed browser baselines. Use the Build
   workflow's baseline-update dispatch and review the resulting PNGs.
2. The Material typography family remains supported. Before proposing
   deprecation, scan every consumer under `/mnt/sufficit`, including hidden
   worktrees, for Material roles. Record usage and a migration path for active
   callers. Remove a legacy API only after measured usage reaches zero.

## Completed API migrations

The December 2 [activity](activities/202612021505-evaluation-20261201-followup.md)
records the 21 attribute bridges, the two string-severity overloads and their
usage scans. Their replacements are `SUIComponentBase.AdditionalAttributes`
and `SUITone`. The same scan covered the unused `SUINavLink.TabIndex` and
`SUIButton.IconClass`. `SUILayout.DrawerOpenChanged` remains available for
two-way binding. `SUISelectItem.Value` retains its object type by design
([versioning contract](ARCHITECTURE-VERSIONING-AND-TFM.md)).

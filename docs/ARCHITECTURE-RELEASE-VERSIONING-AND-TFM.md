# Architecture — versioning, compatibility and TFMs

## Version contract

The SUI uses the `Sufficit.Identity.Core` format with major 2: **`2.yy.MMdd.HHmm`**, with data/hora UTC. Debug uses `2.99.0.0`; Release and Packing capture the schedule once. `Version`, `AssemblyVersion` and `FileVersion` remain aligned.

The post tag is `v2.yy.MMdd.HHmm`. NuGet removes zeros on the left: `2.26.0908.0005` appears as `2.26.908.5`; It's the same version. The `python3 scripts/release_version.py` script generates the standard format; with argument, validates the actual date, time and numbering. `VersionSuffix` fixes the value on MSBuild during empacotamento/CI without reconsulting the clock between artifacts.

IC without tag also validates a package in corporate format, but does not publish. `2.99.0.0`, `1.26.*` line of 2026 and SemVer legacy (`1.27.0`, `1.28.0`, `2.0.0`, `2.1.1`, `2.2.1`) are not release versions. Major 2 exists because NuGet.org does not delete Legadas SemVer and an `1.*` range would never win them; `2.*` is the range recommended to consumers. Do not use `/p:Version` alone, as this may differ from assembly identity; use `/p:VersionSuffix=2.yy.MMdd.HHmm`.

Published packages are immutable. A correction receives a new UTC timestamp; `--skip-duplicate` is not part of the normal path. Two releases in the same minute need different minutes. The date identifies the build, without promising compatibility with major/minor progression. Incompatible changes require changelog, migration plan and validation in consumers.

## Compatibility of the current line

- TFM: `net10.0`;
- `sufficit-ui.css` remains the only global public entrypoint;
- CSS isolation continues to be loaded by `{Consumer}.styles.css`;
- 25 legacy visual parameters remain present with `ObsoleteAttribute`;
- `SUISelectItem.Value` remains `object` per drawing and is not part of the v2 removal;
- Additive APIs like `SUIFormGrid` are registered in the changelog.

## Framework Policy

In 2026-08-14, the scan of projects that directly refer to SUI found all the production consumers in `net10.0` or `net10.0-android`. In 2026-08-21, the `net9.0` temporary contract was withdrawn from the project, IC and package validator to eliminate a duplicate matrix without corresponding production consumer.

This withdrawal is incompatible with the historical packages that offered net9.0. The consumer must check TFMs and migration before updating, even with the corporate prefix `1`. The historical name “v2” in the migration plan identifies API work, not NuGet numbering.

Adding or withdrawing TFMs requires validation of affected consumers.

## API compatibility

The `eng/PublicApiBaseline.txt` baseline prevents accidental removals and the package validation checks the shape of the `.nupkg`. Changing the baseline requires intentional revision; It should not be automatically regenerated in the IC.

A release candidate v2 must compare v1/v2 assemblies, classify each difference and prove that all removal appears in the v2 plane. Changes without migration item block release.

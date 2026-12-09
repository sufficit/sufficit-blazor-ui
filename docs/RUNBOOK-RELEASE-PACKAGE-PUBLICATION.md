# SUI package publication

## Prerequisites

- Start with a clean checkout and a target commit on `main`.
- Update `CHANGELOG.md` and document any incompatible migrations.
- Use Sufficit UTC version `2.yy.MMdd.HHmm`, the Identity.Core format with major 2.
- Verify that the build, component, browser, and package checks passed.
- Configure NuGet Trusted Publishing for `sufficit/sufficit-blazor-ui` and the
  `production` environment.

## Authentication

The publication job requests a short-lived OIDC credential using the
commit-pinned `NuGet/login` action. Only publication and explicit login
verification jobs receive `id-token: write`. The job validates the package
before requesting the credential and pushing it to NuGet. No persistent
`secrets.NUGET_API_KEY` is configured as a fallback.

Set the GitHub Actions variable `NUGET_USER` to the NuGet username that
created the policy. The public package owner `sufficit` failed the creator
check during the authentication test. The workflow checks the variable
before requesting credentials.

| Policy setting | Value |
| --- | --- |
| Repository owner | `sufficit` |
| Repository | `sufficit-blazor-ui` |
| Workflow file | `publish.yml` |
| Environment | `production` |
| Scopes | *Push new packages and package versions* and *Unlist or relist package versions* |

NuGet checks where the OIDC token is issued. Keep the `NuGet/login` jobs in
`publish.yml`. That workflow calls the reusable checks in `build.yml` through `workflow_call`.
Moving the login into the reusable workflow reports `build.yml` to NuGet
and fails with `HTTP 401 Workflow mismatch`.

To verify the OIDC binding without publishing a package, run the following
command. This invocation skips the other release checks.

```bash
gh workflow run publish.yml --repo sufficit/sufficit-blazor-ui --ref main \
  -f verify-auth=true
```

[NuGet Trusted Publishing documentation](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing)

## Publish

1. Tag the version from the approved commit with `scripts/tag-release.sh`. It refuses
   unless HEAD is a clean `main` equal to `origin/main` and the push Build of that commit
   finished green; `--wait` keeps polling while that Build is still running. Tagging
   before the Build is green only lets the Publish gates fail later, after the release
   was announced as started.

   ```bash
   scripts/tag-release.sh --wait
   ```

2. The Build workflow validates the UTC date and rejects Debug and legacy
   SemVer versions. The package job takes `/p:VersionSuffix="$SUI_PACKAGE_VERSION"`
   so that the release identity stays aligned with the assembly and file
   versions. Use `VersionSuffix` when setting this version for packing.
3. After the .NET 10, bUnit, Playwright/axe, and Lighthouse gates pass, the
   `Publish tagged package` job recreates and inspects the exact package. It tests that
   artifact in minimal consumers before pushing it to NuGet. A push to
   `main` runs CI.
4. The `Deploy consumers on the new release` job waits until nuget.org serves a
   stable version and dispatches each consumer's deploy workflow, so apps that
   float on `2.*` pick the release up without a push of their own. It reads one
   `owner/repo workflow-file` per line from the repository variable
   `SUI_CONSUMER_DEPLOYS` (default `sufficit/sufficit-fleet deploy.yml`) and runs
   with the secret `SUI_CONSUMER_DISPATCH_TOKEN`, a token allowed to run Actions
   workflows in those repositories. Without the secret it leaves a notice and does
   nothing else. Pre-releases are not dispatched.
5. Verify the published version. Update consumers to the exact version and
   refresh their lockfiles. A historical major-1 version does not establish
   support for any historical target framework.

Debug uses `2.99.0.0`. Local Release and Packing use the UTC clock. CI without
a tag validates a timestamped package without publishing it. NuGet normalizes
numeric padding, so `2.26.0908.0005` equals `2.26.908.5`. To validate an
installable prerelease before promoting a stable release, add a suffix such
as `-rc.1` and opt in to that exact version in the consumer.

## Verify

- Check the version, target framework, global CSS, CSS isolation, and
  collocated `.razor.js` modules.
- Run `python3 -m unittest discover -s scripts -p 'test_*.py'`.
- Run `scripts/validate-package.sh <package.nupkg>`.
- Install the exact version in a consumer and record the release evidence.

## Record a listed release

From an up-to-date main checkout, finalize each successful Publish run. Pass its tag and GitHub Actions run ID. The script checks the NuGet nuspec and registration, validates the tag revision and six browser/theme results, and writes the versioned accessibility report to the showcase. It advances the package validation baseline for newer stable releases. If NuGet is still indexing, repeat the command after the registration lists the version.

```bash
python3 scripts/finalize_release.py "$release_tag" --run "$publish_run_id"
dotnet restore src/Sufficit.Blazor.UI.csproj --no-cache --force --locked-mode
dotnet pack src/Sufficit.Blazor.UI.csproj -c Release --no-restore
```

Review and commit the generated report and project diff on main. Pages serves the report at `accessibility/<normalized-version>.html`. For releases predating the evidence artifacts, run the two catalog axe tests on each engine against the exact tagged application, setting `GITHUB_SHA` to the tag commit and `SUI_AXE_REPORT_DIR` to an empty directory. Pass that directory with `--evidence` instead of `--run`.

## Update release dependency locks

The build, package inspection, and publication jobs restore the library with `src/packages.lock.json` in locked mode. After an intentional NuGet dependency change, regenerate and verify the lock before committing it.

```bash
dotnet restore src/Sufficit.Blazor.UI.csproj --force-evaluate
dotnet restore src/Sufficit.Blazor.UI.csproj --locked-mode
```

The Lighthouse gate installs its own toolchain with `npm ci --prefix scripts/lighthouse`. For an intentional Lighthouse dependency update, update its manifest and regenerate `scripts/lighthouse/package-lock.json` with `npm install --prefix scripts/lighthouse --package-lock-only`. Use the installed `scripts/lighthouse/node_modules/.bin/lighthouse` for local audits.

## Manage legacy versions

NuGet allows unlisting to remove a package from normal discovery. An exact
version can still be restored.
[NuGet package deletion policy](https://learn.microsoft.com/en-us/nuget/nuget-org/policies/deleting-packages)

The manual `unlist-legacy` job in `publish.yml` applies to
`Sufficit.Blazor.UI` versions `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1`, and
`2.2.1`. Publish a listed replacement with the Sufficit version format
first. Pass it as `replacement`. Use `apply=false` to inspect the state and
`apply=true` to unlist. The job uses the same short-lived OIDC credential
as publication. Without *Unlist or relist package versions*, the DELETE
request returns `HTTP 403`.

```bash
gh workflow run publish.yml --repo sufficit/sufficit-blazor-ui --ref main \
  -f unlist-legacy=true -f replacement=<2.yy.MMdd.HHmm> -f apply=false
```

The script rejects a missing or unlisted replacement. After unlisting,
allow NuGet time to index the change, then verify `listed=false` in the
catalog. Other historical Sufficit calendar releases are outside the
operation.

Unlisting alone leaves floating restore behavior intact. On 2026-09-11,
`dotnet restore` selected an unlisted version that ranked highest in its
range. The major-2 calendar format sorts above the legacy versions, so
`2.*` selects the latest stable calendar version. The `1.26.*` packages
published in August and September 2026 are historical. Clearing local
caches cannot simulate remote removal.

## Clean up after integration

After a delivery branch lands on `main`, remove its completed worktree with
`git worktree remove .worktrees/<name>`. Prune its integrated branch with
`git branch -d <branch>`. Worktree `bin/`, `obj/`, and `node_modules/` take
space and can hide untracked work. The 2026-09-11 review found 16 worktrees
for branches already integrated.

## Recover from a failure

Allocate a new timestamp for a corrected release. When two releases land
in the same minute, use the next minute for the second release. An invalid
OIDC policy blocks publishing. An unlisting request additionally needs an
OIDC credential with the unlist scope.

If authentication failed before the push, check that the version is absent
from NuGet before correcting the tag. If it is already present, use a new
version.

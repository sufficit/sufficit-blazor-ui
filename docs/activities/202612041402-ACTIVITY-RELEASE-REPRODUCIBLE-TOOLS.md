# Locked release tooling

Only the main SUI checkout was registered. There were no stale worktree
registrations. Removed 31 temporary paths from completed SUI tasks, totaling
21.1 MiB.

The [library lock](../../src/packages.lock.json) records the NuGet graph
used by Build, Pack and Publish. The Lighthouse job uses its own
[tooling lock](../../scripts/lighthouse/package-lock.json) and installs
through `npm ci`. Its direct dependency stays at 12.8.2, the existing CI
version. The CSS jobs retain their own install and lock. Dependabot now
also tracks the Lighthouse tool directory. See the
[release runbook](../RUNBOOK-RELEASE-PACKAGE-PUBLICATION.md#update-release-dependency-locks).

## Verification

- A clean source export built and packed with locked NuGet restore. The
  package smoke app passed at the root and under a path base.
- The clean Lighthouse install reported version 12.8.2. Both lock files
  kept the same checksums. In separate copies, changing a declared
  dependency without updating its lock caused NuGet and npm to reject it.
- The Lighthouse desktop audit met the catalog budgets, with LCP 596 ms,
  zero blocking time, and zero layout shift in this run. The eight
  Lighthouse validator tests and 21 release script tests passed.

The npm audit reported 20 moderate and 10 high vulnerability entries in
the existing Lighthouse 12.8.2 tool graph. For the high entries, npm
proposed a major upgrade. This change locks the current CI tool version
and leaves that upgrade for a separate validation of the audit budgets.

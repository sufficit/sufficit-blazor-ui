# Consolidation of main dependencies and checks

Explicit request: integrate pending jobs Sufficit and sync with remote.

Integrated seven PRs Dependabot from Actions/CodeQL, Microsoft.AspNetCore.Components and Web10.0.13, NUnit adapter and xUnit runner. The overlap of the two Microsoft PRs was reconciled by keeping both packages10.0.13, without downgrade.

964 component tests passed with warnings as errors. Showcase published locally and prepared based on /suficit-blazor-ui/. IC failure was played: TabsBypassALegacyModuleAlreadyLoadedInTheBrowser expected to request v2 module, but SUITabs already imports v3. The test was aligned with the current module, keeping the old cache test unrevealed and keyboard navigation. Return failed before and passed after; Full suite ShowcaseBrowserTests:53 passed Chromium. No checks have been disabled. Logs in /tmp/sufficit-consolidation-ui-*.

No tag cutting, manual package posting or manual deploy.

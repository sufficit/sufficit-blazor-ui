# Expandable panel: hierarchy and spacing

Reference: User capture in the cancellation and existing tokens of the SUI. Open Header uses surface-2, weight 600 and minimum target44px. Body has splitter, padding16px and line-height reading. External margins of children are normalized. Public API preserved; aria-expanded now uses explicit strings true/false. Consumer migrates from native details to SUIExpansionPanel.

Validation: 972 SUI tests, including accessible state regression; 21 cancellation tests. Chromium em1280/390px, aberto/fechado: padding16px, divider1px, no overflow. Captures in /mnt/workspaces/sufficit/tmp/expansion-spacing-preview. synthetic data; No actual transaction in contract.

Published: `v2.26.1020.2129`, commit `c56c3f4`. Workflow https://github.com/sufficit/sufficit-blazor-ui/actions/runs/39500809056 successfully completed: CSS, build, components, package, Chromium/Firefox/WebKit, accessibility, Lighthouse and OIDC publication on NuGet.

Consumer Blazor `093480633465e97dc36800b744ec6823a35923ba`, official deploy `python3 deploy.py eveo-apps --publish`, backup0600 on `/root/sufficit-deploy-audit/20261020-before-expansion-spacing.tar.gz`. Health public Healthy in2026-10-20T21:35:35Z: `1.26.1020.2129+093480633465e97dc36800b744ec6823a35923ba`. SHA256 assemblies UI/Server and public CSS match the artifact. Evidence /mnt/workspaces/sufficit/tmp/expansion-spacing-delivery. Visual validation uses fixture; no authenticated client session in production.

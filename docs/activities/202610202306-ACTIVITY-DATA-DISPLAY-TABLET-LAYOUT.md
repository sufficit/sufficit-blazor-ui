# Header and keyboard on Lenovo TB-J706F

Origin: Real Chrome validation connected by USB. In portrait, actions of the header compressed the description a87px; the keyboard covered the footer of the cancellation.

SUIPageHeader uses flex with intrinsic break and base20rem for identity. Below 760px, identity occupies 100% of the line, without fixed vertical flex-basis. SUIDialogHost uses90dvh. Consumer Blazor declares interactive-widget=resizes-content in the meta viewport. API, motives, confirmation and persistence remain the same. Reference: actual catches; DESIGN.md consumer and SUI tokens and components.

Candidate validation:972 tests SUI;36 serviços/cancelamento;2 browser regressions in the catalog. Header with actions600px em390/800px and fixture of the real header em390/800/1024/1440px without overflow. Lenovo: description439px; portrait with IME728px and footer650px; landscape with IME312px and button279px after internal scrolling. Draft discarded, service follows Active.

Release:2.26.1021.156, sourcefc59727, approved full CI and NuGet confirmed: https://github.com/sufficit/sufficit-blazor-ui/actions/runs/39530163244 Consumer:f5d0b0f6284faf3dcb076a87d6fcadc9c82f4452. Backup0600:/root/sufficit-deploy-audit/20261021-before-tablet-layout-final.tar.gz. Official Deploy at the root: python3 deploy.py eveo-apps --publish, completed. Artifact:server/publish-20261020230528. Health public Healthy in2026-10-21T02:08:42Z: 1.26.1021.0205+f5d0b0f6284faf3dcb076a87d6fcadc9c82f4452, eveo-apps. Assemblies UI/Server, global CSS and isolated CSS served confer by SHA256.

After full reload in Lenovo, without preview CSS/meta injection: flex header and description439px; new meta viewport; Real keyboard in portrait728px with footer650px; landscape312px with button279px after scrolling. Validation maintained active service, discarded draft by Back and restored rotação3/automática1. No cancellation confirmed.

Evidence: /mnt/workspaces/sufficit/tmp/tablet-layout-delivery and /mnt/workspaces/sufficit/tmp/tablet-real/production-*.json/png. NuGet confirmed download of version156 (HTTP200).

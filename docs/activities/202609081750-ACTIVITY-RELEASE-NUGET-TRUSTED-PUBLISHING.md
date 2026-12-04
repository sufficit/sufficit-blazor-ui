# Build migration to NuGet Trusted Publishing

Request: adapt build.yml to the NuGet authorization for daily publication.

Implemented NuGet/login fixed to 8d196754b4036150537f80ac539e15c2f1028841; id-token write limited to publish and manual verification; login immediately before push, after validating the artifact. Maintained post by tag, Sufficit calendar and all gates. The publication no longer uses secret.NUGET_API_KEY.

Added workflow_dispatch verify-publishing-auth option: test only OIDC exchange, without gerar/publicar package or run the test matrix.

Validation: YAML/estrutura/permissões checked. Real execution 34276979022 received OIDC from GitHub, but NuGet refused to exchange with HTTP 401: No matching trust policy owned by user 'sufficit' was found. https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34276979022

Pending authentication: You need to configure the NUGET_USER Actions variable with the NuGet user who created the authorization and confirm the matching of sufficit/sufficit-blazor-ui, build.yml and empty environment. The package owner-based fallback was removed after this diagnosis. No additional packages have been published in this migration. Maintenance continues with the API key and Unlist lock already registered in the active plan.

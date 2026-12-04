# Valid NuGet OIDC Authentication

Finished the required configuration for daily publication by build.yml. User-confirmed policy maker: humodeco; variable Actions NUGET_USER configured with this value and checked by the GitHub API.

The 34277547213 test identified the policy still linked to maintenance.yml. After user change, the 34278506717 test identified the production environment required by the policy. Commit 2fdb090 aligned publish and publishing-authentication to production, keeping OIDC gateways and permissions limited to both jobs. Updated Runbook and validated YAML.

Valid actual verification: run 34278698353, 2fdb090, with Successfully Exchanged OIDC token for NuGet API key message and non-empty output confirmation. The credentials were masked, without storing their value. The publication job and the other jobs were skipped by the option verify-publishing-auth. No additional version has been published to test authentication.

https://github.com/sufficit/sufficit-blazor-ui/actions/runs/34278698353

Limit: this check proves the OIDC exchange, not a push with the new credentials. The next tag publication remains conditioned to the gates. The previous maintenance.yml drop-off pending remains separate: this maintenance uses the API key whose Unlist attempt received HTTP 403.

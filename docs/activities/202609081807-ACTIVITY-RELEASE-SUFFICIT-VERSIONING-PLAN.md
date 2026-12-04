# Activity — versioning Sufficit and cleaning of the NuGet catalogue (filed in 2026-09-11)

> Plan recovered from worktree `sufficit-versioning` by consolidating worktrees in 2026-09-11.
> 1–5 items completed in 2026-09-08. The pending item (dislist the five versions withoutView
> Legadas) remains tracked on [EVALUATION-LIBRARY-REVIEW-20260911.md](../EVALUATION-LIBRARY-REVIEW-20260911.md), P0.
> Tags Git `v1.27.0`, `v1.28.0`, `v2.0.0`, `v2.1.1`, `v2.2.0`, `v2.2.1` removed from the 2026-09-11 repository.


Objective: to standardize SUI in 1.yy.MMdd.HHmm UTC, Debug 1.99.0.0; correct the pipeline and documentation; uniquely dislist out-of-default SUI versions.

Land: main 1bd4f6d; csproj site already changed by the user to the corporate pattern. Working in isolated worktree, incorporating the authorized change. Preserve criticism and other repositories. NuGet does not allow permanent exclusion; 1.27.0, 1.28.0, 2.0.0, 2.1.1, 2.2.1 are the five target versions. Post replacement before updating consumers; do not point dependencies to non-existent version.

1. [completed] Unify csproj, version validation, pipeline and documentation; Identify authorized access to NuGet.
2. [completed] Validate fixed Debug, Release, and version, package and minimum consumers; check relevant tests.
3. [completed] Meet user priority: rename workflow to maintenance.yml, update references, validate and send to main.
4. [completed] validated OIDC: NUGET_USER=hugodeco, build.yml, environment production. Run 34278698353 success, issued temporary credentials, no published packages.
5. [in_progress — partially blocked] Commit/push and completed publication; NuGet key HTTP 403 locked deslisting. Identity and Fleet updated, validated and sent to main.
6. [pending — depends on the delisting] Closing the plan in activity report after the accreditation allows cleaning. Remote status already checked; record the final check listed=false before completing.

Criteria: reject old without View and invalid dates; preserve unique timestamp in package and assembly; installable package; no corporate version is unlisted; report credentials limitations without claiming success.

Validations: version solver tests, MSBuild properties, dotnet pack and scripts/validate-package.sh, bUnit contracts; status listed via API NuGet; remote git status.

Checkpoint 1: fixed contract and documentation; six approved solver tests. No local/repositorio key; organizational secret query requires admin:org (403), no absence of inherited secret is concluded. IC will check availability without revealing value.

Checkpoint 2: Debug 1.99.0.0; Release UTC; Packing com VersionSuffix fixa alinha Version/AssemblyVersion/FileVersion. Pacote 1.26.908.5 gerado e validado em RCL e app net10.0 na raiz e /app (CSS global/isolation/JS). 596 testes bUnit aprovados. YAML dos dois workflows parseado. Dry-run NuGet confirma cinco versões listed=true; nenhuma alterada.

Checkpoint 3 running: 4f9d9a8 in main and v1.26.908.2011 tag; CI 34273328536 confirmed NuGet credentials inherited from the organization. Main SUI worktree integrated with local csproj backup; Critique preserved. Prepared in isolated workstrees references Identity (base ac07750) and Fleet (base 9dc8160); will only be committed after the rest of the public version. The scan also found historical references in the AI/Genius, outside consumers of this delivery; deslisting preserves its existing rests.

Release Gate: main and tag failed only WebKit ListsEscapeClipping...(1440,false), timeout in the visibility of the last Select item (107 line). Publisher didn't execute. Before proceeding at checkpoint 3, play and fix the gate; do not reroute without diagnosis. Chromium/Firefox/Lighthouse/pack passed.

Gate played on local WebKit (1 falha/1 success): 29 index active, scrollTop=0. Instrumentation showed superimposed interop calls. Corrected Select and Autocomplete to register state dispatched before await; original unaltered test passed (2/2). Validating interaction class in the three engines and bUnit before new tag. Tag 1.26.908.2011 did not publish package.

Gate Fix: 25b06e8 sent to main; new v1.26.908.2020 tag. 18 interaction tests (6 per engine) and 596 bUnit passed. Prepared references adjusted to the new tag; waiting public NuGet for restore/lockfiles.

Confirmed release: workflow 34274199136 success, including WebKit and Publisher. NuGet PUT responded Created to 20:25:26 UTC for 1.26.908.2020. Main CI 34274195537 success. Registration API still returned 404 shortly after push; waiting for availability to validate restor and unlist.

Confirmed lock: 34275484989 cleaning workflow in c933db1 received HTTP 403 in the first DELETE (1.27.0): “The specified API key is invalid, has expired, or does not have permission to access the specified package.” The same key successfully published the release; you need to configure NUGET_API_KEY with Unlist permission in Sufficit.Blazor.UI (or use the proprietary account in NuGet). Do not repeat until credencial/permissão changes. No version has been unlisted. There is no local key or authenticated NuGet session made available by the tools.

Consumers: Identity a9f2f25 sent to main, six locks in public version 1.26.908.2020, restore locked-mode + build 16 projects + 189 tests UI and documentation approved. Fleet: 230 tests at 9dc8160 base; push rejected by competing advance bfcd95f (steward), applied rebase without conflict and repeated tests on the final result.

Final state of execution (partial block, not concluir/remover plan):
- SUI main c933db1b6f522c09ba7622477d695ed082da4c79, public package 1.26.908.2020 listed; tag points to release code 25b06e8. Workflow release 34274199136 success. Workflow main after adjustment of the 34275472827 index reader still in progress in the last query.
- Identity main a9f2f25374ff67fffa6b98072703f54fafdb1c16; Main checkout integrated, clean. CI 34275572601 still in progress at the last consultation.
- Fleet main 738432d11e139814139fdbb1c2600d5a88b51b0f; 240 tests passed after rebase on bfcd95f. Dirty and ancient main checkout preserved; Clean task worktree.
- 12 tests Python, 596 bUnit and 18 interactions in browsers passed locally. Release had all the green gates. Identity: build 16 projects, restore locked and 189 tests UI/docs; Fleet: 240 final tests.
- Public consultation after HTTP 403 confirmed that 1.27.0, 1.28.0, 2.0.0, 2.1.1, 2.2.1 remain listed=true. No removal calls were successful.
- Catalog Pages 34274195509 successfully published. 5194 local test server closed by explicit PID.
- After setting NUGET_API_KEY with Unlist scope for Sufficit.Blazor.UI, run: gh workflow run maintenance.yml --repo sufficit/sufficit-blazor-ui --ref main -f replacement=1.26.908.2020 -f apply=true. Only repeat when credencial/permissão changes. Then consult the five states and preserve all corporate versions.
- Consumer reports: docs/activities/202609081734-sui-corporate-version.md in Identity and Fleet. There was no new service deploy on this request.

Requested name delivered in 1722d5a (remote power and main checkout): .github/workflows/maintenance.yml, YAML and original content checked. Report docs/activities/202609081743-maintenance-workflow-name.md. Dislisting is still blocked by credentials; No new attempt executed.

New priority: User setting NuGet authorization for build.yml and authorized adaptation. NuGet/login v1 solved for 8d196754b4036150537f80ac539e15c2f1028841. Public owner of the package: sufficit; use this profile as standard with optional NUGET_USER variable. Keep post by tag and all existing gates. The maintenance.yml cleaning remains separate without repeating the denied DELETE.

IODC implemented: NuGet/login by SHA; id-token write only in publish and manual test; login after validating package; no fallback to static key API. YAML/estrutura checked. The sufficit standard profile is a hypothesis based on the public profile, not confirmation of the policy creator; the actual authentication will confirm or indicate the need for NUGET_USER.

OIDC delivered in 70f69ff and 3da8da5, main remote and main checkout checked out. Real 34276979022 check failed HTTP 401: No matching trust policy owned by user sufficient was found. GitHub issued token; NuGet refused to trade. Removed user fallback: NUGET_USER required, defined by Actions variable. Do not repeat without the correct identidade/política. Partial report docs/activities/202609081750-nuget-trusted-publishing.md. no extra release; maintenance is still blocked by Unlist.

User confirmed Hugodeco as creator of NuGet policy. The new attempt is justified by the correction of the identity used in the login; does not reuse the sufficit hypothesis that received 401.

Validation with confirmed user: Variable Actions NUGET_USER=hugodeco recorded and read by API. Run 34277547213 has logged in with Hugodeco and returned 401: Workflow mismatch for policy suficit-blazor-ui: expected maintenance.yml, current build.yml. You need to change Workflow File from the NuGet policy to build.yml and save; not renomear/burlar workflow to match a different authorization. There was no publication or new attempt on DELETE. Public consultation confirms five older versions still listed.

User confirmed the update of the NuGet policy; new OIDC verification execution authorized by external change, keeping the other items pending.

New diagnosis after authorized update: NuGet HTTP 401 Environment mismatch for policy suffice-blazor-ui: expected production, current empty. GitHub has only github-pages and its protection will be preserved. Linking publish and publishing-authentication to environment production corresponds to the policy defined by the user, without changing secrets or publishing package.

OIDC completed: 2fdb090 aligned environment production on both jobs. Run 34278698353 success, log Successfully exchanged OIDC token for NuGet API key; step confirmed exit not empty. Only executed authentication, published skipped. Maintenance remains with static key API without Unlist permission, without new attempt of DELETE or removal claim.

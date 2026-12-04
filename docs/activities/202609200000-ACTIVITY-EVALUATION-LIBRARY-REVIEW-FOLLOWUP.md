# Monitoring of the 2026-09-11 assessment

[EVALUATION-LIBRARY-REVIEW-20260911.md](../EVALUATION-LIBRARY-REVIEW-20260911.md) roadmap items still open. The items P1.6, P1.7, P2.9, P2.10, P2.11, P3.12, P3.13 and P3.14 were delivered in 2026-09-11; P4.15 (API cleaning) and P3.12b ( XML summaries on all public members, `CS1591` active) in 2026-09-12; P0.2 (unlist of legacy versions) in 2026-09-20. They left this list — no items left open.

## P0.2 — closed on 2026-09-20

Blocking and diagnosis (historical): Trusted Publishing policy even refused `apply=true` with generic `HTTP 403`. Non-mutant probes embedded in the `unlist-legacy` job (run [`35479658809`](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/35479658809), validated against the NuGet Gallery source code) separated what NuGet answers with a single sentence: `DELETE` of non-existent version replied 403 of the authorization filter (an unlist scope accreditation would reach the package search and answer 404), while `verifykey` passed the push filter. The policy had the right *Push* scope and the right `Sufficit.Blazor.UI` glob, but
*faltava* o escopo *Unlist or relist package versions*.

Desfecho:

- the scope was marked in the interface of nuget.org in 2026-09-20;
- `apply=true` com `replacement=2.26.920.117` executed with all `DELETE` aceitos (`HTTP 200`) (run [`35481779299`](https://github.com/sufficit/sufficit-blazor-ui/actions/runs/35481779299));
- after the index spread, the registration confirmed `listed=false` for `1.27.0`, `1.28.0`, `2.0.0`, `2.1.1` and `2.2.1`.

The versions are still downloadable (unlist is not deleted); exact relist remains available if any legacy consumer needs to be located first.

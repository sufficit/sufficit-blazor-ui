# Clipboard sob Permissions-Policy

Objective: To allow explicit copying by the user when the Clipboard API is blocked, preserving the host policy and the previous foco/seleção.

1. [completed] Play the actual denial of clipboard-write in Chromium.
2. [completed] Fix SUICopyToClipboard and validate modern paths, legacy, denial of both and cleaning of temporary elements.
3. [completed] Validate integration into the sufficit-blazor; record evidence and convert this plan into activity; review, commit and push on main.

Evidence of acceptance: browser test with Permissions-Policy: clipboard-write=(), real click, synthetic text and clipboard reading; existing copy tests. No visual change, public contract or server permissions.

Reproduction: Chromium returned NotAllowedError with the same catch text; the two cases of clique/Enter failed before correction.

SUI: 7 Chromium and 4 tests bUnit copy approved after correction.

## Final evidence

- Before: the Chromium test with `Permissions-Policy: clipboard-write=()` denied `writeText` with `NotAllowedError`, reproducing the sent capture message. The two copy tests under lock failed (clique/Enter).
- After: 7 `ClipboardBrowserTests` tests approved, including modern API, blocked policy, fallback, foco/seleção failure and restoration.
- 4 tests bUnit `CopyToClipboardTests` approved.
- Build `validation/endpoint-password-preview/EndpointPasswordPreview.csproj` approved with `build/DependencyCompatibility.targets` profile; there were pre-existing dependências/compatibilidade warnings, no errors.
- `validation/endpoint-password-preview/check.cjs` approved in 8 scenarios (policy permitida/bloqueada × themes claro/escuro × widths 1440/390). Real components copy synthetic password per click and user by Enter; masking, exchange of extension and absence of preserved overflow/erros JS. Local captures in `/tmp/endpoint-password-preview/` (synthetic data).

- 8 Blazor `MarkdownCoverageTests` tests approved after converting plans into activities and updating indexes.

## Decisions and limits

Correction lives in `sufficit-blazor-ui`, consumed by ProjectReference by Blazor locally and in the IC. No host policy has been relaxed. Fallback only announces success when the browser confirms the copy; if both APIs fail, guide seleção/cópia manual. Focus and selection are restored and the temporary textarea is removed even in error.

No visual changes, public parameters or AI tools. The policy tests are Chromium; the legacy path depends on browser support to execCommand. Authenticated production was not exercised by these tests.

Delivery: commits in the main of the two repositories; the publication of Blazor is triggered by push via server.yml. Commit/push and local tests do not prove production; the result of remote execution shall be consulted separately.

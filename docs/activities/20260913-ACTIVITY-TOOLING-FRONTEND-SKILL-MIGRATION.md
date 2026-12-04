# Migration of the skill Sufficit Frontend

## Motivo

`sufficit-frontend` is a general guidance for Sufficit applications and not an artifact from the Blazor UI library. Keeping it complete in this repository duplicated the package already published in the Genius catalog and confused its canonical origin.

## Change

- The complete package remains in `sufficit/sufficit-ai-skills/skills/sufficit/sufficit-frontend`.
- The v2 catalog published by Genius already points to the unchangeable public commit `52b322ed03ffba8be1630238442746e1345b739a` before this removal.
- The `skills/sufficit-frontend` copy has been removed from this repository.
- The README directs users to the central public origin.
- `skills/sui-design` remains here because it specifically documents the library and its components.

## Validation

The public catalogue was consulted after publication: it contains 151 entries, a single physical origin `sufficit/sufficit-ai-skills` and the `sufficit-frontend` entry in the expected central path. The repository suite confirms that removal does not affect the library: the 668 drive tests have passed. Generic execution also tried the Playwright tests without starting the display and failed only with `ERR_CONNECTION_REFUSED` in `127.0.0.1:5180`; this execution did not indicate functional package failure.

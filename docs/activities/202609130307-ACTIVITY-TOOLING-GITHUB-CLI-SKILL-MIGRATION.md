# Migration of the GitHub CLI skill

## Motivo

`github-cli` teaches general operations of Genius with GitHub, authentication of Sufficit Identity and IC diagnosis. It does not depend on the visual library and should not have Blazor UI as a canonical origin.

## Change

A pasta `skills/github-cli` was removed after the complete package passed to `sufficit/sufficit-ai-genius`. The public catalogue was first updated to point to the new immutable review, avoiding interrupting new installations. `skills/sufficit-frontend` e `skills/sui-design` remained in this repository. The later migration from the general frontend skill to the central public catalogue is registered in [20260913-ACTIVITY-TOOLING-FRONTEND-SKILL-MIGRATION.md](20260913-ACTIVITY-TOOLING-FRONTEND-SKILL-MIGRATION.md).

The historical reports of the original deliveries were preserved as a record of what occurred; this document represents the current location.

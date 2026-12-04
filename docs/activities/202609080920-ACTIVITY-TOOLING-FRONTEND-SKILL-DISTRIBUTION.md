# Distribution of the skill Sufficit Frontend

## Objective and origin

At the user's request, move the font to `skills/sui-design`, install in Codex, Claude, Zcode and Symposium and publish in the Genius catalog with version and update guidelines. Source: sufficit-ai/15f238d.

## Entrega

- Canon Source: `skills/sufficit-frontend` in this repository. Final version **1.0.1**, commit `d74d8c0156987cb55e6d1bb249731fa1b8adbd09`, published in main. NuGet SUI version independent Skill.
- Package includes MIT-0, release.json, metadata.version, Symposium card and `references/installation.md` guide.
- `scripts/install.py` Installer distributes full snapshots; receipts keep version, revision and SHA256 per file. Status detects absence, local change, copy without management and update available. Update preserves local changes and restores backup if exchange fails.
- Verified destinations: `/home/hugodeco/.codex/skills/sufficit-frontend`, `/home/hugodeco/.claude/skills/sufficit-frontend`, `/home/hugodeco/.zcode/skills/sufficit-frontend`, `/home/hugodeco/.symposium/repo/skills/sufficit-frontend` and `.symposium/skills` folder for compatibility.
- The old copy was removed from sufficit-ai and its README points to the new source. `37fa269` and `f1cfbb0` migration commits published; the original history was preserved.
- Genius: issue [#612](https://github.com/sufficit/sufficit-ai-genius/issues/612), PR [#613](https://github.com/sufficit/sufficit-ai-genius/pull/613) merge in `8308830`. v2 catalog with 150 inputs; 149 Android/Google preserved, v1 without changing content.
- Catalogue published and compared: https://storage.googleapis.com/suff-public/sufficit-ai-genius/skills/v2/catalog.json . `sufficit-frontend` input contains 1.0.1 and SHA d74d8c0 version, with features loaded on demand. There was no release of Genius binary.

## Verification and corrections

- Skill validator and approved local references.
- Installer exercised in temporary home: five destinations, repeated execution, local edition preservation, legacy symlink migration, upgrade and simulated rename failure rollback.
- Five actual `current` status receipts, 1.0.1 version, d74d8c0 revision. The old source was only removed after migrating the Codex installation.
- Real metadata reader and card symposium matcher checked. The first version had an insufficient line break after the card title; 1.0.1 correction adds the separator required by the adapter. Manifesto installed in Symposium receives version at the top, adaptation included in hash.
- IC local Genius approved: 2108 tests, two platform skips, zero build errors; three warns in unaltered tests. Final packaging approved after updating the pin to 1.0.1. First assertion jq had incorrect precedence; corrected and fully approved suite.
- Byte-stable catalog regeneration and comparison of 149 previous items without differences. All 14 skill files in public SHA downloaded and compared to source.
- `gh pr edit` found Project Classic API failure; body update made via REST, without re-execution of incompatible command. PR merge and label wip removed.

## Operation

At the root of this checkout:

```sh
python3 skills/sufficit-frontend/scripts/install.py status --target all
python3 skills/sufficit-frontend/scripts/install.py install --target all --update
```

The installation guide explains `git fetch`, remote version comparison, diff revision, and fast-forward advance before upgrade. `current` compares with the local font, does not promise to be the latest remote version. already open sessions may keep catalogue in memory; installation was verified on disk and by readers, without restarting user tools. The new discovery takes place in the next turno/carregamento of the client.

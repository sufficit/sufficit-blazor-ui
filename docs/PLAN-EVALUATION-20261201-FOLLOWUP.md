# Plan: follow-up of the 2026-12-01 evaluation

Source: [EVALUATION-2026-12-01-claude-fable-5-2.md](evaluations/EVALUATION-2026-12-01-claude-fable-5-2.md).
Authorized by the owner on 2026-12-01 ("follow all the recommendations").
Finding ids (S, C, A, T) and improvement ids (I) are the ones used there.

Rule for every checkpoint: a regression test first or together with the fix,
unit suite and catalog checks green, commit and push to main. Nothing here is
released by a tag from this plan; releases keep following
[RUNBOOK-RELEASE.md](RUNBOOK-RELEASE.md).

## Step 1 — small fixes, no API break

| # | Item | State |
|---|---|---|
| 1.1 | I1 / S2: rail flyout coordinator per session instead of a static event; contract test forbidding static events and writable static state | Done |
| 1.2 | A1: actionable `SUIChip` named by its visible text (`ActionLabel` optional, no default) | Done |
| 1.3 | S3: icon validator rejects non-local `url()` in every attribute and any character reference | Done |
| 1.4 | S5: `SUILoadingButton` link gets `Rel` (default `noopener noreferrer` for another context), no `href` while disabled, `aria-disabled="true"` instead of an empty attribute | Done |
| 1.5 | C11: `--sui-primary` replaced by `--sui-color-primary` in the artwork; contract test for tokens read without fallback and declared nowhere | Done |
| 1.6 | A2: `SUIDateField` trigger exposes the selected date in its accessible name | Pending |
| 1.7 | A3: `SUISlidingTabs` keeps the label of a tab without icon on touch and narrow screens | Pending |
| 1.8 | C3: switch thumb driven by `:checked` so it works without a re-render | Pending |
| 1.9 | S4: guarded JS interop in the nine unguarded `OnAfterRenderAsync` paths and null-safe roots in `SUISlidingTabs.razor.js` and `SUITable.razor.js` | Pending |
| 1.10 | A4 / A6: control border and choice-card focus ring at 3:1 (visual change, baselines recaptured through the sanctioned workflow) | Pending |
| 1.11 | A5: tooltip dismissable with Escape and hoverable (WCAG 1.4.13) | Pending |

## Step 2 — owner action (repository settings)

| # | Item | State |
|---|---|---|
| 2.1 | S1: ruleset restricting creation of `v*` tags | Pending, needs the owner's decision on who may tag |
| 2.2 | S1: required reviewers on the `production` environment | Pending, same decision |
| 2.3 | T1: `publish.yml` gated on the showcase browser suite as well | Pending |
| 2.4 | S6: `PackageValidationBaselineVersion` bumped by the release script | Pending |
| 2.5 | Promote or retire `v2.26.1127.2159-rc.3` (three consumers pinned to it) | Pending, owner decision |

## Step 3 — contracts and agent surface

| # | Item | State |
|---|---|---|
| 3.1 | I5: accessible-name contract over every interactive component of the catalog | Pending |
| 3.2 | I8 / C5: loud setup failures (dialog, snackbar and toast without a host; unknown icon name) | Pending |
| 3.3 | I9: `llms.txt` and component manifest generated from the catalog and API baseline, published with the showcase | Pending |
| 3.4 | C2, C6, C7, C8, C9, C10: correctness defects in autocomplete, select, text field, tabs, data table and date field | Pending |
| 3.5 | C4: dialog stacking, backdrop drag and scroll lock | Pending (part of I4 if the native `<dialog>` move is taken first) |

## Step 4 — major 3 window

Executed together with [PLAN-MAJOR3-BREAKING-WINDOW.md](PLAN-MAJOR3-BREAKING-WINDOW.md),
not before the window opens.

| # | Item | State |
|---|---|---|
| 4.1 | I3: `SUIFieldShell` and `SUIInputBase<T>` | Pending |
| 4.2 | I4: overlay layer on `<dialog>` and the Popover API | Pending |
| 4.3 | I6: single-source token pipeline, provider tokens on the wrapper | Pending |
| 4.4 | I7: `ISUILocalizer` and `TimeProvider` | Pending |
| 4.5 | I10: render-mode matrix with static SSR tests | Pending |
| 4.6 | T4, T5, T6: XML docs gate over Razor `@code`, parameter naming, 400-line budget | Pending |

## Evidence

- 2026-12-01, items 1.1 to 1.5: unit suite 1,311 passed (1,280 before, 31 new),
  `check:css` and `check-catalog-examples.py` green, public API baseline
  regenerated for `SUILoadingButton.Rel` and the nullable `SUIChip.ActionLabel`.

## Limits

- Browser suites run in CI only; they were not run locally for this plan.
- 1.1 replaces a process-wide event by a table keyed weakly on the session's
  `NavigationManager`. The cross-session isolation is covered by bUnit with two
  service providers, not by a two-circuit browser test.

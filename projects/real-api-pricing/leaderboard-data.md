---
title: real-api-pricing leaderboard sources, merging and rebuild pitfalls
scope: repository swear01/real-api-pricing (fork of Fei-Craft/real-api-pricing)
status: verified
updated: 2026-12-27
---

# real-api-pricing leaderboards

Before saying a board "has no cost per task" or "only one reasoning effort", check the source's JSON, not our archive or the visible table. The archive holds only what the refresher collected.

## Where the full data is

- Artificial Analysis: `https://artificialanalysis.ai/api/evaluations/<slug>/models` returns every model × reasoning effort with score, tokens and total evaluation cost. Cost per task = total ÷ number of tasks (Terminal-Bench 66, Omniscience 3000); recheck the task count when the benchmark version changes.
- Vals AI: the page's props lack the effort. The page also loads `/_astro/benchmark_view_*.json`, whose rows have `reasoning_effort` or `compute_effort` and cost per test. The hash in the name changes, so read it from the page.
  Its leaderboards hold one effort per model. Lower efforts exist only in the study `https://www.vals.ai/research/reasoning-effort` (records are inside its `EffortScatter.*.js`). They use older benchmark versions and about half the tasks, so never copy them into a board as they are.
  For Vibe Code Bench, `scripts/estimate_efforts.py` scales them to the current version. The old and the new leaderboard grade the same runs (identical cost per task), so fit old against new scores on the logit scale. Estimates have `estimated_from` set and must stay out of best, frontier, search scores and static charts. After a version change they stop by themselves: collect a new study file and refit.
- Arena boards publish one setting for most models; missing efforts there cannot be collected.

`scripts/refresh_leaderboards.py` does all of this and writes dated archives to `data/research/`, which are append-only.

## Rules for boards

- A board with cost per task shows only that, never $/MTok.
- Keep a board if it covers many models and has a practical use, coding or not. Drop it if it is stale or covers few models.
- Several publishers of the same benchmark become one board (`scripts/merge_boards.py`): one row per model × effort, plain average, each source counted once. Before merging another set, compare the sources on the same model and effort; merge only if the mean gap is small.
- An unstated effort joins another source's level only if exactly one level is possible.

## Adding, merging or removing a board

A board is named in many places. Search the old id across `scripts config data/i18n web cli scripts/lib *.md`; the check scripts (`verify_*.py`), the chart scripts and `web` tests also hold board lists and counts. New model names go in `config/leaderboard-aliases.json`; new notes need zh and en in `data/i18n/adopted.en.json`; the reason goes in `DECISIONS.md`.

## Build and commit

- Chart build fails with missing `sharp` in a new worktree: run `npm ci` in the repository root first. It also needs matplotlib, from a venv.
- Generated files are built by CI. Before committing: `git checkout -- data/adopted.csv derived charts`, then check `git status` for untracked charts.
- The README charts on main change only when the PR from `bot/rebuild-artifacts` is merged. It opens without any CI run, because the workflow token does not trigger CI: close and reopen it, trigger the review, then merge. Its static charts use $/MTok on purpose.
- Look at the rebuilt PNGs of a changed board. The chart checks do not catch labels that lost the model name, and a check piped into `tail` hides its exit code.
- After the merge, open the live site and check the board list; a green deploy does not prove the data changed.

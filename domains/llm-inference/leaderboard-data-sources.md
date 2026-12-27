---
title: LLM leaderboard data, where to find cost per task and every reasoning effort
scope: domains/llm-inference
status: verified
updated: 2026-12-28
tags: [leaderboard, benchmark, cost-per-task, reasoning-effort, artificial-analysis, vals]
---

## Sources

- **Artificial Analysis:** `https://artificialanalysis.ai/api/evaluations/<slug>/models` returns every model × reasoning effort with score, tokens and total evaluation cost. Cost per task = total ÷ number of tasks (Terminal-Bench 66, Omniscience 3000). Recheck the count when the benchmark version changes.
  - A recent model may be missing because it is marked Deprecated as soon as its successor ships, which hides it from the default lists and disables Compare. Turn on Status → Deprecated on the releases page, or open its model page directly. The label is the site's own; the vendor may not have retired the model.
  - The scheduled retests cover speed, latency and errors. No fixed schedule is published for the intelligence score, so do not rely on it to detect a silent downgrade.
- **Vals AI:** the page props lack the effort. The page also loads `/_astro/benchmark_view_*.json`, whose rows have `reasoning_effort` or `compute_effort` and cost per test. The hash in the name changes, so read it from the page.
  - Its leaderboards hold one effort per model. Lower efforts are only in the study `https://www.vals.ai/research/reasoning-effort` (records inside its `EffortScatter.*.js`). They use older benchmark versions and about half the tasks, so do not copy them into the current board.
- **Arena boards** publish one setting for most models. Missing efforts cannot be collected there.

## Combining sources

- Before averaging two publishers of the same benchmark, compare them on the same model and effort. Merge only if the mean gap is small, and count each source once.
- The same effort name is not the same budget across model versions. One successor's `low` and `medium` used about 40% fewer output tokens, so its lower `low` score did not by itself show a weaker model. Compare the score together with tokens and cost per task.
- If a source does not state the effort, join it to another source's row only when exactly one level is possible.
- To scale scores from an older benchmark version, fit old against new on the logit scale using runs graded in both (identical cost per task shows that they are the same runs). Label the results as estimates, keep them out of rankings, and refit after a version change.

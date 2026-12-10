---
title: Upstream HAPI issue triage standard ("worth handling")
scope: tools/hapi/upstream-issue-triage-standard
project: hapi
status: active
updated: 2026-12-10
tags: [hapi, github, issue, triage]
redaction: passed
---

When asked which tiann/hapi issues are worth handling, use the 2026-07-13 standard:

- Filter: no assignee, no open PR and no PR merged since the issue was filed (search open and merged PR bodies by keyword, not only `#N` links; #2062 stayed open after merged #2066 covered it), not claimed in comments, gap still present on current `upstream/main` (verify in code).
- Report: date + open counts + main SHA; ranked table (issue, value/root cause, S/M/L); quick small ones; "looks open but don't pick" (has PR, already fixed, fork-only code, unreproduced); one pick per goal.
- Issues citing fork-only code are not actionable upstream. Check `git show upstream/main:<path>` before calling code fork-only: `peerSpawnDefaults` reached upstream via #1922 (merged 2026-11-02), so its bugs go to tiann/hapi (e.g. #2871). swear01/hapi has issues disabled.

Before retiring a PR for superseded behavior, read the current upstream implementation even when the original PR remains open. Record the replacement or reason and, when authorized to close it, verify the resulting state with `gh pr view`. [Prior closure examples](../../archive/tools/hapi/upstream-pr-triage-closures.txt)

When the user explicitly requests all open issues, establish the complete open list and track coverage before ranking selected items. Verify on the target host if the request calls for live end-to-end evidence. A bot requested for one historical task does not become policy for later PRs. See `git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/hapi/issue-triage-scope.md`.

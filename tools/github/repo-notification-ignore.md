---
title: "Ignoring a repo's mail with gh: misleading notifications scope message, and gh auth status failing on rate limit"
scope: tools/github
status: active
updated: 2026-12-28
tags: [gh, github-api, notifications]
---

To stop bot-review mail on your own pull requests, ignore the repository: `gh api -X PUT repos/OWNER/REPO/subscription -F ignored=true`. This also silences people and @mentions. Unwatching is not enough: you are notified as the author. Undo: `gh api -X DELETE repos/OWNER/REPO/subscription`.

- `GET …/subscription` returns `404 Not Found` when the repository has no subscription yet. `gh` then prints `This API operation needs the "notifications" scope`, which is misleading: the endpoint accepts `notifications` or `repo` (see the `X-Accepted-OAuth-Scopes` header). Try the `PUT` before asking anyone to re-authorize.
- `gh auth status` can report `Failed to log in` when only the rate limit is used up. Check with `gh api -i user`: `403` with `X-Ratelimit-Remaining: 0` means wait, not log in again.

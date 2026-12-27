---
title: "HAPI hub read-only API: export limit (413), paging cursors, 403 error code 1010"
scope: tools/hapi
project: hapi
tool: hapi
status: active
confidence: high
created: 2026-08-19
updated: 2026-12-28
tags:
  - hapi
  - hub
  - sessions
  - export
  - api
---

# Authentication

`POST /api/auth` with `{"accessToken":"<CLI_API_TOKEN>"}` returns a short-lived JWT for `Authorization: Bearer <JWT>`. It works on the hub's loopback endpoint and on the public URL.

- **401**: the token is wrong or was [rotated](rotate-cli-api-token.md).
- **403** with `error code: 1010`: the edge blocked Python's default `urllib` User-Agent. Send a custom one.

`GET /api/sessions` returns only sessions in the JWT namespace. Do not open the live SQLite database instead: it [crashes the hub](hub-sqlite-lock-crash.md).

# Session retrieval

- The CLI has no name lookup: match `metadata.name` in `GET /api/sessions`.
- `GET /api/sessions/:id` has `permissionMode` and `agentState.requests`, which show whether it is waiting for approval.
- `GET /api/sessions/:id/export` returns the session and visible messages in chronological order. Above 20,000 visible messages it returns `413` with the count and limit.
- For larger sessions, page with `GET /api/sessions/:id/messages?limit=<n>&beforeAt=<timestamp>&beforeSeq=<seq>`.

# Logs can contain tokens

Supervisor or tunnel logs can contain bearer tokens in SSE query URLs. Redact query strings before keeping any output, including service-status output.

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。

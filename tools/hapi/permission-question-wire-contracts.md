---
title: Permission replies must not turn a denial or a skip into consent
scope: tools/hapi
project: hapi
tool: agent protocol adapters
status: needs-review
confidence: medium
tags:
  - hapi
  - permissions
  - acp
  - protocol
  - safety
created: 2026-08-20
updated: 2026-12-25
---

# Denial boundary

- **A denied ACP request ran anyway.** Some requests offer only an allow option.
  A handler that falls back to `options[0]` when no `reject_*` option exists then
  selects allow. For a denial, answer `cancelled` instead. Check every handler
  (`PermissionAdapter`, `AcpPermissionHandler`, and the Grok, OpenCode and Copilot
  ones) with a request whose only option is `allow_once`.
- `POST /permissions/<id>/deny` without a `decision` means abort for Codex: the
  whole turn stops. Send `{"decision":"denied"}` to refuse only that request.
- Approving a question with an empty body dismisses it on Claude while the hub
  still answers `ok`. Leave a question pending until someone sends real answers.
- A hub `ok` does not prove the agent used a value. Claude ignores an unknown
  effort with only a warning, and a `null` model or effort means something else
  for each agent (Pi turns thinking off, shared Codex rejects a null model).

# Question boundary

Permission and question protocols are flavor-specific. Claude Code answers
may be keyed by question text, Codex request-user-input uses nested stable
identifiers, and Cursor ACP uses stable question and option identifiers with
only a limited label fallback. Do not translate these shapes through one
untyped generic answer map.

A headless or legacy adapter that emits a synthetic `skipped` result has not
received operator consent. It must be surfaced as no-answer, blocked, or an
explicitly non-consenting outcome. Only a narrowly identified compatibility
marker may be intercepted; real legacy traffic must remain visible.

A historical headless `cursor-agent` case returned `questions skipped` with
`is_error=false` where no question UI was available. Require evidence from the
operator or a verified interactive UI before treating any response as consent.

This note remains `needs-review` until the released adapters and their
operator-approval paths are verified together.

A synthetic Claude mapping case dropped a selected answer when the adapter
skipped entries with empty question text. The fixture isolates data loss in
the mapper, but does not establish whether live Claude emits empty text or
how often it hangs. Verify actual provider identity and handle missing fields
explicitly, including multi-question partial answers.

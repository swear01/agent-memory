---
title: Composer model/effort chips need the session model written back by the launcher
scope: tools/hapi
tool: HAPI web composer, ACP launchers
status: active
confidence: high
created: 2026-12-10
updated: 2026-12-10
tags:
  - hapi
  - agy
  - composer
  - model-picker
source_refs:
  - hapi:web/src/components/AssistantChat/HappyComposer.tsx
  - hapi:web/src/components/SessionChat.tsx
  - hapi:cli/src/agy/runAgy.ts
  - hapi:cli/src/agy/agyAcpRemoteLauncher.ts
  - https://github.com/tiann/hapi/pull/2868
---

# Trigger

A flavor shows no inline model / effort buttons in the composer bar (Claude
shows `model ▾` and `effort ▾`), only the gear sheet, and the sheet marks no
model as selected.

# Cause

The inline buttons are generic: `modelValueLabel` / `effortValueLabel` render
only when the session's `model` (and effort) on the hub are non-null. The web
does not branch on flavor here. Any launcher that leaves `session.model` null
when the user did not request a model hides them. agy ACP (before #2868) kept
the reported `currentModelId` only for round summaries; Cursor writes the ACP
model back to the session.

# Diagnose before touching the web

1. Read the session via the hub API (`GET /api/sessions/<id>`): compare
   `model` / `effort` with the `round-summary` message's `model`.
2. Compare against a Claude session in the same state (active vs inactive);
   inactive state also hides chips for flavors whose `onModelChange` /
   catalog are gated on `session.active`.
3. Screenshot the live web with Playwright using `/#token=<CLI_API_TOKEN>`
   (read the token from the environment, never print it); import Playwright by
   absolute path from the repo's `node_modules` when the script lives outside
   the repo.

# Fix pattern

Adopt the backend-reported model into the launcher's own selection state (for
agy, `runAgy`'s `sessionModel`), not only the session object, or the next
config sync overwrites it back to null. When only an effort was requested,
adopt the reported model's base so the effort suffix is not lost.

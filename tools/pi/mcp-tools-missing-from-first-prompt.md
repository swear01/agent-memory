---
title: Pi first prompt lacks MCP tools, or read/edit/write stay missing after a model switch
scope: Pi extensions that change the tool list, such as minimal-harness.ts; HAPI Pi sessions
status: active
updated: 2026-12-24
---

# Symptom

- Right after Pi starts, the model says an MCP tool (for example `mcp__hapi__list_peers`) "isn't available in this session". The MCP server is up and logs no rejected request, and a later prompt works.
- After switching from an `-astra` or `-sol` model to a stock one, `read`, `edit` and `write` stay missing.

# Cause

An extension edits `systemPromptOptions.selectedTools` in `before_agent_start`. That edit fixes the tool list for the run, before Pi has finished waiting for MCP servers, and it also stays on the live tool list for later models.

# Action

- `minimal-harness.ts` no longer does this. If the symptom is back, check that `~/.pi/agent/extensions/minimal-harness.ts` calls `pi.setActiveTools`; if not, copy the file from the `minimal-harness` shelf skill. Running sessions need a restart.
- A session whose tools the old version removed does not get them back: start a new one.
- In any extension, change tools with `pi.setActiveTools()`. MCP tools that register later are still added. Pi keeps the active list across model switches and resumes, so record what was removed with `pi.appendEntry()` and give it back.

# Check

Do not ask a model whether it sees the tool. Run `tests/test_pi_extension.py` of the `minimal-harness` skill: it starts the real Pi with a fake model and a slow MCP server, and reads `tools` from each request. Start Pi's `dist/bundle/cli.js` directly for this, because the `pi` launcher looks for it in the replaced `HOME`.

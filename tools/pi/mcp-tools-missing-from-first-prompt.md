---
title: Pi first prompt lacks MCP tools with the minimal-harness extension
scope: Pi with minimal-harness.ts, including HAPI Pi sessions
status: active
updated: 2026-12-24
---

# Symptom

Right after Pi starts, the model says an MCP tool (for example `mcp__hapi__list_peers`) "isn't available in this session". The MCP server is up and logs no rejected request. A later prompt works.

# Cause

For models whose name ends in `-astra` or `-sol`, `minimal-harness.ts` assigns `systemPromptOptions.selectedTools` in `before_agent_start`. That freezes the tool list before Pi's own MCP extension has finished waiting for the server. It happens whenever the prompt is already queued when Pi becomes ready, so a slow cold start triggers it.

# Action

- Do not blame HAPI or the MCP server first. Repeat without the extension.
- Send the prompt again once Pi is up.

# Check

Do not ask a model whether it sees the tool. Point Pi at a fake local provider (`models.json` in a fresh `PI_CODING_AGENT_DIR`) and read `tools` in the first request. With the extension the MCP tool is missing; without it, it is there.

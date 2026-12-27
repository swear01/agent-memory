---
title: "Pi first prompt lacks MCP tools, or tools stay missing after a model switch"
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, extension, mcp, setActiveTools, selectedTools]
---

# Pi first prompt lacks MCP tools, or tools stay missing after a model switch

Applies to any Pi extension that changes the tool list.

## Symptom

- Right after Pi starts, the model says an MCP tool "isn't available in this session". The MCP server is up and logs no rejected request, and a later prompt works.
- After switching from a model for which an extension removed tools to another one, `read`, `edit` and `write` stay missing.

## Cause

An extension edits `systemPromptOptions.selectedTools` in `before_agent_start`. That edit fixes the tool list for the run before Pi has finished waiting for MCP servers, and it stays on the live tool list for later models.

## Action

- Change tools with `pi.setActiveTools()` instead. MCP tools that register later are still added.
- Pi keeps the active list across model switches and resumes, so record what was removed with `pi.appendEntry()` and give it back.
- Restart running sessions. A session whose tools were already removed does not get them back: start a new one.

## Check

Do not ask a model whether it sees the tool. Start the real Pi with a fake model endpoint and a slow MCP server, and read `tools` from each request. With a replaced `HOME`, start Pi's `dist/bundle/cli.js` directly.

私人細節：用 qmd.sh --private 搜尋「minimal-harness Pi 擴充」

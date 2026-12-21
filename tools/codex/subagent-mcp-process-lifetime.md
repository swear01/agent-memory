---
title: Codex sub-agent MCP servers live until the parent Codex exits
scope: Codex CLI sessions under HAPI that spawn sub-agents; process cleanup on fleet hosts
status: active
updated: 2026-12-22
---

## Symptom

A host shows dozens of `hapi mcp` (at the time also `context7-mcp`) processes. They look like orphans from closed sessions.

## Cause

Each Codex sub-agent starts its own MCP servers (`hapi mcp`, at the time paired with `context7-mcp`). Ending the sub-agent does not stop them. They stay a child of the parent `codex` process until that process exits. Observed with codex-cli 0.177.3.

## Action

- Before killing, map each pair to its owner: follow the parent PID to the `codex` (or `claude`) process, then to its HAPI session id.
- Pairs whose parent `codex` is still alive belong to a live session. Do not kill them; they are released when that session's Codex exits (archive the session if it is finished).
- Only pairs whose parent is gone (reparented to PID 1) are real orphans and safe to kill, by PID.

## Verification

Kill by PID, not `pkill -f` (it matches its own wrapper).

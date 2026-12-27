---
title: Dozens of old `hapi mcp` processes - Codex sub-agent MCP servers live until the parent Codex exits
scope: tools/codex
status: active
updated: 2026-12-28
---

Each Codex sub-agent starts its own MCP servers (`hapi mcp`, at the time paired with `context7-mcp`). Ending the sub-agent does not stop them: they stay children of the parent `codex` process until that process exits. Observed with codex-cli 0.177.3.

So hours-old processes under a live `codex` are not leftovers. Closing sub-agents does not release them; only the session's exit does (archive the session if it is finished). Only those reparented to PID 1 are orphans; kill those by PID, not `pkill -f` (it matches its own wrapper).

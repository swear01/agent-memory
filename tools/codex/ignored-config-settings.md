---
title: Codex ignored MCP type and legacy feature settings
scope: Codex configuration and transfer_MAC fleet MCP rendering
status: active
updated: 2026-12-21
---

## Root cause and fix

Codex ignores the legacy `features.rmcp_client` entry and the `type` field of `mcp_servers.<name>` (seen on 0.159.x). It selects the MCP transport from `command` or `url`, so the TOML adapter must omit the canonical `type` discriminator. Keep `type` in the shared `servers.json` and for other clients that use it.

The canonical `transfer_MAC` renderer is `scripts/sync-ai-agent-configs.py` (`render-mcp`, supports `--dry-run`, idempotent).

A reported `[features.guardianv2].thread_context` deprecation was absent from the live configuration and effective config layers, and a fresh app-server initialization did not reproduce it. Do not claim to have removed a field that was not present, or infer that an already-open app has refreshed its displayed warning.

## Fleet homes

Write once to the shared NFS home used by mazu, athena, cthulhu, and valkyrie, then verify every host independently. Zeus's HAPI runner uses the separate `su_zeus` home; the default `zeus` SSH account reads the other shared home and is insufficient for runner verification. Oracle has another independent home. Existing processes may retain previously loaded settings.

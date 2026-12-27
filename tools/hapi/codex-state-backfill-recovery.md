---
title: Recover HAPI Codex sessions from an interrupted state DB backfill
scope: tools/hapi
project: hapi
tool: Codex app-server
status: active
confidence: high
tags:
  - hapi
  - codex
  - sqlite
  - backfill
  - recovery
created: 2026-08-26
updated: 2026-12-28
---

# Interrupted Codex state DB backfill

Codex 0.149.0 records rollout-metadata migration state in the host-local
`sqlite_home` database. A worker owns a 900-second lease. If it exits while the
row is `running`, another startup waits up to 30 seconds and may make a HAPI
app-server launch look like a runtime crash.

If no live worker exists and `updated_at` is older than the lease, start Codex
directly on that host, outside HAPI, and let it run until the state is `complete`
(observed once, with 0.149.0). Do not delete or replace a healthy database.

The 30-second wait does not bound a stuck read. In 0.169.1 and 0.170.0 startup
awaits `backfill_sessions` directly and checks the limit only afterwards
([state_db.rs](https://github.com/openai/codex/blob/rust-v0.169.1/codex-rs/rollout/src/state_db.rs#L149)),
so a rollout directory on a hanging NFS mount can block much longer. Look at the
storage first. Downgrading from 0.170.0 to 0.169.1 or 0.169.0 does not avoid the
gate: the state code and migrations are the same (source comparison; no downgrade
was run). An older version working on another host does not show that it skips the
wait.

- 執行中出現的 `stale arg0 temp dirs` 清理警告不是崩潰原因。其他 agent 運作時不要清理共用 temp 狀態。

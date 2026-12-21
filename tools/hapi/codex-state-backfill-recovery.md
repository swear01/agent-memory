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
updated: 2026-12-22
---

# Interrupted Codex state DB backfill

Codex 0.149.0 records rollout-metadata migration state in the host-local
`sqlite_home` database. A worker owns a 900-second lease. If it exits while the
row is `running`, another startup waits up to 30 seconds and may make a HAPI
app-server launch look like a runtime crash.

Confirm the runner, Codex login, `sqlite_home`, DB integrity, active Codex
processes, and the `backfill_state` row before changing anything. Do not delete
or replace a healthy database. If there is no live worker and `updated_at` is
older than the lease, start Codex directly on that host and let it run until
the state becomes `complete`; a short HAPI launch timeout is not long enough for
a large shared rollout directory.

- 實際案例中，直接執行 Codex 0.149.0 的 YOLO exec 接手了過期的 lease，並把 backfill 推到 `complete`。這只是一次觀察。
- 用 `codex doctor --json` 檢查安裝、auth、網路、database integrity 與 host-local `sqlite_home`。
- 執行中出現的 `stale arg0 temp dirs` 清理警告不是崩潰原因。其他 agent 運作時不要清理共用 temp 狀態。

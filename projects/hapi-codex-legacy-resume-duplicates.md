---
title: HAPI Codex 舊 session resume 重複歷史（#2086）— 以 codexLegacyTurns 略過舊 turn
scope: projects/hapi-codex-legacy-resume-duplicates
project: hapi
status: active
confidence: high
evidence: 2026-12-21 核對 fork origin/main（v0.37.3.10）含 tiann/hapi#2099 合併 commit fe1a68336。
created: 2026-10-22
updated: 2026-12-21
tags:
  - hapi
  - codex
  - replay
  - metadata
---

- `runCodex` 已全面改走 shared projection（`cli/src/codex/shared/`）；bind 時 replay 整個 native thread，靠 `codex:<thread>:...` stable localId 讓 hub 去重。舊 launcher 寫的 agent row `local_id` 是 NULL → 全部重插、時間變 resume 當下。
- 修法（tiann/hapi#2099，已合併並在 v0.37.3.10）：bootstrap 把 row 標為 legacy，首次 bind 把該 thread 既有的 turn id 記進 `metadata.codexLegacyTurns`，replay 只略過這些 turn，之後的 turn 照常用 stable id 重播。標記寫不進去就拒絕 bind，不靜默重複。
- 判斷 legacy 的坑：bootstrap 會先把 `capabilities.concurrentClients` 改成 true，所以必須在 `bootstrapExistingSession` 的同一次 metadata 寫入裡從原始 row 判斷並寫 legacy marker，capture 成功才清掉。`concurrentClients` 是 shared launcher 的 provenance 標記（舊 launcher 從沒設過）。
- 新 binding 要把空的 legacy 記錄跟 `codexSessionId` 同一次寫，否則中斷的首次 import 會被誤判成 legacy。
- 子 thread 讀失敗 → 該 thread 之後整段重播（可能重複舊 row 一次，但不會藏掉後續 turn）。
- HAPI Bot 對 metadata 遷移的 crash/restart 窗口抓得很細；類似遷移一開始就要設計「持久化 marker + 可恢復」。

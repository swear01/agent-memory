---
title: HAPI spawnPeer 遇到 ambiguous HTTP 回應時要重用同一個 remitId
scope: tools/hapi
tool: HAPI spawnPeer / Hub / CLI / MCP
status: active
created: 2026-08-20
updated: 2026-12-22
tags:
  - hapi
  - spawn
  - retry
  - idempotency
---

# spawnPeer 遇到 ambiguous HTTP 回應時的重試身分

`spawnPeer` 使用 `validateStatus: () => true`，所以 gateway 502／504 會走一般 response 分支，而不是 transport catch。此時 Hub 可能已經建立 child。

- 只有明確的 Hub 結構化失敗（`type: error` 且有字串 `code`）能排除一般 ambiguous response。
- 其他錯誤、格式不完整的 success、回傳 remit ID 不符時，都要保留原請求的 `remitId`。
- 清理未確認時也保留原 ID，不能信任錯誤回應中的另一個 ID。
- JSON、一般 CLI 文字與 MCP 錯誤都要提供同一 ID，讓呼叫者用相同參數重試。

目前只有 HTTP mock 與 CLI 單元測試，尚無實際 gateway 整合測試。

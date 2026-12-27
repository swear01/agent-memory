---
title: Codex 設定改了沒生效：自動壓縮提早、切換 YOLO 要等下一輪、舊欄位被忽略、棄用警告點名不存在的欄位
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, config, auto-compact, context-window, yolo, mcp, deprecation]
---

- 已開著的程序沿用舊設定，先開新 session 再判斷。各主機的 home 不同時，用實際執行 Codex 的帳號驗證，它的 home 可能和 SSH 登入的不同。
- context window 只用設定值的 95%（500K 實際約 475K）；自動壓縮最晚在 90% 觸發。想在 400K 壓縮，就保留 500K 窗口，只設壓縮值（2026-12）。
- 執行中切換 YOLO 只記成 `thread_settings_applied`，下一個 turn 的 `turn_context` 才有新值（CLI 0.156.1）；要立即生效就中斷這輪再送訊息。相關：[HAPI 權限模式與卡住的核准](../hapi/spawn-permission-mode-stuck.md)

## 被忽略的欄位（0.159.x）

- `features.rmcp_client` 和 `mcp_servers.<name>` 的 `type` 都會被忽略；transport 由 `command` 或 `url` 決定。同一份 MCP 清單要產生給多個 client 時，共用清單保留 `type`，只在 Codex 的 TOML 輸出省略。
- 棄用警告可能點名設定檔裡沒有的欄位（曾見 `[features.guardianv2].thread_context`）。先查實際檔案、生效的各層設定和新啟動的 app-server，再說已移除。

私人細節：私人庫 `tools/codex/personal-setup-and-preferences.md`

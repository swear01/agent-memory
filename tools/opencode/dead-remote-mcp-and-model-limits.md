---
title: "OpenCode 1.x 卡住沒有輸出：連不上的 remote MCP 或殘留的 serve；遠端無瀏覽器登入"
scope: tools/opencode
status: active
updated: 2026-12-28
---

第 1 版（1.17–1.18）實測；第 2 版的差異見 [套件改名與遷移](v2-package-and-migration.md)。

- **`models`、`run`、TUI 都卡住，沒有錯誤。** 設定裡有一個 remote MCP，但它的伺服器沒在跑。用 `mcp: {}` 覆寫設定再試，能動就是它。殘留的 `opencode serve` 占著資料庫也會讓 `run` 卡住。
- **遠端機器登入 ChatGPT。** `opencode providers login -p openai -m "ChatGPT Pro/Plus (headless)"` 會印出網址和代碼，代碼約 5 分鐘過期，等人在螢幕前再產生。一般的瀏覽器流程在非互動 shell 會沒有輸出地卡住。
- **互動 shell 正常，SSH 或自動化回 `Missing API key`。** key 只寫在 `.bashrc`，非互動 shell 讀不到。改存進 OpenCode 自己的 `auth.json`。
- 檢查 `auth.json` 時只印欄位名稱。遮罩規則漏掉 `access`、`refresh` 時會把 token 印出來。

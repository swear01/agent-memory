---
title: "pi-web-access 搜尋失敗：credential 空值、shell 展開與 dash"
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, pi-web-access, web-search, dash, credential, command-failed]
---

# pi-web-access 搜尋失敗：credential 空值、shell 展開與 dash

實測 `pi-web-access` 0.25.0 與 0.48.0。版本差異大，先核對目前安裝的版本與設定。

## `command-failed`：憑證檔要連 dash 都能 parse

症狀：`Error: Exa credential resolution failed: command-failed`，`Provider: unknown`。

- 0.48.0 用 node `exec` 跑 credential command，Linux 上是 `/bin/sh -c`，Ubuntu 的 `/bin/sh` 是 `dash`。
- 被 source 的憑證檔若有 bash 才合法的語法（例如函式名帶 hyphen 的 `my-helper() { … }`），dash 會 parse 失敗（exit 2）並中止，前面的 `export` 也不執行，輸出是空的。
- 修法：憑證檔只留 `NAME=value`，函式與 alias 放 rc 檔。所有 provider 共用同一種指令時，一個語法錯誤會讓全部失效。
- 檢查用 `dash -n <file>`。有些系統的 `sh` 是 bash，`sh -n` 會誤判通過。

## `command-empty`／`environment-empty`

- 0.25.0 遇到空 credential 直接失敗，不會退回 keyless Exa MCP。沒有值的引用整行刪掉，不要留空佔位值。
- 雙引號包 `sh -c` 會讓外層 shell 先把 `${X:-}` 展開成空，內層要用單引號。helper 用 `${!k}` 時需要 Bash。
- 只追加的合併可能因為已有空的 placeholder 行而跳過該填的項目，應從憑證來源重新產生設定。

## 為什麼沒有自動換 provider

0.48.0 的 auto 鏈只在一般錯誤時換下一個 provider，憑證類錯誤（`CredentialResolutionError`）會直接拋出，而 `isExaAvailable()` 固定回 true，所以一定先選 exa。只能修憑證來源或改設定。

## 其他

- Firecrawl 在 0.25.0 沒有預設 base URL，要設 `firecrawlBaseUrl`。402 不能只憑過去的費用判定原因。
- 驗證：逐條跑 `~/.pi/web-search.json` 裡的 `!` 指令，只看 rc 與輸出長度，不顯示值；最後實際呼叫一次 web_search，看回傳的 `Provider`。

私人細節：用 qmd.sh --private 搜尋「Pi 擴充部署 bash timeout」

---
title: HAPI 新增 session 設定欄位的檢查清單，與常見回歸
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, session-config, resume, migration, code-review]
---

# HAPI 新增 session 設定欄位的檢查清單

下列項目在第一次送審前一次做完；兩個 PR（#1009、#1245）逐點修 bot 意見，各跑了五輪以上。

## 三態要一路保留

`undefined`＝沒設定過、`null`＝明確選 Default、具體值＝明確選擇。容易漏的地方：

- 沒設定的 session 變成「明確 Default」：RPC 回應或 bootstrap 把 `undefined` 收成 `null`，keepalive 再存起來。Codex 的 `currentServiceTier` 曾這樣蓋掉 Fast 或帳號預設。未設定時回應中應省略該欄位。
- 選 Default 沒效果：送出端用 truthy 判斷，把 `null` 丟掉。
- 合併／去重 session：目標是 `null` 時不可被來源值蓋掉；目標是 `undefined` 時才沿用來源值。兩種都要測。
- Resume：明確 Default 也要傳到 spawn 參數（例如 `--personality default`），否則重開後回到帳號預設。

## 要走過的每一條路徑

1. 新欄位要同時出現在 shared types、hub、web、CLI、keepalive、push。新增 required 欄位後 typecheck 失敗時，先查 production 的 Session literal 有沒有漏，不要只改測試 fixture。
2. DB migration：上游若已用掉同一個 schema 版號，改用下一號。既有 migration 測試寫死最終版號，要一起改。
3. Spawn／resume RPC 是**位置參數**：新參數加在最後面。插在中間會把 `existingSessionId` 往後推，讓別的 agent resume 失敗；型別不一定擋得住。
4. REST、live RPC、slash、啟動參數共用一個 guard。對 remote、offline、read-only 或 `controlledByUser` session 擋下的操作，API 和 CLI 也要擋。被拒絕的 slash 指令在本地消費掉，不可當成一般 prompt 送給模型。
5. 啟動時的驗證放在 lifecycle cleanup 的範圍內，拋錯才會清理。當機留下的 lock 不可當成仍在使用。

## 模型能力判斷

- 只有 catalog 明確寫 `supports…: false` 才清掉或拒絕。Catalog 沒載入、或是自訂模型，視為「未知」並放行。
- 換到不支援的模型時先清欄位；模型切換失敗要還原。

## Codex 的 Fast／Standard

這是 service tier，和 reasoning effort 是兩件事；Reserve 額度又是另一條，見 [Luna Reserve](codex-luna-reserve.md)。選單切換成功不代表請求已生效，要核對實際 wire 值和重新連線後的設定。

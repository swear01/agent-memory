---
title: HAPI 的 Cursor 模型選單不對：缺新模型、選了又跳回、選項數量暴增或只剩一個
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, cursor, acp, model-picker, cache, cursor-models.json, keepalive]
---

# HAPI 的 Cursor 模型選單不對

`Cannot use this model: …` 與 Auto 的問題見 [Cursor Auto 與 effort](cursor-picker-auto-and-effort-wire.md)。

## 缺新模型：清掉 runner 的 cursor-models.json

症狀：某台機器的選單少了新模型，但該機 `agent models` 已列出，各機 cursor-agent 版本也相同。

- 原因是 runner 的快取 `$HAPI_HOME/cache/cursor-models.json`（預設 `~/.hapi/cache/`）。重新查詢只更新 mtime，內容仍是舊清單，所以看 mtime 判斷不出來。
- 先用 `grep -q <new-model-id>` 確認快取沒有新模型。把檔案改名成 `.bak-<date>`，再打 `GET /api/machines/<id>/cursor-models`，回應的 `availableModels` 要有新的 `modelId`。不用重啟 runner，不影響 session。
- ACP 活躍鎖存在時，缺快取可能直接得到空清單。

## 選了模型又跳回、選項數量不對

來自 2026-06 的 ACP 遷移（#799，Cursor CLI `2026.06.02-8c11d9f`）。單元測試全綠、實機仍反覆壞掉，因為 mock 的 catalog 比真實回傳漂亮。先抓 `session/new` 的原始 JSON，再改 UI。

- **兩套 ID。** `agent --list-models` 約 130 筆扁平 SKU（`gpt-5.5-high-fast`）；不帶 `parameterizedModelPicker` 的 ACP 回 28 筆完整 wire，每個 base 只有一筆。清單暴增、只剩 Default 加一筆、或 effort 只有一個選項，先查資料來自哪一套。列得出 variant 不代表切得過去。
- **`agent --list-models` 會讓執行中的 `agent acp` 以 exit 143 結束**（當時版本），症狀是新 session 一建立就 inactive。查詢要避開活著的 ACP。鎖只能由 Cursor 取得，被其他 agent 的 ACP 佔用會讓 Cursor 清單變空。
- **Session 內與新建頁的查詢在不同 process**，可能一邊正常一邊壞。兩處和清掉快取的冷啟動都要測。
- **每 2 秒的 keepalive 會用舊 model 蓋回 Hub 剛存的值**，只要 CLI 等 ACP 套用完才更新 `session.model`。前端 `useEffect` 在 catalog 重載時改寫 `model` 也有相同症狀，兩條都要查。
- **從 New Session 點 Browse 選資料夾會整頁 remount**，表單 state 消失。離開前存草稿，回來再還原。
- 該版 `agent acp` 不送 `usage_update`，也沒有查用量的 RPC。沒有真實數值就不顯示 context，不要用字數估算。

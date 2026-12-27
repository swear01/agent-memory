---
title: 用 Codex hook 在額度用完時停工：從 session 記錄讀 rate_limits；被 hook 擋下的訊息會消失
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, hooks, quota, rate-limits, token_count]
---

想在訂閱額度用完時擋下新請求、保留點數，可以自寫 hook。以 Codex CLI 0.177.3 實測。

- **額度來源**：Codex 每次回覆後都把額度寫進 session 記錄（`token_count` 事件的 `rate_limits`）。hook 從輸入的 `transcript_path` 讀，約 0.05 秒。多個 session 可共用一份快取，取較新者。
- 不要每次提示都啟動 app-server 查詢：平常 0.5–1 秒，NFS 卡住時可達 15 秒，訊息會一直等到 hook 結束。
- 只有沒有紀錄、額度已重設、紀錄顯示該停，或接近上限且紀錄已過幾分鐘時，才即時查 `account/rateLimits/read`。**擋下前一定要即時確認**，因為被擋的 session 不會再產生新紀錄。
- primary 可能只有週額度，要檢查所有可用視窗。即時查詢失敗時重試一次，仍失敗就沿用幾分鐘內的紀錄，沒有就放行，不要把未知狀態寫成停工。
- [Codex hooks](https://learn.chatgpt.com/docs/hooks) 的 PreModelRequest 只適合診斷。PostToolUse 用 additionalContext 指示停止，看到的是前一次回覆的額度；不要用 decision block 取代工具結果。
- 驗證：用 hooks/list 確認命令 enabled、trusted，再實際執行命令。變更路徑或 hook 順序後要複查，已開的程序未必熱載入。
- 已送出與並行的請求仍可能扣點，無法保證零扣點。

## UserPromptSubmit hook 擋下的訊息會整則消失

- 特徵：session 記錄沒有使用者訊息，`last_agent_message` 是 `null`，turn 不到 1 秒就結束；前端可能只顯示閒置或「送達狀態不明」。解除限制後要自己再送一次。
- app-server 的 `hook/completed` 事件內含擋下的原因，但沒有欄位能對回是哪一則排隊訊息。可以把原因顯示成通知，不要據此把某一則訊息標成被拒。

私人細節：私人庫 `tools/codex/quota-guard.md`

---
title: "HAPI remote 看不到 Claude hook 輸出，或看起來沒有執行 idle compact"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, claude, hook, systemMessage, additionalContext, compact, stream-json]
---

# HAPI remote 看不到 Claude hook 輸出或 idle compact

2026-12-20 以 HAPI remote 的同一組參數（`--output-format stream-json --verbose`）實測。當時上游沒有對應 issue 或 PR；之後是否已修，未驗證。

## Hook 有觸發，網頁沒反應

| hook 輸出 | Claude 送出的內容 | HAPI 的處理 |
|---|---|---|
| `systemMessage` | `system`／`informational`，如 `PostToolUse:Write says: …` | 丟掉：`shared/src/messages.ts` 的可見清單沒有 `informational` |
| Stop hook 的 `decision: block` 加 `reason` | `user` 訊息 `Stop hook feedback:\n…`，帶 `isSynthetic: true` 與 `hook_feedback` | 隱藏：`sdkToLogConverter.ts` 把 `isSynthetic` 轉成 `isMeta` |
| `additionalContext` | 串流裡完全沒有 | HAPI 收不到，改 HAPI 也無法顯示 |

- TUI 的 `statusMessage` 進度提示也不在 remote 串流裡。
- 要讓使用者看到 hook 結果，hook 要另外輸出 `systemMessage`，而且 HAPI 要放行 `informational`。

## Plugin 自己發起的 compact 看起來沒執行

比對本機紀錄與 hub，35 次 compact 全部都有存進 hub。看似沒觸發是顯示問題：

- 「Compaction started」、忙碌狀態、摘要卡片和 context 用量更新，只接在「從 HAPI 送出的 `/compact`」那條路徑。plugin 發起的約 40 秒內仍顯示閒置，上方用量要到下一次回覆才下降。
- 跑完只多一行淡色的 `Conversation compacted` 和一個 `Compacted` 指令區塊。精簡檢視會藏掉前者。
- remote 送的欄位是 `compact_metadata`，網頁讀 `compactMetadata`，所以觸發方式固定顯示 `auto`、壓縮前 token 數為 0。這兩個值不能當證據。

判斷有沒有壓縮，查該 session 的 compact 標記與時間，不看用量數字。閒置 compact 的設定見 [auto-compact 門檻](../claude-code/compaction-threshold-and-idle.md)。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 維護版帶了哪些修正」。

---
title: HAPI 的 Cursor 與 Claude Code、Codex 對齊：哪些是 HAPI 的錯，哪些是 Cursor ACP 的限制
scope: tools/hapi
tool: HAPI Cursor ACP launcher
status: active
updated: 2026-12-28
tags: [hapi, cursor, acp, permission-mode, rewind, parity]
---

# HAPI 的 Cursor 對齊

2026-11-27 至 28 以當時的 Cursor CLI 實測。下列上游 PR 當時都未合併；先查 PR 狀態，再判斷手上的版本有沒有。

## Cursor 端的限制

- 遠端 ACP 只公告 Agent、Plan、Ask。Smart Auto 走另一套機制，要在原生終端操作，用 `/auto-review status` 查。
- ACP 沒有原生 Fork、Rewind，見 [Fork／Rewind 的一致性](conversation-fork-rewind-consistency.md)。
- 部分版本切回 Auto 要等回合結束並重啟續接，見 [Cursor 的 Auto](cursor-picker-auto-and-effort-wire.md)。

## HAPI 端容易再犯的錯

- **先顯示成功，沒等原生端確認。** Cursor 拒絕切 Plan／Ask 時，畫面仍可能顯示已切換（[#2628](https://github.com/tiann/hapi/pull/2628)）。
- **排隊訊息的權限。** 以 Ask 送出的訊息，不能因為後來選了 YOLO 就用更寬的權限執行。取消一則被拒的訊息後，也要確認後面的訊息會繼續。
- **核准範圍。** 請求只提供「允許一次」時，不能顯示「整個會話允許」（[#2637](https://github.com/tiann/hapi/pull/2637)）。
- **模型選單。** 點基礎模型就送出預設變體，再選強度又送一次。瀏覽選單不應改設定；部分參數套用失敗要重讀實際值（[#2633](https://github.com/tiann/hapi/pull/2633)、[#2635](https://github.com/tiann/hapi/pull/2635)）。
- **待辦與提問。** Cursor 區分增量合併與整份取代，也區分 skipped 與 cancelled，不能混成一種（[ACP 文件](https://cursor.com/docs/cli/acp)）。
- **編輯結果分批到達。** 先來路徑，完成時才有 diff；只處理第一筆就只看得到檔名或 JSON（[#2632](https://github.com/tiann/hapi/pull/2632)、[#2634](https://github.com/tiann/hapi/pull/2634)）。
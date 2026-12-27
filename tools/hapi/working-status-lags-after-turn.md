---
title: "HAPI 狀態不準：回合結束仍顯示工作中、本機模式一直閒置、spawn_selection_mismatch"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, thinking, keepalive, volatile, local-mode, status, claude, hooks, spawn_selection_mismatch]
---

# HAPI 狀態不準

網頁送出訊息後，hub 會先自行打開 thinking，最多 15 秒，再由 agent 接手。剛送出時的「工作中」不代表 agent 已收到。

## 回合結束後多停 2～25 秒

- **症狀**：agent 1～2 秒就回完，狀態卻多停 14～22 秒。所有 agent 都會（2026-12-22 隔離環境實測）。
- **原因**：`cli/src/api/apiSession.ts` 用 Socket.IO 的 volatile emit 送 thinking 變化，連線忙碌時會被丟掉，要等下一次 10 秒心跳才更正。
- **有效的修法**：狀態「改變」用一般 emit，只有週期心跳維持 volatile。Claude、Cursor、agy、Pi 修後約 0.5 秒內關閉；Codex、Grok 沒有重測，是否已進上游未驗證。

## 新 session 誤報 `spawn_selection_mismatch`

同一個機制（PR #1771，0.30.x 的 atomic spawn）：初始 runtime 也用 volatile emit，transport 還沒好就會丟失，之後的心跳只有 sid/time/thinking。Hub 先看到 active，卻不知道實際的 permissionMode。

- CLI 保留最新的 runtime snapshot；首次、初次連線與重連都用一般 emit。Lazy session 在 materialize 前也要記住 snapshot，但不能因此連線或建出閒置 session。
- Hub 預填或從 DB 讀到的設定不等於 runtime 已套用。用 `SessionCache.getReportedRuntime()` 讀心跳：`null` 是已回報，`undefined` 是未回報。end、lease 到期、delete、Hub 重啟後不能沿用舊證據。
- 已回報但不合是 `spawn_selection_mismatch`，到期未報是 `spawn_timeout`，中途結束是 `spawn_ended`。等待設定回報與等 transport／native ready 共用同一個期限；三種失敗都走原本的清理，確認前不交付 remit。

## 本機（終端機）模式一直顯示閒置

- 正常：Claude、Codex（實測）。
- 一直閒置：Cursor、Grok（實測）；Copilot、Kimi、OpenCode（只讀程式碼）。HAPI 沒有接到它們的開始／結束訊號，不要用 idle 判斷這些 session 可以重啟或封存。
- OpenCode 可以接它自己的 busy／idle 事件。Kimi 舊版紀錄檔不一定有回合結束事件，直接接上可能永遠停在工作中。

Claude 由 [#2209](https://github.com/tiann/hapi/pull/2209) 修好（已合併），用 hooks 推導，改這段時注意：

- `UserPromptSubmit`／`PreToolUse` 開啟，`Stop`／`StopFailure`／`SessionEnd` 關閉。
- Esc 中斷不觸發 `Stop`，只在 transcript 寫入 `[Request interrupted by user]` 或 `[Request interrupted by user for tool use]`，要靠它清除 thinking。
- Transcript scanner 與 hook 是兩條獨立管道。中斷後立刻送新 prompt，舊標記可能較晚抵達而誤清。記下 `UserPromptSubmit` 的時間（`session.localTurnStartedAt`），略過 `timestamp` 較舊的標記。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 維護版帶了哪些修正」。

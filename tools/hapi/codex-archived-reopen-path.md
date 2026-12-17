---
title: "HAPI 與 Codex 的封存狀態不一致時，如何處理 archive 與 reopen"
scope: tools/hapi
status: active
updated: 2026-12-17
---

# HAPI 與 Codex 封存狀態不一致

## HAPI archive 回 500，重試出現 no rollout found for thread id

在 HAPI 0.37.3.9、Codex CLI 0.177.3 驗證過一次。HAPI 仍顯示 active、idle，CLI 日誌先出現 `thread/archive` 等待 20000ms 逾時，約 9 秒後 Codex 才完成封存。重試時原生紀錄已移到 `archived_sessions`，HAPI 持續回 HTTP 500。上游的 [RPC 逾時設定](https://github.com/tiann/hapi/blob/4e171e54c/cli/src/codex/codexAppServerClient.ts#L348-L350) 與 [end 錯誤處理](https://github.com/tiann/hapi/blob/4e171e54c/cli/src/codex/shared/runtime.ts#L156-L162) 可用來核對版本。

只在已獲授權封存、確認沒有進行中工作，且原生封存檔的 thread ID 和 cwd 對上 HAPI metadata、Codex 本機資料庫也顯示 archived 時，用原主機與同一個 Codex 設定執行 `codex unarchive <codex-thread-id>`。核對還原前後檔案 SHA-256 一致，再透過 HAPI 封存原 session。確認 API 成功、active 為 false、lifecycle 為 archived、最後一則回覆可讀。單憑找不到 rollout 無法判定已封存，勿直接改資料庫或終止共用程序。

## Codex archived session 無法 reopen

在 zeus 驗證：HAPI session 封存的同一秒，原 Codex rollout 移到 `<remote-home>/.codex/archived_sessions/`。HAPI `SpawnHappySession` 對 Codex resume 呼叫 `findCodexSessionPath(resumeSessionId)`，但 `getCodexSessionRoots()` 只掃 `<remote-home>/.codex/sessions/`。因此工作目錄存在、runner workspace root 正確，reopen 仍回 `Codex session path is unavailable or outside workspace roots`。這個錯誤表示找不到可解析的原生 Codex thread 路徑；不要誤判為工作目錄不在允許範圍。

來源核對：`tiann/hapi` [PR #847](https://github.com/tiann/hapi/pull/847) 的 `cli/src/api/apiMachine.ts` diff 加入了 Codex resume 路徑檢查。該 PR 已關閉、未合併；2026-09-25 上游 `main` 沒有這段錯誤字串，維護版的 `03-pr-847.patch` 則帶入了檢查。上游 issue #819 談的是較早的 archived session 缺少 Reopen 功能，並非此路徑檢查回歸；搜尋上游及維護版 issue 尚未找到完全相同的回報。

已驗證的單次復原：先確認 archived rollout 的 `session_meta.id`、`cwd`、內容與 HAPI 對話相符，再執行 `codex unarchive <codex-thread-id>`，然後透過 HAPI 對指定 session reopen／送診斷訊息。原 session 成功變成 `active: true`，並回覆診斷訊息。再次封存後可能重現；HAPI 的掃描範圍仍待修正。

## 先分清 Hub 封存與原生 rollout 封存

Hub archived session 曾在直接 `hapi ping-peer` 時報 `resume_failed: Session webhook timeout`。舊版可先在 Hub 用 Reopen，確認 `active: true` 再送訊息；驗證到同一 agent 回覆。當時 `hapi resume` 也明確要求先 Hub Reopen。0.35 的 `ping-peer --wake` 及其他差異見 [peer 指令對照](peer-cli-0-35-command-changes.md)。若 Reopen 回上面的 native path 錯誤，才另查 Codex rollout，不應不停重送或聲稱內容遺失。原始交接見 `git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/hapi/reopen-archived-before-peer-message.md`。

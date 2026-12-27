---
title: "HAPI 與 Codex 的封存狀態不一致時，如何處理 archive 與 reopen"
scope: tools/hapi
status: active
updated: 2026-12-28
---

# HAPI 與 Codex 封存狀態不一致

## HAPI archive 回 500，重試出現 no rollout found for thread id

HAPI 仍顯示 active、idle，CLI 日誌先出現 `thread/archive` 等待 20000ms 逾時，約 9 秒後 Codex 才完成封存。重試時原生紀錄已移到 `archived_sessions`，HAPI 持續回 HTTP 500。上游的 [RPC 逾時設定](https://github.com/tiann/hapi/blob/4e171e54c/cli/src/codex/codexAppServerClient.ts#L348-L350) 與 [end 錯誤處理](https://github.com/tiann/hapi/blob/4e171e54c/cli/src/codex/shared/runtime.ts#L156-L162) 可用來核對版本。

只在已獲授權封存、確認沒有進行中工作，且原生封存檔的 thread ID 和 cwd 對上 HAPI metadata、Codex 本機資料庫也顯示 archived 時，用原主機與同一個 Codex 設定執行 `codex unarchive <codex-thread-id>`。核對還原前後檔案 SHA-256 一致，再透過 HAPI 封存原 session。確認 API 成功、active 為 false、lifecycle 為 archived、最後一則回覆可讀。單憑找不到 rollout 無法判定已封存，勿直接改資料庫或終止共用程序。

上游回報是 [#2959](https://github.com/tiann/hapi/issues/2959)，修正 [#2962](https://github.com/tiann/hapi/pull/2962)（2026-12-17 未合併）。先查 PR 狀態，再決定要不要手動復原。20 秒是逾時上限，不是固定等待：正常封存 45 ms，那次有 11 個子代理要逐一處理。單純加長逾時仍會再發生。

自己改這段程式時：

- 只有回傳的 thread ID 完全相同才算已封存。`no rollout found`、查無結果、別的 thread 的通知都不算。
- 查證用 Codex 0.177.3 的 `thread/list`，帶 `archived: true` 和 `includedThreadIds`。0.154.0、0.170.0 沒有這個篩選欄位，要翻頁找。
- 確認封存後，先寫完主對話和子代理已收到的最後回覆，再關閉。封存已確認但寫入狀態失敗時，重試要繼續完成寫入，不能直接回報成功。
- 由 Runner 代為封存時，外層請求也有自己的 20 秒上限，要一起調。

## Codex archived session 無法 reopen

`Codex session path is unavailable or outside workspace roots` 指的是原生 rollout 路徑，不是工作目錄：`getCodexSessionRoots()` 只掃 `~/.codex/sessions/`，找不到已移到 `archived_sessions/` 的 rollout。fork 版 v0.37.3.10 已沒有這段錯誤字串，但仍只掃 `sessions/`；是否還會因此無法 reopen 未重測。

已驗證的單次復原：先確認 archived rollout 的 `session_meta.id`、`cwd` 與 HAPI 對話相符，再 `codex unarchive <codex-thread-id>`，然後透過 HAPI reopen。再次封存後可能重現。

## 先分清 Hub 封存與原生 rollout 封存

最後一個 root 首次封存誤報失敗見 [退出確認](session-lifecycle-exit-confirmation.md)。

Hub archived session 曾在直接 `hapi ping-peer` 時報 `resume_failed: Session webhook timeout`。舊版可先在 Hub 用 Reopen，確認 `active: true` 再送訊息；驗證到同一 agent 回覆。當時 `hapi resume` 也明確要求先 Hub Reopen。0.35 的 `ping-peer --wake` 及其他差異見 [peer 指令對照](peer-cli-0-35-command-changes.md)。若 Reopen 回上面的 native path 錯誤（舊版），才另查 Codex rollout，不應不停重送或聲稱內容遺失。

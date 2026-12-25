---
title: Codex quota guard 與停工提示
scope: tools/codex
status: active
updated: 2026-12-26
---

保留既有點數時，從 transfer_MAC 的 scripts/sync-ai-agent-configs.py 執行 render-codex-quota。共用家目錄一次。swear02 只在 zeus 使用（HAPI runner），只在那裡安裝和驗證；在其他主機啟動它的 Codex 會觸發首次索引，被逾時中斷後約 15 分鐘開不起來。Codex CLI 0.177.3 用 hooks/list 驗證三個命令 enabled、trusted，再逐機執行命令；變更路徑或 hook 順序後複查。已開程序未必熱載入。

- Codex 每次回覆後都把額度寫進 session 記錄（`token_count` 事件的 `rate_limits`），hook 從輸入的 `transcript_path` 讀它，約 0.05 秒，再與各 session 共用的 `.cache` 取較新者。不要改回每次提示都啟動 app-server 查詢：平常 0.5–1 秒，NFS 卡住時可達 15 秒，HAPI 的訊息會停在等待區直到 hook 結束。
- 只有沒有紀錄、額度已重設、紀錄顯示該停，或已用至少 90% 且紀錄超過 5 分鐘時才即時查 account/rateLimits/read。擋下前一定要即時確認，因為被擋的 session 不會再產生新紀錄。
- 任一視窗用完（已用 100%，剩 0%；使用者 2026-12-26 指定）時，擋新提示與壓縮。primary 可能只有週額度，檢查所有可用視窗。即時查詢失敗重試一次，仍失敗則沿用 5 分鐘內的紀錄，沒有就放行；不要把未知狀態寫成停工。這是本機保留量，無法保證零扣點。
- [Codex hooks](https://learn.chatgpt.com/docs/hooks) 的 PreModelRequest 僅作診斷。PostToolUse 用 additionalContext 指示停止，看到的是前一次回覆的額度。不要用 decision block 取代工具結果。模型仍需讀取提示，已送出與並行的請求都可能扣點。
- **使用者要讓單一 session 繼續用點數：** 他在該 session 單獨送出 `guard off`，恢復送 `guard on`。hook 攔下這句話，不送模型，HAPI 會顯示 `A prompt hook blocked a Codex turn: Quota guard is off for this session…`，這是成功。含 subagent，續接後仍有效，記在 `~/.codex/codex_quota_guard.off/<session id>`。只有使用者能切換；agent 不送這句話，也不建檔。

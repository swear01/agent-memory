---
title: Codex quota guard 與停工提示
scope: tools/codex
status: active
updated: 2026-12-12
---

保留既有點數時，從 transfer_MAC 的 scripts/sync-ai-agent-configs.py 執行 render-codex-quota（PR #125）。共用家目錄一次。Codex CLI 0.177.3 用 hooks/list 驗證三個命令 enabled、trusted，再逐機執行命令；變更路徑或 hook 順序後複查。已開程序未必熱載入。

- UserPromptSubmit 和 PreCompact 即時讀 account/rateLimits/read 的 codex 額度。primary 可能只有週額度，檢查所有可用視窗。已用至少 99%（使用者指定剩 1% 才攔，剩 2% 放行）時，擋新提示與壓縮。查詢失敗重試一次，仍失敗則沿用 5 分鐘內最近有效判定，缺少或過期時放行。不要把未知狀態寫成停工，舊版 stop 已無法區分低額度與查詢失敗。這是本機保留量，無法保證零扣點。
- [Codex hooks](https://learn.chatgpt.com/docs/hooks) 的 PreModelRequest 僅作診斷。PostToolUse 用 additionalContext 指示停止，正常判定最多快取 20 秒。不要用 decision block 取代工具結果。隔離 loopback Responses 模擬確認剩 1% 時新提示 Blocked、工具後下一請求含 developer 停工訊息及原始工具結果。模型仍需讀取提示，已送出與並行的請求都可能扣點。

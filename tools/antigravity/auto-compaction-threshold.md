---
title: "Antigravity 自動壓縮門檻：CLI 環境變數與桌面 App"
scope: tools/antigravity
status: active
updated: 2026-12-28
---

# Antigravity 自動壓縮門檻：CLI 環境變數與桌面 App

## agy CLI
- 原生支援 `AGY_CLI_AUTO_COMPACT_OVERRIDE=400K`（[1.5.15 更新紀錄](https://antigravity.google/docs/changelog/?tab=cli)）。只在程序啟動時讀取，舊程序要重開；在已登入的 TUI 用 `/context` 或 `/model` 回讀。
- `agy acp` 在 1.5.32 之前會忽略這個變數（changelog：「Fixed `agy acp` ignoring `AGY_CLI_AUTO_COMPACT_OVERRIDE`」）。
- 由 runner 啟動的 agy 繼承 runner 的環境，要設在 runner 而不只是 shell。確認時讀實際 runner 的 PID；PM2 顯示的 PID 可能是外層包裝。

## 桌面 App
- Context Viewer 的固定門檻要掛載主視窗，會多出側欄、用量與分頁控制。想保留原生介面可用 [Auto Compact on Idle](https://github.com/lurenyi4/auto-compact-on-idle/tree/10b35fa25e874316c706bbe00bc0951fce2e2a4f)。
- 設定檔 `~/.gemini/antigravity/plugin_data/auto-compact-on-idle/config.json`，例如 `tokenThreshold: 400000`、`delayMinutes: 0.1`、`modelDelayOverrides: {}`。它在正常完成且閒置後送原生 `/compact`，跳過 subagent 和已壓縮的回合。
- 外掛登錄由 App、CLI 與 IDE 共用，不想影響 CLI／IDE 時各自設 `enabled: false`。
- 它使用非公開的 Language Server RPC。升級 App 後沒觸發，先查 hook 日誌。未在真實 400K 對話驗證。

私人細節：私人庫 `tools/antigravity/fleet-and-preferences.md`

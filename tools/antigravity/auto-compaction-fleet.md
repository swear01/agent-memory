---
title: Antigravity 自動壓縮門檻與 fleet 設定
scope: tools/antigravity
status: active
updated: 2026-12-19
tags: [antigravity, agy, auto-compaction, hapi, fleet]
---

## 桌面 App

- 使用者要全模型共用 400,000 tokens，保留原生介面。Context Viewer 的固定門檻需要掛載主視窗，會加入側欄、用量與分頁控制。這台 Mac 已停用 Context Viewer，換成 [Auto Compact on Idle 0.1.0](https://github.com/lurenyi4/auto-compact-on-idle/tree/10b35fa25e874316c706bbe00bc0951fce2e2a4f)，重新載入後核對額外控制已消失。
- 桌面設定在 `~/.gemini/antigravity/plugin_data/auto-compact-on-idle/config.json`。設 `tokenThreshold: 400000`、`delayMinutes: 0.1`、`modelDelayOverrides: {}`。外掛在正常完成且確認閒置後送出原生 `/compact`，跳過 subagent 及已壓縮的回合。它使用本機 Language Server 的非公開 RPC，升級 App 後若觸發異常，先查 hook 日誌與 RPC 相容性。因外掛登錄共用，這台 Mac 的 CLI 與 IDE 各自設 `enabled: false`。
- App 2.38.0 上確認外掛狀態與原生 UI。外掛清單嚴格驗證及 12 個上游測試通過，另以模擬 server 確認 399,999 不觸發，Gemini 與 Claude 在 400,000 各送一次 `/compact`。未在真實 400K 對話驗證 checkpoint。

## 遠端 CLI 與 HAPI

- [agy 1.5.15 更新紀錄](https://antigravity.google/docs/changelog/?tab=cli#:~:text=Added%20an%20auto%2Dcompaction%20threshold%20row) 確認原生 `AGY_CLI_AUTO_COMPACT_OVERRIDE=400K`。新程序從啟動環境讀取，可用已登入 TUI 的 `/context` 或 `/model` 回讀。HAPI 啟動的 agy 繼承 runner 環境。
- 2026-12-12 已部署 mazu、cthulhu、athena、valkyrie、zeus、oracle、swop。四台 `swear01` 共用 NFS 的 Bash 設定及 systemd drop-in 只寫一次，每台各自重新載入和驗證。zeus 使用獨立 home。Oracle 由 PM2 wrapper export 並保留 `treekill=false`，PM2 的 PID 是 unbuffer 父程序，應讀實際 HAPI runner PID。swop 由 Windows User scope 設定，Scheduled Task 的 PowerShell launcher 明確讀取該值。
- 六台 Linux／Oracle 驗證新 Bash 與執行中的 HAPI runner 環境為 400K，swop 驗證 User scope、啟動器，並確認重啟後 runner 心跳。mazu TUI 的 `/context` 探測停在登入或初始畫面，未取得門檻讀值。現有 agy 程序保留啟動時的環境。[transfer_MAC 同步腳本 PR #122](https://github.com/swear01/transfer_MAC/pull/122)
- HAPI 用 `agy acp` 啟動 agy。agy 1.5.32 之前 ACP 會忽略此變數（changelog：「Fixed `agy acp` ignoring `AGY_CLI_AUTO_COMPACT_OVERRIDE`」），所以 ACP session 要 ≥1.5.32 才會生效。2026-12-19 七台遠端都是 1.6.0／1.6.1，shell 與 runner 環境都是 400K。Mac 於 2026-12-19 補上：shell 由 stow `core/.zshrc` export，runner 用 transfer_MAC `render-agy-env --runner launchd` 在 `~/.config/hapi-runner/runner.env` 寫入帶 `# transfer_MAC managed` 的行。`hapi-ctl.sh` 重寫 runner.env 時會保留這類行（shared-skills #98，transfer_MAC 子模組 55bacc4 起）。已驗證受管重啟後 runner 環境為 400K。

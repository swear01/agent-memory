---
title: 本地 Claude TUI 沒有帶入 HAPI permission mode
scope: tools/hapi
status: active
created: 2026-10-25
updated: 2026-12-22
tags: [hapi, claude, permission-mode, local, tui, yolo]
---

# 本地 Claude TUI 沒有帶入 HAPI permission mode

## 症狀

`hapi claude --permission-mode X` 與 terminal `hapi resume` 會用 Claude 自己的預設 mode 開 TUI，之後 hook 把 HAPI 狀態覆寫掉。`claudeLocal.ts` 原本不把 permission mode 轉成 CLI flag。

## 根因與修法

- Claude 2.1.302 的 `--dangerously-skip-permissions` 會蓋過 `--permission-mode`（兩種順序都一樣）。所以 `--yolo` 轉發這個 flag 會讓切回 Default 後的 local relaunch 仍在 bypass。
- 修法：local 傳 `--permission-mode <session mode>`；default 不傳，保留 settings.json `defaultMode`。
- `--yolo` 只設 session mode，不再轉發 raw flag。

## 驗證範圍

- 端到端只驗證 TUI 收到的 flag（acceptEdits 狀態列、`--yolo` 的 bypass 確認畫面）。
- 「hook 不再把 HAPI mode 蓋回去」沒有實測：測試 prompt 沒有真的送出，目前只有讀 code 與 unit test 支持。

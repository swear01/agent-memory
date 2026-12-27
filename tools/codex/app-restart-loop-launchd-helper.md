---
title: Codex 桌面版每隔約 20 秒自己關掉重開
scope: tools/codex
status: active
updated: 2026-12-28
tags: [codex, macos, launchd, restart-loop]
---

- **原因**：先前的 agent session 為了「重啟一次 App」，在 launchd 註冊了小程式，做完沒有移除，被反覆執行。移除後恢復（`launchctl bootout gui/$(id -u)/<label>` 是整理時補的一般寫法），App 的 PID 至少 5 分鐘不變才算修好。`application.com.openai.*` 是 App 本身，不要動。
- **預防**：agent 要重啟自己所在的 App 時，一次性工作必須在結束時移除自己，重啟後確認 launchd 裡已經沒有它。

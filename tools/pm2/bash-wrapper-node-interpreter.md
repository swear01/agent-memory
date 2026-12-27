---
title: PM2 裡的 Claude Code 顯示 online 卻沒有反應：停在確認畫面
scope: tools/pm2
status: active
updated: 2026-12-28
tags: [pm2, bash, claude-code]
---

# PM2 裡的 Claude Code 顯示 online 卻沒有反應

用 PM2 常駐一個會啟動 Claude Code 的 bash wrapper 時，Claude Code 可能停在信任資料夾或 bypass permissions 的確認畫面。先在真的終端機用同一個使用者、同一個資料夾跑一次並確認，選擇會存下來。

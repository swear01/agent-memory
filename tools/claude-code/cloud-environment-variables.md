---
title: 雲端 agent 讀不到密鑰：設定位置、貼上時的剪貼簿陷阱、Codex setup script 的 export 不保留
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, codex, cloud, automation, secrets, network, github-actions]
---

只是定時執行、寫入外部服務時，用 GitHub Actions 加腳本比雲端 agent 單純。

- Claude Code 雲端的環境變數在 Settings → Code → Cloud environments 設定，只有之後新開的 session 讀得到；GitHub Actions secrets 是另一套。
- 雲端 session 曾無法寫入 repo secrets，改在本機用 `gh secret set`。設好之前啟動的 workflow run 要重跑。
- 用瀏覽器自動化經系統剪貼簿貼上時，使用者可能剛好複製了別的東西。儲存前核對行數與變數個數，不對就放棄變更；完成後用 `pbcopy < /dev/null` 清掉剪貼簿，再重開設定頁核對。過程中不要印出值。
- Codex cloud（2026-05 官方文件，**未實測**）：setup script 裡的 `export` 不會留到 agent 階段，要寫進 environment 設定或 `.bashrc`。Secrets 在 agent 階段前就會移除；Environment variables 整個任務都有效，但保護較弱，要用最小權限的 token。agent 階段預設不能上網，要在 environment 開啟並設定允許的網域與 HTTP 方法。

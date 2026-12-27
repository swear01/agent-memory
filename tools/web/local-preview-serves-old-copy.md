---
title: 本機預覽看不到剛改的東西：port 上是舊 worktree，kill 又被拒絕
scope: tools/web
status: active
updated: 2026-12-28
tags: [http.server, worktree, preview, claude-code]
---

# 本機預覽看不到剛改的東西

症狀：使用者說「你真的有改嗎」「怎麼又變回那麼小」，程式碼卻是對的。多個 session 各開 worktree、共用同一個慣用 port 時很常發生，port 上跑的常是已合併的舊 worktree 或 scratch 副本。

- 兩份副本都被改過時，先決定哪一份是正本，不要把同一個修改各套一次。
- Claude Code 的 auto 模式可能拒絕 `kill` 不是本 session 開的伺服器。不要繞過：說清楚 PID 與它服務的資料夾，請使用者同意或自己關，期間用另一個 port。
- `.claude/launch.json` 用絕對路徑指向主 checkout。指向 worktree 的設定，在 worktree 刪除後就會失效。
- 由 session 在背景開的伺服器，session 結束時可能跟著停。

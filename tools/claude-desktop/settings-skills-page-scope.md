---
title: Claude 桌面版設定頁的 Skills 不會列出 skillshare 同步到本機的 skill
scope: tools/claude-desktop
status: active
updated: 2026-12-28
tags: [claude-desktop, skillshare, skills]
---

Settings → Customize → Skills 只列帳號層級的 skill，不掃描 `~/.claude/skills`；skillshare 同步過去的不會出現，但 CLI 與 Code 分頁仍會載入。

- 同步方向只有帳號到本機（寫進 `~/.claude/skills/synced/<session-id>/`），反過來不會發生。要減少這些同步 skill，見 [移除與隱藏](../claude-code/hide-account-synced-skills.md)。
- 不要為了讓它出現而用「+ Add」上傳：據回報只接受單一檔案，上傳的是複本，不會跟著 skillshare 更新。
- Code 分頁裡少了某個 skill，先排除刻意的設定：source 的 `.skillignore`、claude target 的 `exclude`（例如已由 plugin 提供）、`disable-model-invocation: true`。
- computer-use 不能操作 Claude 桌面版自己的視窗（`request_access` 直接拒絕），要看設定頁就請使用者截圖。

私人細節：用 qmd.sh --private 搜尋「Claude 桌面版設定偏好」

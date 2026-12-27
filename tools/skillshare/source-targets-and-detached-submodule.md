---
title: "Skillshare：Antigravity 沒有 skill、detached submodule 不能 pull、移除 target 的陷阱"
scope: tools/skillshare
status: active
updated: 2026-12-28
tags: [skillshare, skills, git-submodule, antigravity]
---

# Skillshare 的來源與 target

- **巢狀 skill 找不到。** target 設 `target_naming: flat`。
- **應用程式自己管理的舊副本可能遮住共用版本。** 看該台實際的 link 和內容，不能用 PR 或文件更新推定已部署。
- **來源是 detached 的 git submodule，`skillshare pull` 產生推不出去的 merge commit。** 不要在那裡 pull。未推的 commit 先存成分支，再從上游開新 worktree 送 PR；合併後在 submodule checkout 確切的 merge SHA，再 `skillshare sync`。
- **移除 target 後留下舊副本。** 移除時可能把 link 變成實體檔案，要確認歸屬再清。
- **skill 重複載入。** 有些 agent 會讀其他 agent 的目錄，例如 Grok 已讀 Claude 和 universal 的 skill；再替它加 target 就會重疊。
- **sync 成功，Antigravity 卻一個 skill 都沒有。** skillshare 0.20.25 內建的 `antigravity` target 是 `~/.gemini/config/skills`，舊的 `gemini` 才是 `~/.gemini/skills`；設定檔曾把前者覆寫成舊路徑。改 target 或刪掉覆寫再 sync，不要手動補 symlink，之後開新 session。路徑隨版本變動，先查安裝版本的內建 target。
- **不要把 `~/.agents/skills` 這類 target 目錄本身設成掛載點**（bind mount 或 NFS）。v0.30.9 的強制還原會先遞迴刪除內容，到移除目錄本身時才收到 `EBUSY`，後面的還原不會執行；日常 merge-mode sync 正常，測不出來（讀原始碼得到，未實際觸發）。改掛來源目錄，例如 `~/.config/skillshare`。
- **清掉停用的 CLI 時誤刪別人的目錄。** 先看設定裡有沒有其他 target 仍指到那裡（例如舊設定的 Antigravity 用 `~/.gemini/skills`）。

私人細節：用 `qmd.sh --private` 搜尋「skillshare 多機同步原則」。

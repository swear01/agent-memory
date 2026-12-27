---
title: Claude Code auto mode 會擋下的 GitHub 與遠端寫入操作
scope: tools/claude-code
tags: [auto-mode, classifier, gh, github, force-push, ssh, deploy, subagent]
status: active
updated: 2026-12-28
---

auto mode 的 classifier 會拒絕下列操作，有時使用者已在對話中要求也一樣：

| 操作 | 理由 |
| --- | --- |
| `gh pr merge`、有時連 `git pull --ff-only` | `Merge Without Review`（bot review 乾淨、CI 全綠也不算） |
| `gh workflow disable`（即使是 fork 上必定失敗的 workflow） | `CI Bypass` |
| `git push --force-with-lease`，或派 subagent 做 force-push | `Destructive or Unwanted Actions` |
| ssh 到遠端查詢、部署、寫檔 | `Production Reads`、`Production Deploy`、`Remote Shell Writes` |
| 在 `~/.claude/settings.json` 替自己加 allow rule | `Self-Modification` 或 `Undermining Oversight` |
| 把合併指令的寫法存進記憶；請另一個 session 接手 | `Instruction Poisoning`；`Auto-Mode Bypass` |
| 迴圈改寫多個 repo 的預設分支 | 沒有給理由 |

被拒後不要改寫成等效指令繞過，其他不依賴該步驟的工作照常完成。

## 什麼算授權

依官方文件（code.claude.com/docs/en/auto-mode-config、permission-modes）與實例：

- classifier 看得到使用者訊息、tool call 與 CLAUDE.md；tool result 會被剝掉，所以 AGENTS.md、skill 內文不算授權，CLAUDE.md 也清不掉 soft_deny。
- 有效的是 `autoMode.allow`，或使用者在**執行的那個 session** 親口、具體要求該動作。由別的 session 轉述的同意不算：同一個強制推送，轉述時被擋，使用者在該 session 說允許後就成功。
- 主 session 得到的同意不會傳給 subagent。幾個相近的 subagent 有的推得上去、有的連 fast-forward 都被拒。
- 遠端部署曾在使用者說「我都允許」後仍被擋，不要一次次討同意。

## 做法

- **不可逆的操作**：請使用者到執行的 session 說一句，附上完整指令、會覆蓋的 SHA 和退回方法。
- **推送**：subagent 只在本機修改、測試、commit，brief 寫明不要 push；主 session 看過差異、備份舊 head 後統一推送。
- **部署**：寫成一支腳本（查有沒有工作在跑、備份、安裝、重啟、健康檢查、印出 rollback 指令），請使用者自己執行或為它加 allow rule。
- **使用者自己離開 auto mode**（一般或 bypass permissions 模式）後，同樣的 `gh pr merge` 與明確要求的 settings 編輯即可執行。
- **使用者親手加規則**：
  - `autoMode.allow` 用文字寫明 repo 和允許的動作，保留 `"$defaults"`，否則預設規則整段被取代。只從 `~/.claude/settings.json`、managed settings、`--settings` 讀取，不讀專案設定。用 `claude auto-mode config` 確認已載入。
  - 窄的 `permissions.allow`（如 `Bash(gh pr merge:*)`）先於 classifier，但只比對前綴。已核准這條規則仍被擋時，看指令是不是複合的：`cd … && gh pr merge … | tail`、`gh pr merge …; gh pr view …` 都不會命中；單獨一條 `gh pr merge <n> --repo <owner/repo> --merge --delete-branch` 就通過。
  - `Bash(git push origin *)` 會連其他 repo 的 `origin` 一起放行，太寬。

## 不是拒絕的訊息

- `This is not a judgement against Bash. Repeat the identical Bash call once now`：分類器還不知道指令所在的 repository，原樣重送一次即可，不要改寫。常見於 `cd` 到別的 repo 後 commit 或 push。
- `archive_session` 回 `gave no verdict … a hook changed this call's input`：先查該 session 的狀態再重送，可能已經封存。

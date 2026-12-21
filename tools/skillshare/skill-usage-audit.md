---
title: "Skillshare：跨 agent、跨機器盤點 skill 用量與清理"
scope: tools/skillshare
tool: skillshare
status: active
confidence: high
created: 2026-12-19
updated: 2026-12-21
tags:
  - skillshare
  - fleet
  - token-budget
---

**觸發**：要判斷某個 skill 能不能刪除、移到 shelf，或要壓低 Claude skill 清單的 token。

- `skillshare analyze` 的 usage 只算 Claude 和 Codex 的本機紀錄。決定刪除前，要另外掃各 agent 的 session log：
  - Claude：`~/.claude/projects/**/*.jsonl`
  - Codex：`~/.codex/sessions`
  - pi：`~/.pi/agent/sessions`
  - Antigravity：`~/.gemini/antigravity*/brain/*/.system_generated/logs/transcript_full.jsonl`
  - Cursor：`~/.cursor/projects/**/*.jsonl`
  - Grok：`~/.grok/sessions/**/chat_history.jsonl`
- 只能從 tool call 的參數（`input`/`arguments`/`args`）比對 `/<skill>/SKILL.md`，再加上 Claude 的 `Skill` tool 和 `<command-name>`。系統提示裡本來就列著 SKILL.md 路徑，整行 grep 會大量誤判。
- 2026-12-19 實測：`find-docs`、`pdf`、`fix-issue` 在 Claude 幾乎沒人用，但 Codex 和 pi 常用。
  - 只在 Claude 用得少時，改成在 claude target 加 `exclude`，不要刪除。
  - Claude 有 Context7 MCP 和內建的 `anthropic-skills:pdf`，可以取代這兩個 skill。
  - 2026-12-21：`pdf` 已從 shared-skills 刪除，`fix-issue` 併入 `personal-pr-workflow`；各機 claude target 的 `pdf` exclude 可以拿掉。
- zeus、valkyrie、athena、cthulhu、mazu 的 `swear01` 共用同一個 NFS home，`su_*` 共用另一個。兩邊各掃、各 pull 一次即可。
  - 對 NFS 整個 home 跑 `find` 很慢，要指定路徑。
- 刪除 shelf skill 前，先找各專案的 `.skillshare-reveal` manifest。2026-12 時，`WirePulling` 仍 reveal Unity skill，`diy_minecraft_mods` 仍 reveal Minecraft skill。
- 遠端 skillshare config 不由 transfer_MAC 管理。claude 的 `exclude` 要逐台修改：oracle、mazu（`swear01` 的 NFS）、su_mazu（`su_*` 的 NFS）。
- 遠端 pull 若出現 `local changes must be pushed or stashed`，多半是 `skillshare upgrade` 留下的檔案。
  - 先用 `git hash-object` 和 `origin/main:<file>` 比對內容。
  - 內容一致再 `git stash`，然後 `skillshare pull`。
  - 參見 [[fleet-cli-and-skill-upgrade]]。

- 要讓各 target 沒有 local skill：找出非 symlink 的項目（`[ -L "$e" ] || echo "$e"`）。
  - 帶 `.hapi-managed` 的舊副本先移到 `/var/tmp` 備份，再 sync。
  - 空的 `*.hapi.lock` 目錄可以直接 `rmdir`。
  - Claude 的 `synced` 是 claude.ai 同步 skill 用的目錄，要保留。
  - 2026-12-20：oracle 的本機 `github-fix-issue` 已併入 `fix-issue`（shared-skills 3cf0342）。

**驗證**：`skillshare analyze claude --no-tui`。2026-12-19 這次清理後，Claude 從約 4.8K 降到約 3.7K tokens，其中約 2.7K 來自 claude.ai 同步的 skill，repo 無法控制。

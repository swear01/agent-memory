---
title: skill 用 rsync 同步到遠端後 OpenCode 仍看不到：同名 skill、原機器路徑、被排除的 .venv
scope: tools/opencode
status: active
updated: 2026-12-28
tags: [opencode, zed, acp, skills, AGENTS.md, rsync]
---

把 skill 和 OpenCode 設定用 `rsync` 複製到另一台機器後，Zed 透過 ACP 連過去仍看不到 skill（2026-05）。除了重啟遠端的 `opencode acp`、修好 symlink 和 frontmatter，還要查（全部修完後是否都出現，紀錄沒有確認）：

- **同名 skill。** `name` 相同，或 `~/.claude/skills` 和 `~/.agents/skills` 各有一份。名稱要唯一。
- **絕對路徑。** `opencode.jsonc` 的 MCP 指令寫著原機器的家目錄。在遠端重建，並拿掉那台沒有的 MCP。
- 排除 `.venv` 會漏掉放在裡面的 skill。
- **AGENTS.md 沒載入。** `~/.agents/AGENTS.md` 不在預設路徑；放 `~/.config/opencode/AGENTS.md`，或用設定檔的 `instructions` 指過去。

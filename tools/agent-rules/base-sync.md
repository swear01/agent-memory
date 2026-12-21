---
title: 全域 AGENTS.md 的來源與部署；專案 base block 已退役
scope: tools/agent-rules
tool: agent-rules
status: active
confidence: high
created: 2026-08-20
updated: 2026-12-22
tags:
  - agent-rules
  - AGENTS.md
  - synchronization
---

- 全域規則的唯一來源是 transfer_MAC 的 `stow/agents/.agents/AGENTS.md`。Mac 的 `~/.agents/AGENTS.md` 連到它，Codex、Claude、Pi 再連到或由它產生。
- Git push 不會更新其他機器。遠端沒有 transfer_MAC，要另外複製過去，每個共用 NFS home 寫一次，再逐台讀回確認。
- 2026-12-21 起不再有專案層的 base block：`templates/base.md`、`agents_rule init`、`update-all` 和 `docs/` 模板都已移除，`agents_rule` 只剩 `archive`。看到 `# BEGIN agents_rule-base` 區塊就是舊的，可以刪掉；區塊外的內容是專案自己的，要保留。
- 判斷一條規則放哪裡：已經有對應 skill 的放進 skill；每件事都適用、或沒有對應 skill 的才放全域。為一句話新開 skill，光描述就比那句話長。
- CPAchecker fork `swear01/cpachecker` 的 base block：使用者 2026-12-22 決定不清，視同已清完。盤點時不要列為未完成，也不要改它。
- Windows `swop`：用 WriteAllBytes 原地覆寫 `.agents\AGENTS.md`，`.codex`、`.pi\agent`、`.gemini`、`.config\opencode` 四個 hardlink 會一起更新。`.claude\CLAUDE.md` 是獨立檔（全域規則加 `AGENTS.claude.md`），要和 `.agents\AGENTS.claude.md` 另外覆寫，內容照 Mac 的成品。

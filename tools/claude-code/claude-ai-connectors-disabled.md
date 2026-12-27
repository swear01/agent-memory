---
title: Claude Code 看不到已連接的 claude.ai connector（Gmail、Drive）
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, connector, mcp, gmail, disableClaudeAiConnectors]
---

- **症狀**：使用者在 claude.ai 已按「連接」，Claude Code 裡卻沒有該工具，agent 誤答「這個 session 沒有接 Gmail」。
- **先查**：各層 settings 有沒有 `disableClaudeAiConnectors: true`。任何一層寫 `true` 就生效，別層寫 `false` 蓋不掉，對話中途也無法打開。
- **只用一次時**：這個開關是使用者自己設的，先取得同意，再另開一個不載入使用者 settings 的臨時 Claude 程序，用同一個登入就看得到 connector。只開放需要的工具，用完即關；寄信後查寄件備份，確認只有一封。
- **全域打開的代價**：每個 session 都碰得到信箱與雲端硬碟，auto mode 下可能不先詢問。工具說明是延後載入，平常只多一串名稱。

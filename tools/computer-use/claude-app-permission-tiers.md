---
title: "Claude 桌面版 computer-use 依 app 類型限制輸入"
scope: tools/computer-use
status: active
updated: 2026-12-28
tags: [claude-desktop, computer-use, permission, ide, terminal, browser]
---

# Claude 桌面版 computer-use 依 app 類型限制輸入

症狀：使用者已按允許，但 agent 在某個 app 裡只能點、不能打字。工具依 app 類型自動給等級，按允許不會提高：

| app 類型 | 可做的事 |
|---|---|
| 一般 app（含 Codex、Antigravity 桌面版） | 看、點、打字 |
| 終端機與 IDE（含 Grok Build） | 看、點 |
| 瀏覽器 | 只能看 |

- 工具說明禁止用腳本代替打字。請使用者貼上題目送出後，可從該 app 的本機紀錄讀結果。
- 先申請權限看回覆的等級，再說能不能測，不要沒試就建議跳過。

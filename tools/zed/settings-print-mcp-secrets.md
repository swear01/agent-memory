---
title: 讀 Zed 設定或其備份會把 MCP 金鑰印進 agent 對話紀錄
scope: tools/zed
status: active
updated: 2026-12-28
tags: [zed, mcp, secrets, transcript, subagent]
---

# 讀 Zed 設定或其備份會洩漏 MCP 金鑰

`~/.config/zed/settings.json` 可能直接存 MCP server 的 token，舊備份（例如 `settings.json.pre-*`）也有。agent 印出設定、子代理掃到舊備份，兩種情況都發生過，金鑰就留在本機對話紀錄裡。

- 只讀鍵名。設定檔含註解時 `jq` 會失敗，改用會遮值的腳本，不要退回 `cat`。
- 交給子代理的說明也要寫明；搜尋範圍排除設定檔的備份。
- 已經印出來的，就把金鑰換掉。刪檔不會清掉對話紀錄。
- 移除某個 MCP 後，連同含金鑰的舊備份一起處理。

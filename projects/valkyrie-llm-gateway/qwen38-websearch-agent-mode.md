---
title: Valkyrie Qwen3.8 NInfer 的 server-side tool 與 Web Search 邊界
scope: projects/valkyrie-llm-gateway
project: valkyrie-llm-gateway
machines: [valkyrie, zeus]
tags: [qwen3.8, ninfer, bifrost, mcp, web-search, agent-mode]
status: active
created: 2026-08-25
updated: 2026-12-22
---

# NInfer 的 tool 與 Web Search 邊界

- NInfer 能接收 client-defined function tools、保留 tool-use history，並解析模型產生的 tool call。但它不會自行執行 function、hosted tool 或 MCP tool。因此 direct NInfer endpoint 本身沒有 Web Search。
- Bifrost Agent Mode（`v1.4.0-prerelease1` 以上）可以連接 MCP server，自動執行 `tools_to_auto_execute` allowlist 內的工具，把結果餵回模型，迭代到最終回答。runner 因此不需負責搜尋迴圈。Bifrost 官方範例也包含 HTTP `web_search` MCP client。
- 搜尋 MCP 可部署在 Zeus 或 Valkyrie。實際對外搜尋流量由 MCP 所在主機送出。這是 server-side search，不是模型權重或 NInfer process 自己上網。
- Agent Mode 不支援 streaming，只能使用 non-streaming `chat`／`responses`。因此它不能直接取代要求串流的 Pi runner 路徑。移除 runner extension 前，必須先確認 Pi 能否對該模型改用 non-streaming。
- 不要把 MCP Gateway Mode 的 client-side loop 限制套用到 Agent Mode。
- 官方依據：Bifrost `Agent Mode (Auto-Execution)`、`Connecting to MCP Servers`，以及 NInfer `docs/serving.md`。

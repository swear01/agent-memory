---
title: 用 claude -p 加自寫 MCP server 自動探索參數：模型太早說收斂、常駐工具占滿 GPU
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-p, MCP, agent-loop]
---

- `claude -p --tools "" --strict-mcp-config --setting-sources "" --system-prompt …` 加上自己的 MCP 設定，實測請求只含自己的 prompt，不帶 CLAUDE.md、記憶或個人設定。
- `claude -p` 結束時會直接殺掉 MCP server，server 的 `finally` 不保證執行。暫存（例如 `/dev/shm`）由外層 runner 建立並刪除。
- 模型常在幾回合後就說已收斂。提示裡寫明「平坦不代表結束，用 checkpoint 比較兩種策略」，曾讓回合數約加倍。
- 模型自己收緊的限制，重播時可能因起點不同而失敗。準備重試或較寬的上限。
- 比較兩條路線前，先對齊兩邊隱含的預設，例如「每步重讀上限」和「全程同一上限」。
- 逐命令 `flock` 只序列化命令，每個常駐工具程序仍各自占著 CUDA context。調高並行前用 `nvidia-smi` 看總用量，並替最大的案例留暫存空間；否則會在某個命令出現 `cudaMalloc` OOM。

私人細節：用 `qmd.sh --private` 搜尋「claude -p 加 MCP 探索流程」

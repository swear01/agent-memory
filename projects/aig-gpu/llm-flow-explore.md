---
title: 用 claude -p 加 MCP 讓 LLM 探索 AIG 流程的注意事項
scope: projects/aig-gpu
status: active
updated: 2026-12-12
tags: [AIG, LLM, MCP, claude-p, flow]
---

`tools/explore/`（[AIG PR #114](https://github.com/swear01/AIG/pull/114)）以 `claude -p --tools "" --strict-mcp-config --setting-sources "" --system-prompt …` 驅動自寫的 MCP stdio server。實測請求只含自己的 prompt（615 tokens），不帶 CLAUDE.md、記憶或個資。`claude -p` 結束時會直接殺掉 MCP server，server 的 finally 不保證執行，所以暫存（/dev/shm checkpoint）要由外層 runner 建立並刪除。runner 讀 server 寫的檔案要用原子替換，否則會讀到截斷的 JSON。

GPU pass 不可重現：LLM 自己收緊的 `--max-depth` 在重播時可能低於當下深度，`aig -f` 遇錯即停，要重試或改用寬鬆上限。6s163 同一流程三次重播 AND 差到 4%，LLM 的「最佳」有一部分是挑雜訊。

LLM 預設會太早停（5–8 回合就說收斂），提示加一句「平坦不代表結束，用 checkpoint 比兩種策略」就能多跑一倍回合。6s163 上它找到的有效招式是 resyn2rs 之間穿插 `rewrite -z`、`refactor -z -N 12`、`resub -F`，固定重複 resyn2rs 會卡在約 668k。詳細數據見 ~/aig-archive/aig-round4/explore/REPORT.md。

逐命令 GPU flock 只序列化命令，各 LLM 的常駐 AIG 程序仍保留 CUDA context。cthulhu 的 4070 Ti 上 21 個 AIG 程序曾合計用 10,896 MiB，同時一個 polish-B 命令遇到 `cudaMalloc` OOM。把同時探索從 18 降到 10，加上 4 個固定流程 worker 時，GPU 用量抽查為 6,140 MiB，原失敗點重跑通過官方 CEC。調並行前用 `nvidia-smi` 看顯存用量，並在大圖進入時留暫存空間。

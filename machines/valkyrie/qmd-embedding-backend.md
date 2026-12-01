---
title: valkyrie 上 QMD 在 cuMemAddressReserve 失敗時可用 Vulkan
scope: machines/valkyrie
status: verified
updated: 2026-12-02
---

在 valkyrie 更新 `memory` 向量時，若 node-llama-cpp 在 `cuMemAddressReserve` 報 CUDA out of memory，先讀取 QMD config 的 `models.embed` 與 GPU 狀態。2026-12-02 的 RTX 4090 當時仍有約 24 GiB 可用，索引沿用 Qwen3-Embedding-0.6B Q8。CPU fallback 在研究主機有負載時處理得很慢。這台已安裝 QMD 的 Vulkan backend，可沿用相同 config、模型與索引執行：

```sh
QMD_LLAMA_GPU=vulkan QMD_EMBED_PARALLELISM=1 qmd embed -c memory --max-docs-per-batch 2
```

請在 shared-memory 的 QMD 環境執行，並確認先前的 embed 已退出。這次補齊 35 篇的 119 個 chunks；用 `qmd status` 查待處理數，再查目標文件的 hash 是否已有完整 chunks。單做關鍵字搜尋無法驗證向量。CUDA 當時失敗的根因尚未定位。

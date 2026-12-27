---
title: QMD embed：CUDA out of memory 改用 Vulkan、只先嵌入一篇、update 誤報全部缺向量
scope: tools/retrieval
tool: qmd
status: active
updated: 2026-12-28
tags: [qmd, embed, cuda, vulkan, collection, backlog, vectors, pending, cleanup]
---

# QMD embed 的常見問題

沒有 GPU 的主機見 [改用 BM25](qmd-on-cpu-only-host.md)。

## `cuMemAddressReserve` 報 CUDA out of memory

`qmd embed` 經 node-llama-cpp 報這個錯時，先看 GPU 狀態與 config 的 `models.embed`。退回 CPU 在忙碌的主機上很慢。若已安裝 Vulkan backend，可以沿用同一份 config、模型與索引：

```sh
QMD_LLAMA_GPU=vulkan QMD_EMBED_PARALLELISM=1 qmd embed -c <collection> --max-docs-per-batch 2
```

- 先確認之前的 embed 已退出。
- 完成後用 `qmd status` 看待處理數，再查目標文件的 hash 是否有完整 chunks。關鍵字搜尋有結果不能證明向量存在。
- CUDA 失敗的根因當時沒有定位。可另查程序的虛擬位址上限，見 [ulimit -v 與 CUDA pool](../../domains/gpu/cuda-pool-allocation-speed.md)。

## 只想先算一篇新筆記

`qmd embed` 只能用 collection 過濾，沒有單檔參數，並依路徑順序處理。有積壓時，新筆記可能排在很多篇後面。

1. 停掉正在跑的大範圍 embed。已提交的向量會保留。
2. 建一個只含該筆記的臨時 collection，只對它跑 embed（`-c <temp>`）。
3. 移除臨時 collection。原 collection 裡的同一篇和共用的向量仍在。
4. 在原 collection 用 `search`、`get` 讀回，並核對該篇的 chunk 數。

無 GPU 主機上 6 個 chunk 用 47 秒。NFS 卡住時這個方法也會停住，先處理儲存，不要一直重試。

## `qmd update` 說全部文件都需要向量

- 症狀：結尾提示有 1,081 筆需要向量，數字剛好等於內容總數，接著 `qmd embed` 卻只處理 3 份。
- 原因：自訂 embedding 模型時，這行提示是用預設模型計數，向量齊全也會列出全部。直接查索引的 SQLite，實際缺 0 筆。
- 做法：不要因此重建全部向量。用實際設定的模型執行 `qmd status`，Pending 和 Orphaned 都是 0 就是完整的，再用一句語意查詢確認新筆記找得到。
- 孤兒向量（內容已刪或改過）用 `qmd cleanup` 清，也會壓縮資料庫。

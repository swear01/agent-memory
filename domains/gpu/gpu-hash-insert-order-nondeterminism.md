---
title: GPU 平行程式輸出不固定：hash table 探測上限、重複 key、CSR 列序、配置位址；linear probing 聚集變慢
scope: domains/gpu
status: active
updated: 2027-01-01
tags: [CUDA, hash-table, linear-probing, atomicCAS, race, determinism]
---

同一個輸入每次寫出不同檔案，但大小與品質相同時，先查 hash table 的插入順序。只有某一個輸入會發生也算，很多案例看起來一直穩定。

- **重複 key**：對 value 做 atomic min（初始化為全 1），保留最小的 id。
- **探測步數有上限**（例如插入最多 64 格、查詢最多 32 格）：沒有重複 key 也會不固定。表接近半滿時，有些 key 離起點超過上限，哪些 key 查不到由執行緒順序決定。修法：插入和查詢都找到 key 或空格才停；表至少留一半空格，迴圈必定結束。
- **atomic scatter 填的 CSR 列序**會改變平手的選擇。要逐項對照兩個版本時先固定列序，並和正常計時分開。

驗證：新舊版各跑 60 次，用 `md5sum | sort | uniq -c` 比較。跑 3 次常常抓不到。

## Linear probing 比 `std::unordered_map` 還慢

- **症狀**：自寫的 flat table 在大輸入較快，中型輸入反而慢一倍。
- **原因**：乘法 hash 取了乘積的中段位元（`(k * C) >> 20 & mask`），它不受 key 的高位影響，相近的 key 會擠在一起。
- **修法**：取最高位元 `(k * C) >> (64 - log2(容量))`，key 和 value 放同一個 slot。中、大型輸入都要量。

## 改了配置方式後，品質整體偏向一邊

平行提交的結果會隨時序改變，記憶體位址不同就可能讓中位數穩定地偏移，看起來像新版變差。先做對照：舊版不改邏輯，只把配置位置往後移 4 KB。舊版也出現同樣的偏移，就不是改動造成的。

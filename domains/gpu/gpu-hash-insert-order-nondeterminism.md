---
title: GPU 平行程式輸出不固定：重複 key 與 CSR 列序，以及改配置位址讓品質中位數偏移
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, hash-table, atomicCAS, race, determinism]
---

- 去重 hash table 的插入順序造成的不穩定，推測只有輸入含重複 key 時才發生，所以很多案例看起來一直穩定。修法：重複 key 時對 value 做 atomic min（初始化為全 1），保留最小的 id。
- **atomic scatter 填的 CSR 列序**會改變平手的選擇。要逐項對照兩個版本時先固定列序，並和正常計時分開。

## 改了配置方式後，品質整體偏向一邊

平行提交的結果會隨時序改變，記憶體位址不同就可能讓中位數穩定地偏移，看起來像新版變差。先做對照：舊版不改邏輯，只把配置位置往後移 4 KB。舊版也出現同樣的偏移，就不是改動造成的。

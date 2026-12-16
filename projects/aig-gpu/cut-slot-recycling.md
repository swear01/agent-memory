---
title: AIG GPU cut slot 回收需要 ALAP 和 slot 內連續布局
scope: projects/aig-gpu
status: active
updated: 2026-12-16
tags: [AIG, CUDA, cuts, VRAM]
---

在 rewrite 裡試 slot 回收時，先用鏈上真正餵給 rewrite 的圖估同時活著的 slot。ASAP 層序會把等深層 fanout 的 cut 留很久。用 resident analysis 的 `rev_level` 排 ALAP，零起算層為 `depth - rev_level[node]`，讓每個節點貼近最早的 AND fanout。回收點要等最深的 AND fanout 層執行完。用最大 fanout 節點編號判定，在 b19、netcard 曾導致非等價。

- 以 GPU `atomicMax` 算最後使用層、分桶排程，FIFO 在 GPU 發還 slot。主機只讀按層計的 offsets。將根評估接在每層列舉後，保留每個有 match 的最高順位 cut，最後選擇用完就釋放。保留完整 cut 表給評估或讓勝者 cut 跨 pass 存活，會吃回峰值差。
- 在 `5d3e40c`／RTX 4090，twenty 四個 rewrite 輸入的 ALAP pool 約 11% AND，之前的 ASAP 原型約 54%。移除主機逐點記帳後，沿用 plane-major 布局時，twenty 的 `evaluate_roots` 仍平均多約 41 ms／趟。把一個節點的 cuts 在物理 slot 內連續存放後，twenty、twentythree、sixteen 三輪交錯的暖鏈時間和 NVML 峰值都下降。移植時要同時 profile 列舉與評估，避免以 pool 體積推估鏈時間。
- 對照 ASAP、ALAP 不回收與 ALAP 回收的 match 指紋時，三種模式讀同一份輸入快照。分別跑完整鏈可能從第一個 balance 就產生不同 AND 或節點編號，後續指紋會因輸入改變而失配。完整鏈另做 ABC `cec -n`。若 AND 數改變，先驗等價再解讀品質。

歷史對照為 `f8c2961` 的 ASAP 原型。其主機處理 last fanout、逐層上傳 slot，以及提前回收的 bug，使該版速度和品質量測無法代表 ALAP。原始資料在 athena 的 `~/Documents/archive/aig-archive/aig-round3/cut-recycle/REPORT.md`。ALAP 量測與快照在 `~/Documents/archive/aig-archive/aig-round3/cut-alap/REPORT.md`。

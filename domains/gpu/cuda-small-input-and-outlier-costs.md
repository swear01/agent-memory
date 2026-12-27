---
title: CUDA 流程對小輸入慢，或少數大工作拖住整張卡
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [CUDA, performance, stack, load-balancing, benchmark]
---

## 少數特例拖住全部

近百萬節點的寬淺圖，一個階段約 0.8 秒：近 70 萬個工作裡只有 282 個超過 64 個輸入，每個由單一 thread 處理，每走一步又重掃整組。寬工作改用兩條已排序的佇列（線性時間）和雜湊去重，再讓 32 個 thread 合作；只有寬工作放 global memory，其他留在 shared memory。降到約 0.05 秒。

## 每個階段的固定成本

一百多個節點的輸入，有的階段也要 16–23 ms，暖機後一樣。

- 有用：不在每個階段調整 stack limit；把 kernel 內的小遞迴改成迴圈，就不必動 stack，大輸入還少占約 500 MB。
- 有用：小輸入從自己預留的小 arena 配置，避開 driver 記憶體池第一次配置的約 7 ms。arena 只給小輸入用，否則大輸入會更早 OOM。
- 沒用：拿掉 device heap。第一個 kernel 的約 3 ms 是 driver 啟動成本。
- 省不掉：每個程序啟動加結束 CUDA 約 0.2 秒。很多小輸入放進同一個程序；報速度時分列含與不含啟動。

## 驗證時容易漏的情況

- 測低顯存時，另開程序占住顯存，讓可用量從 1 GB 掃到 8 GB。有個當機只在剩約 1.4–1.8 GB 時出現，小輸入也會中。
- 調小初始 stack 能加速小輸入，卻可能把大量工作推給較慢的重做路徑，超大輸入曾慢約 5%。用最大的輸入重測。
- nsys 匯出的 SQLite 沒有 `CUPTI_ACTIVITY_KIND_KERNEL`：若程式跳過正常的 CUDA 收尾，先恢復正常結束再錄（**未驗證**，由發生順序推得）。

stack 的顯存成本見 [kernel stack frame](cuda-kernel-stack-frame-vram.md)。

私人細節：用 `qmd.sh --private` 搜尋「cuda small input and outlier costs」。

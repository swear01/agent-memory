---
title: 用注入 RTL 錯誤產生回歸失敗資料集：逾時分類與 harness 陷阱
scope: domains/eda
status: active
updated: 2026-12-28
tags: [rtl, mutation, vcs, uvm, riscv-dv, dataset]
---

把已知錯誤注入 CPU RTL，跑 UVM 與參考 ISS，再收集失敗 log 當標記資料時使用。

## 某個錯誤一直收不到案例：兩種逾時要分開

| 結果 | 意思 | 處理 |
|---|---|---|
| 注入後跑到全域 `TEST TIMEOUT!!` | 程式失控 | 寫會明確結束的定向刺激 |
| UVM 檢查器報「N 個週期內沒等到」 | 真正的功能失敗 | 應該收，不是環境逾時 |

收集程式若看到 `timeout` 字樣就拒收，會丟掉最後一種。

## 定向 harness

- 一發現錯誤就 `uvm_fatal`，trace 可能還沒寫出，案例會被當成環境異常。拿掉 fatal 只報 `uvm_error`，又可能跑到全域逾時。可行做法：等到 RVFI 有活動或固定上限，再延遲約 10 個週期，才報 error 並 fatal。
- VCS 不接受 automatic task 的變數當 `force` 的右值。改用 module 層級的 `logic`，在 task 裡先賦值再 force。
- oracle 只檢查這個錯誤直接影響的訊號。多要求一個會被正確邏輯清掉的副作用，乾淨 RTL 也會失敗。

## 省時間

- Ibex 的 `make sim` 相依於編譯，逐 seed 呼叫可能每次都重編。先查能不能編一次、跑多個 seed。
- 工作目錄從 NFS 移到本機 NVMe，單一案例由約 59 秒降到 46 秒。
- 打包時串流壓縮 `sim.log`。失控的模擬可寫出數 GB，整份讀進記憶體會卡住。
- 模擬可以平行，但把結果升格到共用目錄與索引要逐一進行。平行升格曾發生暫存目錄競態。

私人細節：用 `qmd.sh --private` 搜尋「rtl injected bug failure dataset」。

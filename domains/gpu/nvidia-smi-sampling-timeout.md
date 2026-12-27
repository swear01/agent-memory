---
title: GPU 批次被停下但 GPU 沒壞：主機過載讓 nvidia-smi 逾時、多卡 job 十幾秒就被 SIGTERM
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [nvidia-smi, monitoring, timeout, load-average, benchmark]
---

`timed out after N seconds` 的 N 是奇怪的小數（0.09、0.28）時，是多個查詢共用一個取樣間隔的剩餘時間。給每個查詢自己的時限。

## 主機整體過載

- `nvidia-smi` 取樣時限放寬到 30 秒後批次又停，查詢實際花了 30–34 秒：同機其他人的工作把 load average 推到約 130（32 核）。只看量測用的那幾顆核心，會漏掉真正的原因。
- **做法：** 不要再加長時限。每次取樣一起記 1／5／15 分鐘 load average，開跑前等 15 分鐘 load 降下來。等待條件只看 load；加上「沒有其他人的程序」會讓機器一直空等。
- 參考值：最慢約 2–12 秒屬正常；15 分鐘 load 約 60（32 核）的批次能跑完。

## 多卡平行時 job 在 10～17 秒內被 SIGTERM（rc 143）

不是 GPU 故障或程式錯誤。沒有 slurm 的共用機器可能有定期檢查，超過每人 GPU 數的上限就 TERM→KILL。先問清楚上限再決定平行數。

- 同一張卡跑兩個 job 不會被殺，但實測每個慢 1.8～1.9 倍，總吞吐量沒有增加。
- 閒置的 H100 大約佔 80～130 MiB，不代表有人在用；要看有沒有別人的 compute process。

私人細節：用 qmd.sh --private 搜尋「共用 GPU 使用限制 nvcc」

---
title: AIG GPU 寬 resub cut 用分組真值表控制每 thread stack
scope: projects/aig-gpu
status: active
updated: 2026-12-08
tags: [AIG, CUDA, resub, truth-table]
---

移植 `resub -K 12` 時，先用 Nsight 按 pass 確認 CPU fallback、整圖搬運和搜尋時間。twenty 的最後一次 `-N 2` 原本在 CPU 花 25.6 秒，整條鏈的雙向裝置複製共約 63 ms。單純把 64 個 64-bit words 放在一個 CUDA thread，`cuobjdump --dump-resource-usage` 仍量到 85,632 bytes frame，該步花 21.3 秒。切成四或八個 lanes 分攤完整表，再用一致的 subgroup mask 核對每個等價與包含判斷，才降到秒級。 [AIG PR #93](https://github.com/swear01/AIG/pull/93)

用共同賦值的子集先排除候選時，只把可能命中的根交給完整搜尋。子集上的常數、literal 或兩層式可能是碰撞。逐個重驗所有碰撞會放大 `-N 2` 的配對成本，重搜整個有命中的根可把這份成本限制在一次。抽查 K=9–12、N=0–2 和零增益模式時，逐根對照完整搜尋能檢查篩選有無漏掉候選。驗 CUDA 還要跑 `synccheck` 確認遮罩中各 lane 都到達同一個投票。

在 #93 的第一次精確 K=12 kernel launch，12,944 bytes frame 使 RTX 4090 的 NVML 常駐量上升 948–950 MiB，CUPTI 沒有等大的配置事件。把 64 個真值表 words 分給 16 個 lanes，每個 lane 最多四個 words，frame 降到 7,888 bytes。比對 NVML 與 CUPTI 時也要對齊 `cudaMalloc` 的整個 host 呼叫區間。6s299b685-comb 的短尖峰先出現在 NVML，約 0.1 ms 後才有 CUPTI 配置紀錄，實際來自 396 MiB 的 commit scratch 成長。 [AIG PR #95](https://github.com/swear01/AIG/pull/95)

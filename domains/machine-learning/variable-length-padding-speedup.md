---
title: 訓練 GPU 滿載仍可能大半在算補空：變長動作與序列
scope: domains/machine-learning
status: active
updated: 2026-12-28
tags: [pytorch, transformer, padding, throughput, reinforcement-learning]
---

症狀：GPU 使用率 97–99%、學習階段占滿時間，看似已到上限，直覺想手寫 attention kernel。

- 先用一份已存的 rollout 算補空比例，不必占 GPU。一次實測：實體 token 補空 7.5%、attention 方格 15.4%，**動作評分頭 94.8%**。
- 原因：平均只有約 6 個合法動作，但極少數長選單有 194 個，整批都補到最長。
- 做法：只對真正合法的動作算分，最後才補齊成矩陣；序列也改成變長打包。
- 結果（RTX 4090、batch 4096）：端到端快約 22%，顯存峰值少 3.2 GiB。補空比例高不代表整體能快同樣倍數。數值檢查包括輸出、梯度、多步 AdamW 與遮罩邊界。
- SDPA 帶布林 padding mask 時，那次的編譯快取顯示走 Efficient Attention，不是 Flash。只消除 attention 補空，理想的局部加速約 1.18 倍，不是第一優先。
- 手寫 kernel 前先算上限：GPU 端就算不花時間也只會快不到兩倍，之後就卡在模擬器，所以沒有動手。

等價門檻怎麼訂，見 [種子雜訊與門檻](rl-ab-comparison-noise.md)。

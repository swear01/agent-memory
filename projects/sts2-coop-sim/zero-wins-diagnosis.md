---
title: STS2 合作模型從零訓練 0 勝時怎麼查
scope: projects/sts2-coop-sim
status: active
updated: 2026-12-26
tags: [sts2, slay-the-spire, reinforcement-learning, ppo, training, reward, evaluation]
---

# STS2 合作模型從零訓練 0 勝時怎麼查

症狀：`won 0/1024`，平均樓層先升後平，但 `explained` 約 0.95，看起來像學得很好。

1. **先核對這次用了哪些設定。** 讀訓練程式的預設值和啟動指令，列出計畫中已做和未做的項目。舊設定的 0 勝不能當成新方法無效的證據。
2. **不要把高 `explained` 當成會贏。** 從沒贏過時，估值頭只學會預測死在幾樓。看勝率和樓層曲線。
3. **分開「練太少」和「卡住」。** 決策數和文獻比（單角色單人模型用到數十億個決策），再看後半段樓層是否還在升。
4. **看起點難度。** `coop.train` 預設就是恐懼模式、進階 10、2–4 人、六角色混合，`--level 0` 不代表簡單。便宜的對照只改難度：`--players 1 --ascension 0 --no-dread --careless 0`。
5. **算折扣。** `gamma` 按每個決策打折，0.999 在 1,000 個決策後只剩約 37%，通關獎勵傳不太回來。

## 評測陷阱

`coop/evaluate.py` 若沒有把 `ascension` 傳給 `sim.Runs`，會用預設的 10，低進階訓練的模型就被測成 A10。評測前核對進階、`--dread`／`--no-dread` 和 `--players` 都和訓練相同。`sim.Runs` 若沒有角色參數，每局從六個角色隨機抽，不能當成單角色實驗。

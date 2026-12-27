---
title: "改 SRAM bank 映射或 macro 排法前的便宜篩選"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [SRAM, single-port, banking, floorplan, cycle-model, area-time]
---

# 改 SRAM bank 映射或 macro 排法前的便宜篩選

適用：多顆單埠 SRAM 的加速器，想用新映射、共用位址或新排法省面積。下面每項都能用既有的存取 trace 離線算，多數方案在這裡就會被淘汰。

## 除了重播 trace 數衝突，還要查
1. **容量要逐時刻算。** 資料加上中繼表、checkpoint、在途寫入，找峰值。少一顆 SRAM 的方案常在「原資料剛好放得下」時漏掉中繼表。「已寫入的表」和「之後真的會讀的表」分開列；後者是事後才知道的，硬體要有因果依據才能丟。
2. **最忙的 bank 對上最短的窗。** 任意重排、每筆只讀一次時，單一 bank 的次數仍大於窗長，就直接淘汰。連續分區常讓單一 bank 過載，交錯排列可能救得回來。

## 用面積 × 時間判定
同時脈下，可容許的新拍數 = 原 die × 原拍數 ÷ 新 die。先算「每多一拍要省多少面積」，再看方案有沒有可能補回來；多幾拍不一定是壞事。

## die 面積別高估
- 可放標準元件的工位要扣掉 macro 的真實 GDS 外框、電源環，並確認電源與地兩條 rail 都接得到。只數有供電軌的列，可能高估四成以上。
- 拿舊版當基準前，用同一口徑重數。舊版的 die 較小，可能是因為有元件壓在 macro 外框內。

篩選通過後，下一步是合成最緊的小核，見 [accelerator idea screening](accelerator-idea-screening.md)。

私人細節：用 `qmd.sh --private` 搜尋「single port bank remap screening」。

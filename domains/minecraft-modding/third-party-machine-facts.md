---
title: "Mekanism、Immersive Engineering、Flux Networks 的配方與轉換機制（1.21.1）"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [mekanism, immersive-engineering, flux-networks, recipe, compat]
---

核對過 jar 內的配方 JSON 或 bytecode。數值只適用所列版本，執行時應讀 live recipe，不要寫死。

## Mekanism 10.7.19（build 85）

- `mekanism:chemical_conversion` 是真的會執行的配方：物品放進機器的化學槽時，由 `ChemicalInventorySlot.getPotentialConversion` 轉成 chemical。
- Osmium Compressor 消耗的是 osmium chemical，不是錠。錠 → 200 mB，塊 → 1,800 mB。
- Metallurgic Infuser：紅石粉 → 10 mB，富集紅石 → 80 mB。多數配方消耗 10，少數 40 或 100，逐條讀。
- 同一輸入可以有多種輸出：紅石粉也有 `energy_conversion`（10,000 FE），掃描器不能找到第一個就停。
- Heat Generator 的輸出隨溫差與環境變化，不能當成「每個燃料固定多少 FE」。

## Immersive Engineering

- recipe type 要用 `IERecipeTypes.X.get()` 的實例；用 registry 查到的對不上。
- 多方塊機器有對應的主方塊物品（如 `immersiveengineering:crusher`），可直接當機器圖示。

## Flux Networks 8.0.0

- 紅石變 flux dust 不是配方，是左鍵點黑曜石的世界事件：黑曜石下方一格放紅石掉落物，再下一格是基岩或 flux block，一次最多 512 個，1:1，不需要工具。
- 受伺服器設定 `enableFluxRecipe` 控制，預設開。抽象成合成時也要遵守。

私人細節：用 `qmd.sh --private` 搜尋「Mekanism 轉換 相容決定」。

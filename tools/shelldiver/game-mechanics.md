---
title: Shelldiver 遊戲機制：補給、水母、滿包、轉換台與結局
scope: tools/shelldiver
status: active
updated: 2026-12-28
tags: [shelldiver, game, mechanics]
---

# Shelldiver 遊戲機制

由原版程式與實機核對。Step 是原版模擬步。

## 補給與採礦

- Submarine Recover I 只補氧。Submarine Recover All（Recover II，`o_skill_submarine_recover_all`）在潛艇空氣圈同時補滿氣泡槍備彈與電漿槽，補完還要換彈。
- 採礦冷啟動蓄能 140 幀；Plasma Charge I、II 各 5 級時 35 幀。35 幀的配置連按 28 幀不會成功。射線打到資源才生成採礦投射物。
- 1000m 正常耗氧是每 30 幀 4,000。

## 水母

- 藍、黃水母碰觸扣氧 20,000、40,000，擊退並短暫停用工具。Shock Resistance I 使扣氧乘以 0.4。
- 1100m 水母在 240 像素內開始累計，無技能時約 55–66 Step 後做 40% 觸發判定；Shock Frequency 把前段乘以 6（327–396 Step）。
- 紅閃和擴圈預警固定 120 Step，脫離觸發圈後仍會爆炸。藍、黃爆炸半徑 100、120 像素，沿地形擴張並跟著水母移動。
- 圖上的紅圈會變大再回彈，不能用大小換算倒數。
- 1200m 普通紅水母 800,000 HP，稀有度再乘血量。爆炸狀態免疫氣泡，游出房間上緣會回到深處並補滿血。

## 滿包與倉庫

- 還有空格卻顯示 FULL：剛抓到的種類或稀有度沒有相容格也算滿包。單格上限 99，已佔格的餘量只屬於同一組種類與稀有度。
- 啟用滿包自動開庫存時，約 60 Step 後開啟並短暫鎖住關閉。
- 商店容量也按物種與稀有度計算。背包堆疊已滿時，先賣背包再從倉庫提領。
- 長按箱子可能只領一筆，反覆領取到待售與待領都歸零。

## 技能與轉換台

- Transmutator Automation（1,000 黑曜石）讓完成品直接送到商店，仍要自己投入漁獲。轉換台可放 4 格 × 99。
- Transmutator Sell（50,000 黑曜石）實測生成速率幾乎不變（約 5.5 隻／秒），售出速率約加倍。
- Bubble Size II 需要 Bubble Damage VII 至少 1 級，兩級各 2,000 黑曜石。
- 通訊器要 10,000 水晶，先保留。
- Shock Resistance II 與 Bubble Damage X 各消耗 1 瓶生命藥劑。
- 潛艇倉庫擴充是否持有看 `submarine_storage_available`；`show_restart_button` 只是一次性提示。

## 結局與存檔

- 吊床結局完成的條件是存檔的 `has_played_hammock_cutscene` 為真。
- 1200m 是第 12 海域 `rm_ocean_magma_03`。
- 錢箱動畫可能在第一次寫檔後才播完，存檔會暫時短少；下一趟出航會補存。
- 全技能核對：加總 `skills_saved`，對照 `total_skill_levels_upgraded`，再逐節點看 `rank == maxRank`。靜態價格表會漏掉最後幾級的條件價。

橋接與存檔格式見 [YYToolkit 橋接](yytoolkit-bridge.md)。自動化操作流程用 `qmd.sh --private` 搜尋「Shelldiver 原生 CLI」。

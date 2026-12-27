---
title: 建初始 AIG：起始電路的差距可能大過後段最佳化，以及從真值表認出函數
scope: domains/eda
status: active
updated: 2026-12-28
tags: [AIG, ABC, Yosys, truth-table, reverse-engineering, BDD, ttopt, LLM, IWLS]
---

小型函數（可窮舉驗證）的 AIG 停在某個大小時，先換起始電路，再加搜尋時間。先用多種方法建圖，各自最佳化。

## 從真值表建圖

IWLS 2025 `ex120`（全部通過 `&cec -t`）：

| 建圖 | AND | 深度 |
|---|---:|---:|
| 直接 `strash` | 456 | 16 |
| `collapse; sop; strash` | 360 | 13 |
| `clp; reorder; muxes; strash`（BDD → MUX） | 301 | 14 |
| `&ttopt -I 8 -O 2` | 280 | 14 |
| `&dg2 -f`（decision graph） | 327 | 14 |

- 後段最佳化補不回全部差距。[decision graph 論文](https://people.eecs.berkeley.edu/~alanmi/publications/other/iwls25_dg.pdf)的起點反覆跑 `compress2rs` 後，仍比 BDD 起點約少 15% AND；SOP 起點最淺。
- 2025、2026 前幾名多半先辨認函數並直接產生對應電路，再加上述起點，最後用 ABC、mockturtle、eSLIM 或 SAT 收尾。資料：[2025](https://github.com/alanminko/iwls2025-ls-contest)、[2026](https://github.com/alanminko/iwls2026-ls-contest)。

## 已知函數時直接換架構

- 平方：Yosys 把 `x*x` 當一般乘法，沒合併 xᵢxⱼ 與 xⱼxᵢ。換成平方專用的部分積，比從一般乘法起點長時間搜尋更小。
- 有效的通用做法：
  - 建圖時就合併功能相同的節點，影響最大。
  - 合併選擇訊號相同的多工器；辨認「遮罩 XOR」其實是交換。
  - 乘法每兩位元一列、共用 3x；加法樹依到達時間排列。
  - 子函數共用；常數除法用專用結構。
- 試過沒有幫助：Booth、Wallace、nonrestoring 除法、手動化簡平方相鄰項（節點合併已涵蓋）。

## 留哪些起點

- **不要只留 AND 最少的一份。** 同一函數的幾種等價 RTL，AND 可差數倍，深度排名又不同；同時在意面積和深度時，較淺的也要留。起點最小，搜完也不一定最小。
- 比較最佳化演算法時，固定同一份初始圖，否則量到的是建圖差異。

# 從完整真值表認出背後的函數

拿到十幾個輸入的多輸出真值表，想知道它在算什麼時用。可以每張表開一個新的 LLM session，只給表和中性說明。

## 線索

1. 出現最多次的輸出常是 NaN 或無限大，由它推浮點格式。再試各種尾數寬度，數不符的列。
2. 只剩少數列不符時，懷疑兩次捨入：先轉較寬的格式運算並捨入，再捨入回窄格式。

## 單張表認不出時，看整組

有些函數很難從單張表反推，但可能和另一張已解出的表是同一個演算法，只差寬度；把已解出的規則推廣過去，再逐列比對。

- 先比對各表的輸入寬度，找出可能同一組的。
- 只求認出函數時，讓各 session 共享題組資訊。要做盲測才隔離。

## 驗證

- 執行候選程式時擋掉檔案讀寫，並檢查程式大小與長常數，避免它只是把表抄進去。
- 盲測若只靠指示加事後查指令紀錄，不能排除模型記得公開題目。

後續搜尋見 [面積與深度的搜尋](aig-area-depth-sweep.md)。

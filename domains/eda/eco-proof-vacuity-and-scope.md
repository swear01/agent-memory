---
title: "netlist ECO 的證明：空洞的 ALL HOLD、兩個 ECO 疊加後壞掉、FM-588 與 Conformal ECO 不能用"
scope: domains/eda
status: active
updated: 2026-12-28
tags: [z3, miter, equivalence, eco, vacuous-proof, dont-care, formality, conformal, retiming, FM-588]
---

## 證明腳本假通過的實例

- 遇到包在 wrapper 裡的 cell 就跳過；netlist 解析成空的，接線檢查也跟著跳過，仍印通過。
- 背景 thread 丟出例外，主程式仍回傳 0；參數打錯，卻默默去證另一種情況。

## 涵蓋範圍

- 證明檢查的是 ECO **套用前**的結構，要在它實際套用的那版 netlist 上跑。拿最終 netlist 跑會失敗，因為結構已被後面的 ECO 改掉，不是設計錯。
- 忽略 clock 的 miter 只涵蓋資料邏輯，不能替 clock gate 的改動背書。
- 「只在 clock 關掉時才不同」的改動，純組合檢查一定判不等價。另證 enable 關閉的條件，再靠 gate sim。
- 暫存器改存反相值（Q／QN 對調）後，逐暫存器對應的 miter 不適用。
- 大範圍重組後，內部節點證不出來是正常的。看暫存器輸入與 primary output 是否都證到。
- 二值等價不涵蓋 X 行為，見 [gate level sdf sim debug reset x](gate-level-sdf-sim-debug-reset-x.md)。

# 兩個各自證過等價的 ECO 疊在一起卻壞掉

- 原因（讀 netlist 推得，當時未模擬確認）：ECO A 凍結某條 bus，前提是「只有原本的目的地會讀它」；ECO B 把一個 bus 外的 cell 換接到這條 bus 的內部 net，多了一個讀者。
- 把 don't-care 前提寫成可檢查的條件，例如「這些 net 的 fanout 只到這些端點」。套用當下在現行 netlist 上重查，不符就跳過。換過套用順序或新增 ECO 後，重跑全部證明。
- 已經壞掉時，比對套用前後兩份 netlist，找出被凍結 net 的「新讀者」。先拿掉那一列，不必整個 ECO 放棄。

# 在 DC retiming 過的網表上用 Conformal／Formality ECO

情境：網表經過 DC retiming 且打平，之後 RTL 有小修改，想讓工具自動產生功能性 ECO patch。兩套工具都不能直接用。

- **Conformal ECO**：還沒改任何東西，RTL 對網表就有數千個不等價點，patch 沒有可信的起點。
- **Formality ECO**：報 `FM-588`，不支援 retimed register 的 fan-in／fan-out。打平的設計等於整個 top 都不能做。
- **拿掉 retiming guidance 硬跑**：會產生 patch，但多了九百多顆 cell、新增數十顆 FF，還用到 dont_use cell，不能採用。
- 先檢查基準：原 RTL 加 SVF 對原網表若已經 fail（可能是 retiming guidance 沒被讀入），新 RTL 的 fail 就不能當成 ECO 有錯。

可行的做法是手動在網表加同一個邏輯差異，再做**網表對網表**的等價檢查，實測全過。參考網表的作法見 [innovus postroute eco closing](innovus-postroute-eco-closing.md)。

- 把帶 enable 的 FF 換成 DFF 加 MUX、而且狀態反相時，Formality 要用 `set_inv_push`，否則會報不等價。
- 合成時保留 `default.svf`，事後補不回來。

相關：[dc post compile netlist eco](dc-post-compile-netlist-eco.md)、[post synthesis netlist eco energy](post-synthesis-netlist-eco-energy.md)

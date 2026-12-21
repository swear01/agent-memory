---
title: SCE 閘級模擬的 reset X 與卡死兩個根因
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-22
---

# SCE 閘級模擬的 reset X 與卡死兩個根因

## 追查閘級模擬中延遲出現的 reset X

RTL 回歸通過、閘級模擬收到輸入卻沒有輸出時，用相同 testbench 和 cell models 分別跑 DC mapped 與 FIT 網表。做零延遲診斷時啟用 `+notimingcheck +nospecify`，限制 log 大小，並記錄模擬時間、時脈邊緣數、輸入與輸出計數。兩版在相同拍數出現第一個控制 X，即可從 DC 網表開始追。用同一 pattern 的已知正常網表對照，從第一個控制 X 逆推到產生它的比較器，再回看比較運算元從 reset 起的 D、Q 與時脈。

SCE388 B 的計數器最高位 `tN[4]` 在有效同步 reset 後仍為 X。直到第 7,113 拍，低四位首次在相關控制條件下等於 4，高位才決定五位元相等比較的結果。第 7,114 拍 `slot_end` 變 X，下一拍 FSM 變 X。DC 將計數器正反相回饋合併到 reset 的組合邏輯，已知 0、1 代入都能清零，四態模擬仍可能保留 X。

驗證根因時，在診斷用模擬只對該位元的 D 做一次介入，讓它跨過一個有效 reset 上升緣取 0，隨即釋放。以原網表作未介入對照，比對後續狀態、逐字輸出和完成拍數。此案在 PAT2 與 PAT5 均恢復全部預期輸出與基準拍數，原網表兩案均跑到 watchdog 且輸出為零。正式驗證沿用未強制訊號的網表與測試。[SCE388 實驗 ledger](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)

### APR 後才出現的 reset X

DC 與 FIT 使用同一份合格網表時，仍要在每個新 APR 網表上用自然 reset 檢查啟動。SCE389 的 98-row J1 在 1.610 與 1.660 ns 都收完 6,016 筆輸入後停住。與相同輸入的 v14b 逐拍比較，第 5 拍的 `tN[4:0]` 已經分別為 `00xxx` 與 `00000`。先比對各 bit 的 D cone、cell pin 和第一次已知值。可在完全不干預 DUT 訊號的情況下，以兩個週期的同網表及已知正常網表分辨這類 reset 問題。

這次 APR 把三個 mux 拆成帶反相回授的邏輯。mux 選擇腳為 X 且兩個資料腳同為 0 時，實際元件模型中，拆開的邏輯可能得到 X，原生 mux 則得到 0。在同一組 FF 邊界證明全部二值輸入的等價性，並用實際 cell models 從未知狀態自然 reset 檢查 D/Q。本例在原位使用一顆 MX2 與兩顆 MXI2，沿用局部資料線並驗證未改動的 fanout，恢復第 5 拍清零，保留 exact 1.610 的 r2r 裕量。另一個二值等價的做法是給三個 D 加 reset mask；直接從原本只驅動一顆鄰近 buffer 的 reset Q 跨 600 µm 拉線，造成 373 ps setup violation。遇到相同情況，先找已存在且實體鄰近的 mux 輸入，再決定 ECO。修改後須重新從實際 DB 驗證 G2、ICV、LVS 與交件檔 SDF。[SCE389 的 reset 與實體對照](https://github.com/swear01/cvsd-final-sce/blob/10446ec09bb490ba93292aa3451a4ed645e833fc/exp/goal/LEDGER.md)

同一個位元再次在有效同步 reset 下保持 X 時，可在 RTL 用單一保留的標準元件把 reset 加在 FF 的 D 腳前。SCE390 J5c 沿用原本註冊的 `rq_k`，用 `NOR2BX2` 的反相輸入 AN 接 `tN_d[4]`、B 接 `rq_k`，讓 `Y = tN_d[4] & !rq_k`。在允許的 DC 區塊保留這個 gate，映射後核對 Y 直接接到該 FF 的 D。原廠四態模型在 reset 有效且 AN 為 0、1、X 或 Z 時都輸出 0。用未介入的 mapped 網表觀察正常 testbench reset，第 3–5 個下降緣 D 都等於 0，第 4–5 個下降緣 Q 都等於 0；PAT2 和 PAT5 回到原週期與完整輸出數。之後每份 reclaim 網表仍要重新查連線、reset 邊緣與逐案拍數。[SCE390 mapped 驗證](https://github.com/swear01/cvsd-final-sce/commit/a0e5c341d305a4c5c0adb6ec988941c0495a9d71)

### 輸出前已被其他資料路徑讀取的暫存器

比對首筆有效輸出之前的每個時脈邊緣，並在有效 reset 拍後探測實際來源 FF 的 Q。J5c 的 oR 兼作 checkpoint 資料，早在輸出階段以前就接到指標 SRAM 寫入資料 pd 的 D 端。未初始化的 mapped 網表在 PAT2、PAT5 都通過 golden，首筆輸出後各 4,993 個邊緣也全無 pd-D X，但 reset 後 oR 仍全為 X，首筆輸出前 pd[26].D 各有超過 5,000 個邊緣為 X。將未修改的網表當負對照，同時記錄 reset 後的來源 Q 和首筆輸出前後的目的 D，才看得出修正影響到哪一段。[SCE391 負對照](https://github.com/swear01/cvsd-final-sce/blob/eb49304bda2c951813fdf7084c381e23b33d10e8/exp/goal/LEDGER.md)

## 交件 SDF 模擬卡死（out_valid X）的兩個根因與必過關卡

交出檔案的 SDF 模擬可能出現「Runtime exceeded」，同時 out_valid 變成 X、timing check 為 0。STA 和 35 µs 快速模擬都看不到這種卡死。已查到兩個根因：

1. **ECO 重接時脈時換了閘控根。** J5c S66 的 e18 把 pqr_reg_28_ 的 CK 重接到 clk_gate_ckRr_reg ENCLK 底下的 leaf。這顆正反器從上電起就沒被打到時脈，一直是 X；約 12 µs 被選用後，FSM 跟著崩潰。
   - 規則：重接後的 leaf 必須跟原本屬於同一個閘控根（同一個 ICG ENCLK，或同樣不閘控）。
   - 稽核時，CCOpt 合併 EN 等價的 ICG 不算違規。
2. **Innovus place_opt 的 restructure 做出自我迴圈。** 它把 MXI2（S0=tN[1]）改寫成 FE_RC AOI22 `!(a·q + b·~q)`，輸出又接回 q 自己的 D。這種 x/~x 迴圈 reset 清不掉。
   - 修法：`setOptMode -opt_enable_restructure false`。
   - 代價是時序：J6 重跑後 r2r 與 tbout 都變差。

每份 APR 或 ECO 的資料庫，進修補或封版前都要依序通過：

1. 網表自我迴圈稽核：SELFLOOP 必須為 0。
2. 時脈重接的閘控根稽核：違規數必須為 0。
3. 至少一個完整 PAT 跑到結束，拍數要跟標準答案相同（PAT0 18464、PAT2 42894、PAT5 48261）。35 µs 的快速模擬不檢查是否跑完，不能單獨當關卡用。

追第一個 X 的方法：在 5、11.9、20 µs 抓正反器的值，找出從已知變成 X 的時間點，再往前追它的扇入。

證據見 [SCE ledger](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)。相關：[[post-sim-reproduction]]。

---
title: SCE APR／ECO 後模擬卡死（out_valid X）的兩個根因與必過關卡
scope: projects/cvsd-final-sce
status: verified
updated: 2026-12-06
---

交出檔案的 SDF 模擬可能出現「Runtime exceeded」，同時 out_valid 變成 X、timing check 為 0。STA 和 35 µs 快速模擬都看不到這種卡死。2026-12-06 查到兩個根因：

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

證據見 [SCE ledger 12/06](https://github.com/swear01/cvsd-final-sce/blob/main-codex/exp/goal/LEDGER.md)。相關：[[gate-reset-x]]、[[post-sim-reproduction]]。

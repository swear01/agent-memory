---
title: CVSD RAW traceback row replay bank arbitration
scope: projects/cvsd-final-sce
status: active
updated: 2026-11-29
tags: [sce, raw, traceback, phase12, sram]
---

在 24-bank RAW 的 K16 菱形逐列回放中，以 `(bank, word)` 核對同列讀取。模型若把需求直接做成 bank set，左右 circular halo 可能和普通像素在同一 bank 而位於不同 word，會漏算一筆。先做已提交 seam 的 inverse rank，再仲裁。最多 19 個非 wrap 邏輯位置，加上四刀 WB epoch 內最多三個 pending cut，普通窗最多跨 22 個實體欄位，仍可一拍發讀。僅 wrap halo 有同 bank 別址時，留一拍發該 byte。Q 檢查比對完整 `{row,word}`，另用 scalar miter 比對所有實際 taps、cost 和 seam。

估逐列旋轉收益時，基線用實際 phase12 `(x+12*(row&1)) mod 24`，以已套 inverse rank 的位址重排並計入 compact63 query 與尾洞。原本用 `x mod 24` 的差額可能高估收益。SCE282 的兩 context 校準模型中，rot7 僅省約 2%，且介面會牽動 ingress、前掃逆旋轉、WB 與每列 MAP 尾洞。改配置前先用真正 bank map 做 A/B。 [SCE282 RTL 與觀測器](https://github.com/swear01/cvsd-final-sce/commit/25170b13d4aa980fc5035e25d5d8fabe5f8fa402)

在既有 phase12 佈局提升 K16 回溯吞吐時，先讓每個 context 的列需求按 bank 部分發令。只增加整列發令的 contexts，會因一個撞埠位元組讓整列停住；就算可逐 bank 發令，發令頭只看一列也低估剩餘 bank 空位。SCE286 的整機實證讓四個 context 各看四列，先配最早未發完的列，再把餘埠給後續列。用 R+2 tag 送到 ring slot，等該列全發且較早的在途級清空，循序算 ACS；最後一批已註冊的 Q 可直接供當拍 ACS。保持 phase12、早發 MAP 和原 G4 時，兩公版 BT 過 6,163 拍門，代價是 CAP 實測峰達 272 B、宣告狀態多 4,048 bits。估面積與時序時須單獨付預取 buffer、bank 選路與 MAP last-Q decode；不能沿用 CAP128 的面積。 [SCE286 RTL 與觀測器](https://github.com/swear01/cvsd-final-sce/commit/76f94dd77b375496b30157ff0c2ad2242234d065)

## 驗證 speculative CAP 的 rollback

提早用 MAP 回值準備 CAP 列時，miter 要在每帶首次揭露時保存當時的兩個端點、來源與 generation。發生 rewind 後，按原 generation 的端點重建該帶應有的讀址、像素與局部 DP，逐筆核到已發生的 ACS。重算後準備交付的端點、得到 permit 的 G4 issue 與最後 seam 才對照已認證的 trace。若有保留的帶（例如已認證的 band 7），沿用該帶原有的 generation。

用實際接受的 SRAM 讀取核對每一筆實體 Q 的地址、資料和到達拍。跨過 rewind 才返回的舊 Q 仍須出現在交易帳，並證明它沒有寫入新 context、slot 或 pixel。這能區分合法丟棄與漏算一筆回讀。專案的 `exp/area/sce291-margin/check_cap.py` 用 `K291REW`、`K291Q`、`K291CELL` 與 `K291TRACE` 分別核對這些邊界。

## 在 G4 完成 row1 前取得刪欄座標

這版前掃在 y=1 把所有上一列的成本初始化為零。對任一欄 x，U 的候選成本為零，L/R 只會加非負懲罰，三者之後再加同一個像素能量。比較器僅在嚴格較小時更換前驅，故同分保留 U，每個 y=1 像素都連到 y=0 的同一欄。當本刀已認證的頂列座標 x 發布後，row1 本刀刪除的座標也是 x。y=2 的上一列已有逐欄成本；改邊界初值或 tie 順序也須重新證明。

在 BT 尾端預讀下一刀 row1 時，保留 row1 自己先前的 pending 刪欄，只把本刀已發布的 x 補進新 slot，再用下一刀的 pending 數做 rank 轉換。確認下一刀的掃描模式與空 SRAM 埠後才發讀。跨 cut 回來的 Q 用原請求的 row、word 與對應 epoch 核地址、資料及落入的像素槽。SCE292 的 `exp/area/sce255-24k-raw/rtl/raw_full_scan.sv` 實作這項轉換。

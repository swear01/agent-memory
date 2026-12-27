---
title: "Innovus 收最後 10 ps：縮小冷支路、換輸入腳、加線距、用模擬首錯定目標"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, eco, setup, load, spacing, sdf]
---

適用情境：post-route 只剩十幾個端點差 0～15 ps，逐顆放大 cell 已經沒有進展。數字來自高密度設計。

## 雜訊

- 不改任何 cell，只把同一批 net 重繞一次，單一端點就差 ±4 ps，違例數 ±2。小於這個幅度的「改善」不算數。差距只剩約 2 ps 時，同一份清單做幾種小變化同時繞，取全部通過的一份。

## 有效的手段（先試擾動小的）

1. **對調等價的輸入腳**，讓晚到的訊號接到較快的腳。幾乎不動佈局，常有幾 ps。要繞線後驗證：沒重繞的試算曾保留 18 處，實際只有 2 處有效。
2. **加大關鍵 net 的線距後重繞**（`-preferred_extra_space 2`）。共用的 400–600 µm 長線加距後，違例由 11 條降到 2 條。長線靠電容拖慢驅動級，報告把延遲記在 cell 上，要看線長與 slew。
3. **縮小冷支路。** 關鍵 driver 同時推著不急的負載時，把餘裕 50 ps 以上的 sink cell 各縮一級。40 步保留 9 顆，總缺口 66 → 26 ps；另一份 DB 51 → 11 ps。大差距時放大失敗端點較有效，剩幾 ps 時這招較好。
4. 少數關鍵控制線（推多顆 SRAM、超過 1 mm）改走上層厚金屬並加間距，單條可多 80–90 ps。範圍要小，把多條資料長線一起移上去會更差。
5. 整列塞滿時，先縮小同列餘裕多的鄰居，再以 site 為單位平移讓位。搬到遠處會讓時序崩掉。

無效：在約 600 µm 的 SRAM address net 中間插 repeater（−30 變 −126 ps 或更差）；placement 前用 padding 預留空間（CTS 與 route opt 後大半被吃掉）；一次套用 7～8 顆（單顆有改善的放在一起會互相拖累）。

SRAM 輸出直接進最快的 flop、線又短時，資料端沒有東西可改，只能調 capture clock，見 [innovus postroute skew eco loop](innovus-postroute-skew-eco-loop.md)。

## 用模擬的第一個錯決定修誰

- 驗收若看申報週期的 SDF 模擬，不要用「STA ≥ 0」當作跑模擬的前置門檻：一版 WNS −15 ps 全過，另一版 −7 ps 卻失敗，差別在 pattern 有沒有走到那些路徑。規定 STA 也要 ≥ 0 時不適用。
- 走得到的路徑，STA 剛好 0.000 也會在模擬差 1～2 ps。要修的端點拉到 +3 ps 以上。
- 每個 pattern 只修時間最早的那個違例，後面一串常是錯值往下游傳。修好會露出下一條，要逐次重跑。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus last picoseconds skew and load eco」。

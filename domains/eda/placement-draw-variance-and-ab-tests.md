---
title: "Innovus 佈局 A/B：改 2 ps 就能讓 WNS 動 0.09 ns，要先量雜訊、配對多次、比佈線後"
scope: domains/eda
status: active
updated: 2027-01-01
tags: [innovus, placement, floorplan, macro-placement, ab-test, noise, WNS, TNS, post-route, timing-closure]
---

用於比較 RTL 時序修改、floorplan 或流程設定。數字來自約 5 萬 instance、時序很緊的設計。

## 變異有多大

- 同一份 netlist、同一流程，只換密度等擾動設定：post-route reg-to-reg WNS 由 −30 到 −138 ps；同一 floorplan 抽 11 次為 −40 到 −183。只改一個擺放參數，不過的端點就從 40 變 86。
- 上下 row 比例 52/46 單次看起來優於 50/48；三組配對重做後平均反而較差。
- 有一組「對照」與實驗組的 placement 完全相同，比的是同一個東西。先比 placement 的 hash。

## 前期的 slack 不能預測結果

- 各階段與 post-route 的 slack 相關，全部端點是 0.80（place）到 0.97（route），看起來很高；只看最差的 621 個端點只有 0.12–0.25。不要用繞線前的 slack 排名關鍵路徑。
- 合成 slack 也不行：一個合成餘裕 +89.7 ps 的版本，四個密度中輸了三個，贏它的只有 +27.8 ps。
- 早期淘汰看 CTS 後 TNS（與佈線後結果相關 0.756），不看 WNS（0.552）。這只是傾向，有一次 CTS 後 TNS 變好，佈線後反而差 3 ns。

## RTL 沒改的區段也會變

- RTL 沒改的區段重新合成後也會映射成不同邏輯。找原因時按「來源暫存器群 → 目的暫存器群」分組；retiming 後 instance 名稱對不起來。

## 選 RTL 候選時，合成看不出佈局會壞

- 兩個 RTL 只差一段把「下一次讀取」提早算進寫入判斷的邏輯，合成的面積與 slack 差不多；擺放後不過的端點卻是 208–442（四次）對 9 與 82（兩份網表）。拍數較少的候選定案前，先各跑幾次擺放。
- 9 對 82 也說明單一份網表的好結果有運氣成分：RTL 至少用兩份網表比，最後固定用收得好的那份。

## 比較方法

- 同一流程、同一組 seed 或密度配對，至少三組，看分布。兩邊都比剛繞完、未做 ECO 的結果。
- 合併多個改法後再比一次；各自有效的合起來未必有效。別人回報的改善也先配對重現。
- 流程假說拿同一份已存的 placement 只改那一個設定驗證。曾把 TNS 變差歸因於佈線前暫時收緊 setup，寫得很肯定，關掉後反而更差。

## 何時停止逐條修

- post-route ECO 的門檻要量。六次裡最差端點只改善 0–7 ps，多半只改善 TNS；離目標超過十幾 ps 就換一次抽樣或改設計。手挑 ECO 一輪少於 0.1 ns TNS 就停。
- 多次抽樣都卡在同一範圍，失敗又分散在數百個端點、十幾個路徑群：這個週期對這份 RTL 太緊，再抽或逐條修都沒用。
- 少數能移動整個分布的手段是加標準元件列：die 約 +0.6%，TNS 在兩個密度分別好了 5.8 與 11.7 ns。先算面積值不值得。

# 比較 macro 排列前先量雜訊

適用：130 nm、標準元件約 1M µm² 加數十顆 SRAM、週期約 1.6 ns、row 密度約 90%。數值只對這類設計有參考性，方法通用。

症狀：換一種 macro 排列，CTS 前的 reg-to-reg WNS 從 −0.130 變 −0.101 ns，TNS 減半，看起來有效；繞線後反而較差。

## 怎麼量雜訊

- 同一 netlist、floorplan、腳本，只把一個最佳化週期參數改約 2 ps，再跑到 CTS 前。
- 先確認 placement 真的不同（比 overflow 或 cell 座標指紋）。設定改了但 placement 相同，不算第二個樣本。
- 實測同一排列兩次之間：WNS 差 0.047 與 0.087 ns，TNS 由 −13 變 −31 ns，標準元件面積差最多約 1%。
- 單次 WNS 差小於約 0.09 ns 不下結論。只有遠超過散布的才淘汰（例如 TNS 是其餘最差者的七倍）。
- 想要好結果，把最終 netlist 重跑兩三次挑最好的，比調 macro 順序划算。

## 動 macro 排列前先讀最差路徑

- 若最差路徑是 SRAM 輸出直接進 flop、wire delay 為 0，任何 macro 排列都救不了：access time 加 setup 已超過週期。能動的是 capture clock、setup 較短的 flop 或週期。
- 比較 CTS 前與真實 clock tree 後的 TNS。實例從 −0.6 掉到 −149 ns（修復前），時間該花在 clock tree，不是 macro 順序。

## 「開啟」某選項前先看預設值

pre-CTS 最佳化的 area recovery 原值是 `default`，不是關閉；log 裡已有多輪 area reclaim。強制開啟後，netlist 除檔頭外逐字相同。做這種對照時只在 placement 之後切換選項，並先確認兩臂的 placement 相同。

相關：[innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)（去重與淘汰）、[innovus route drc loop spread](innovus-route-drc-loop-spread.md)（繞線後的擺動）、[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[dc area vs placed area](dc-area-vs-placed-area.md)

私人細節：用 `qmd.sh --private` 搜尋「placement draw variance and ab tests」。

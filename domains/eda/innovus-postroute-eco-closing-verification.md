---
title: "Innovus ECO 收斂後的驗收：PrimeTime 與 SDF 差幾 ps、空 wrapper 讓 LVS 不匹配、功能性 ECO"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
---

# Innovus ECO 收斂後的驗收

## 數字差幾 ps

- 刪掉再補 filler、重抽 RC 會改變 delay。最後判定用實際打包的網表與 SDF。
- 接近 0 的端點，Innovus 與 PrimeTime（讀匯出的 SDF）最多差約 21 ps，兩個方向都有。兩套都要 0 條。
- SDF 只有 3 位小數，進位可吃掉幾 ps，也會讓餘裕剛好是 0。改寫 6 位小數可分辨真假，驗收仍看交付的那份。
- setup 與 post-sim 可以不一致。規則要求 setup ≥ 0 時，post-sim 乾淨不能代替。−0.001 ns 的版本在 1 ps 精度的 post-sim 仍有違規。

## LVS

- LVS 大量不匹配而網表留著空的 clock-gate wrapper：先 `deleteEmptyModule` 再匯出。

## 功能性 ECO

- 佈局已收斂又遇到小幅 RTL 修改時，先考慮在最終 DB 用 ECO 加同一個邏輯差異。重新合成等於重抽 placement。
- 等價檢查的參考網表用「舊合成網表加完全相同的邏輯修改」，Formality 必須 0 fail。RTL 對 retimed 網表本來就會 fail，只能比修改前後的 failing 清單。在共用節點加閘會連帶改到不該改的路徑，這個檢查抓得到。

## 工具當掉

full delay calculation 多執行緒以 ILL／SEGV 結束時，timing 改 1 thread，繞線維持多執行緒（單一主機的經驗）。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus si aware signoff](innovus-si-aware-signoff.md)、[innovus postroute rc coverage drc blind spots](innovus-postroute-rc-coverage-drc-blind-spots.md)、[gate level sdf sim debug](gate-level-sdf-sim-debug.md)

私人細節：用 qmd.sh --private 搜尋「Innovus 功能性 ECO 等價」

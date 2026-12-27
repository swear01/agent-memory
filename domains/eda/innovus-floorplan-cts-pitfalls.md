---
title: "Innovus：floorplan、電源幾何與縮 die 的陷阱"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
---

# Innovus：floorplan、電源幾何與縮 die 的陷阱

實測版本 Innovus 20.15／25.10／25.1。

## 座標與格點

- `IMPFP-7235`／`IMPFP-7237`：placement pitch 不是 row height。用 `get_snap_grid_info -type placement` 讀 `-pitch_x`／`-pitch_y`／`-origin`，保留 core，把 die 上角對齊 grid，再用 `floorPlan -b die io core` 一次設好。
- site 寬取 `top.fPlan.rows.site.size_x`，不是 `head.sites` 的第一個。
- **整批 run 都在電源連線檢查失敗，先查取整。** `ceil($v/$pitch)*$pitch` 遇到剛好整數倍的值，商可能是 `422.00000000000006`，因而多跳一格，偏離 rail 相位，看起來像「這個尺寸不可行」。改用 `ceil($v/$pitch - 1e-6)*$pitch`，並印出實際採用的值。
- 25.1 固定 macro 用 `dbSet $inst.pStatus fixed`。

## 電源與 row

- PG 檢查報告要讀全文，摘要乾淨時仍可能有一段懸空的 VDD。
- row 的 VDD／VSS 每兩個 row 重複一次，macro 間通道也要一次改偶數個 row。相位不對時 rail 接不起來（`IMPVFC-200`），或電源 via stack 緊貼 macro pin，留下重繞清不掉的間距違規。違規全排在 macro 邊緣同一個 y 時，先查 rail 極性。
- 在 macro 之間留縫要一併切掉縫裡的 row，否則留下 VSS open。
- `sroute` 在 macro pin 旁少打一疊 via 時，可試 `-corePinTarget {ring}`。
- 垂直 stripe 落在 SRAM 邊緣會出 via DRC；窄通道沒有 stripe 則 M1 follow-pin 會斷。stripe 放在 macro 內側，每個通道中央另加一組。
- Add Ring／Add Stripe 的 spacing 不要自己猜：在同版 GUI 選好 layer、width 後按 Update，抄下數字。DRC 為 0 不代表符合要求的值。

## 縮 die

- 估 core 面積用「全部 instance 減 macro」，並檢查大於 0。查詢回 0 不會報錯，要到 placement 才以離譜的使用率停下。
- die 等於 macro 陣列外框加通道時，ring、stripe 已蓋在 macro 上，縮它們不會縮 die。
- 通道能縮多窄見 [innovus macro channel density limit](innovus-macro-channel-density-limit.md)。

## 事前處理擁擠與輸出

- 擁擠帶的 hard placement blockage 要在 `place_design` 前放好。擺完再補並 `refinePlace`，會搬動上萬顆而且上千顆無法合法化；partial blockage 對 `refinePlace -eco` 沒作用。
- 加了 blockage 結果卻完全相同：從 DB 讀回 blockage 數與區內 cell 數，設定可能沒寫進設計。
- 輸出 path 差很多、放寬週期也沒用：查 output flop 離 pin 多遠。place 前用 region 限在 pin 旁，或規格允許時把 pin 移到較近的邊，並先換強驅動的輸出 flop。pin 換邊的效果看網表，兩種都要跑。
- 共用 enable 的多顆 SRAM 橫跨很多欄時，enable 端點較易違例（單一設計的統計）。分組時先縮短水平跨幅。

## GUI 截圖

缺 64-bit `libXp.so.6`（裝 i386 套件無效）時，用 `xvfb-run -a innovus -files <tcl>` 搭配 `gui_dump_picture`。

相關：[innovus floorplan cts pitfalls cts](innovus-floorplan-cts-pitfalls-cts.md)、[innovus floorplan cts pitfalls routing](innovus-floorplan-cts-pitfalls-routing.md)、[innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)、[innovus high density collapse](innovus-high-density-collapse.md)

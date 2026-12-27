---
title: "Innovus placement 抽樣：去重、雜訊大小與公平比較"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
---

# Innovus placement 抽樣：去重、雜訊大小與公平比較

## 確認真的是新樣本

- 換 density 可能得到逐位相同的結果。去重要比 place 後的 `dbGet top.insts`（name、master、座標、orient），不能比存檔。
- `*.place.gz` 是帶建立時間的專有格式，`gzip -dc` 解不開，同一佈局重存 SHA 也會變，不能拿來比。
- 同設定重跑、換主機或執行緒數，通常逐位相同（曾有一台主機例外，成因未查明）。只在 CTS 生效的設定不會改變 placement。
- 要新樣本就改 density（微調如 .865 → .8655 即可）或 row 的上下分配。改網表即使只差一顆 FF 也會重抽。
- 每份佈局開新的 process；同一 process 接著跑第二份，結果和全新執行不同。

## 雜訊有多大

- 高密度設計只換 placement，繞線後 reg2reg WNS 可差 30–100 ps。同一 placement 只換最佳化參數約 10 ps。
- 比較參數時用同一份 placement、只差那一個參數。對照組也要從同一個 DB 接著跑：從存檔接續和一次跑到底可差數十 ps。
- 取多個 seed 的最佳值，前 4 個有收穫，第 5 個以後每多一個幾乎沒有（一個設計近 200 份紀錄）。

## 什麼時候可以淘汰

- 高密度時，繞線前指標（post-CTS WNS、端點數、壅塞）只能淘汰最差的。繞線並做完第一輪 post-route 最佳化後才排序；有例子是繞線前最差的，最後最好。
- 看違例端點數，不只看 WNS：第一輪後仍有上百個端點的，手修多半停住；數十個的才值得 ECO。

## 面積與週期

- APR 目標週期不是越緊越好。面積計入成績時，用兩三個目標週期各跑一次，都在同一個實際週期量 slack 再比：較鬆的目標曾少約 3% 標準元件面積而仍收斂（單一設計）。密度高到收不起來時，做法相反，見 [innovus overdrive and si mode](innovus-overdrive-and-si-mode.md)。
- 縮短週期前，先把已收斂的 DB 換成較短週期重算，可能原封不動就過。不要從別的週期外推，crosstalk 會隨週期改變。

相關：[placement draw variance and ab tests](placement-draw-variance-and-ab-tests.md)、[innovus floorplan cts pitfalls](innovus-floorplan-cts-pitfalls.md)、[innovus high density timing dead ends](innovus-high-density-timing-dead-ends.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)

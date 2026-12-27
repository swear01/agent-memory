---
title: "Innovus post-route 收最後幾十 ps setup：ECO 順序"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
---

Post-route setup 只差幾十 ps 時，先選 placement，再做少量手挑的 ECO。

## 先決定在哪個 DB 上做

- 進度變成每輪 1–2 ps 時就同時開新的 placement。一份 118 個違例的佈局做了二十多輪仍剩 54 個；換 seed 後 37 個的，六輪就剩 1 個。
- 新佈局分數很差時，先看違例是不是全來自自動後處理（補 inverter、插 input buffer）。這類必做的整理要排在 closing 之前；收乾淨後才插 input buffer 曾讓 reg2reg 掉 0.35 ns。

## `optDesign -postRoute`

- 有空位時（約 90% 以下）前一兩輪有效：先 setup，再 hold，再只改尺寸。之後同一個 DB 反覆跑會越來越差。
- 某輪變差時先比前後網表。曾是工具刪掉關鍵路徑的 buffer 並縮小幾顆 flop，從前一個存檔鎖住那些 cell 再跑就幾乎收斂。
- 每輪都變差也可能是 SI 設定和 signoff 不同，見 [innovus overdrive and si mode](innovus-overdrive-and-si-mode.md)。

## 手挑 ECO

- 候選只依「被幾條違規路徑共用」排序，會漏掉只在最差路徑上的 cell，TNS 變好而 WNS 不動。替最差路徑保留名額。同一匯流排的同型路徑要成組處理。
- 換成 clk→Q 較快的 flop 有效，但 miss 可能移到 D pin。先看它進出的所有路徑（rise 與 fall）和它對 leaf clock net 的負載；一次換一大批曾讓鄰居時脈晚 22 ps。D 端不夠時，改為同 family 提升一級 drive，並放大 D 側的高 fanout driver。
- CTS 用 useful skew 收好後，不要放大時脈上的 gate。
- 輸出 path 差幾 ps：先看 output driver 離 pin 多遠，移近或 upsize 比改前級有效；再查同匯流排有沒有漏換的弱 flop。卡在輸出 flop 的 clock 太晚時，改調 clock（[innovus postroute skew eco loop](innovus-postroute-skew-eco-loop.md)）。
- 只剩十幾 ps：[innovus last picoseconds skew and load eco](innovus-last-picoseconds-skew-and-load-eco.md)。

## 繞線後才掉的 setup

先量再推論是不是 crosstalk：同一 DB 切換 `setDelayCalMode -SIAware true/false` 各報一次。有的設計平均只差 2 ps，加寬間距不值得；有的則違例九成以上來自串音（[innovus si aware signoff](innovus-si-aware-signoff.md)）。繞線前先修長線的 slew，曾讓繞完的違例端點約減半。

合法化見 [innovus eco legalization traps](innovus-eco-legalization-traps.md)，判定保留與否見 [innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)，交付前見 [innovus postroute eco closing verification](innovus-postroute-eco-closing-verification.md)。

相關：[innovus restored db constraints](innovus-restored-db-constraints.md)、[innovus route drc loop spread](innovus-route-drc-loop-spread.md)、[innovus def net replace and checkpoint](innovus-def-net-replace-and-checkpoint.md)、[innovus postroute rc coverage](innovus-postroute-rc-coverage.md)、[innovus postroute rc coverage drc blind spots](innovus-postroute-rc-coverage-drc-blind-spots.md)、[innovus physical check points](innovus-physical-check-points.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus library cell examples」。

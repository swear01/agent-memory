---
title: "用 Tempus 做 signoff ECO 再回 Innovus：legalize、filler 與適用範圍"
scope: domains/eda
tool: tempus
status: active
updated: 2026-12-28
tags: [tempus, opt_signoff, legal_only, refinePlace, filler, checkPlace, ecoChangeCell]
---

實測 Tempus 25.11（`-tso`、`opt_signoff`）與 Innovus 25.10。Tempus 找出修改，用 `ecoChangeCell`／`ecoAddRepeater`／`ecoDeleteRepeater` 套回 Innovus，接 `refinePlace` 與 `ecoRoute`。

- **在主機上啟動失敗、缺函式庫。** 放進 Rocky 容器就能跑。
- **先對時序。** 兩邊都設 SI-off 時，reg2reg 只差 1–2 ps，可以用 Tempus 的結果挑 ECO。
- **允許移動 cell 會拖累鄰居。** `legal_only=false` 的換尺寸在 legalize 時推動約 100 顆 cell，最遠 52 µm，附近路徑因此變差。第一輪允許移動，第二輪再用 `legal_only=true` 補修。
- **DB 已有 filler 時會重疊。** legalize 後有 106 處和 filler 重疊，Innovus 的 DRC 沒報，重疊狀態下量到的時序也不能用。套用前先移除 filler，完成後再補回；每次套用後都跑 `checkPlace`。
- **效果大小。** 差 8 ps 的 DB 換 10 顆 cell 就過。面積回收在時序仍過的條件下省 5.3% std cell，目標再緊就失敗。
- **修不了的情況。** launch flop 的 clock 比 capture flop 晚約 170 ps 時，兩輪都收不起來，要改 clock 或 floorplan。

相關：[innovus postroute rc coverage drc blind spots](innovus-postroute-rc-coverage-drc-blind-spots.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)

---
title: "Innovus 只重繞指定 net 時，手工 SRAM 接點可能被改動"
scope: domains/eda
status: active
created: 2026-12-22
updated: 2026-12-22
tool: innovus
tags: [innovus, nanoroute, selected-net, SRAM, GDS]
---

在已有手工跨層接點的 routed DB 上，若只想重繞指定 net，`setNanoRouteMode -route_selected_net_only true` 加上 `ecoRoute -target -modifyOnlyLayers 1:4`，router 實際 selected 的 net 可能多於指定數量。例：在 Innovus 25.10-p002_1 上指定 5 條 nets，日誌實際為 13 條 selected。

- 需要保護既有手工修線時，把 router 的 scope 輸出當成診斷資訊，不要當成結果。
- 驗收要做：fresh-restore 後的全網 DEF ROUTED delta、窗外 GDS XOR，以及原名 ICV 的全部 raw endpoint partitions（包含同一 macro pin 的分層接點）。
- 實測中，3 條窗外 SRAM 網的 M2/M4 landing stub 消失，7 個 layer-specific 端點脫離原本的根。這是 fresh GDS 確認的結果。
- 用離線 pin-access 證明時，要把鄰近 via instance 內的 metal 與 cut 一起展開。

證據：[SCE-61 實測](https://github.com/swear01/cvsd-final-sce/blob/d5755adc98b60a6f05628100f552a8111ff6604a/exp/area/safe-fp/sce61-cone-fold.md)

相關：[[innovus-postroute-eco-closing]]

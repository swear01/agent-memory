---
title: "Innovus route-DRC 修復迴圈不單調收斂，且 run-to-run 差異大"
scope: domains/eda
status: active
created: 2026-12-22
updated: 2026-12-28
tool: innovus
tags: [innovus, ecoRoute, DRC, checkpoint, saveDesign]
---

Post-route 的 timing-gated DRC 修復迴圈（`ecoRoute -fix_drc` 加 postRoute opt）不會單調收斂。後面幾輪常以 −0.2 到 −0.4 ns 的 setup 換取 DRC 下降。

- `ecoRoute -fix_drc` 不看時序，曾從 −0.013 變成 −0.198 ns，所以最後一次 `optDesign` 印的表不能用來排名；用 DRC 修補與 filler 之後重跑的 `timeDesign -postRoute`（setup 與 hold）。
- 拖很久的 run 多半是 DRC 修不掉、一直重繞。限制 detail route 輪數（例如 40），讓失敗的設定早點結束。
- 排序 loop 時，先看是否 closed，再看 hold ≥ 0，最後以 WNS 減 5 ps 乘 DRC marker 數。「DRC 0 優先」曾選到 −0.295 的 loop，而非 −0.071 且 2 個 DRC 的 loop。
- 邊際 period 下，同一流程的 run-to-run 擺動可達 0.1–0.3 ns，單次的好結果常不再現。判斷一個改善手段要跑多份，見 [innovus floorplan cts pitfalls sampling](innovus-floorplan-cts-pitfalls-sampling.md)。
- 局部 M2/M3 short hotspot 會隨任何 placement 擾動移動。M6 stripe 起點位移 30 µm 讓 DRC marker 從 114 降到 10，但同時加上 `place_global_cong_effort high` 反而是 45。stripe offset、congestion effort 與局部 blockage 都屬於 seed 式擾動，不能當成可相加的修正。
- SRAM macro 旁的單顆 cell upsizing ECO 會使 `refinePlace -eco` legalization 失敗（IMPSP-2021）。刪除並以 ECO 重繞 marker net 可清掉 DRC，但約增加 60 ps。計畫做 post-route ECO 時，應在 macro 附近預留 whitespace。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)

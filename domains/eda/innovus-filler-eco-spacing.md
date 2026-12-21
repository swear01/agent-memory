---
title: "Innovus filler 或 ECO 搬移後的 M1 間距與 SHORT 預檢"
scope: domains/eda
status: active
created: 2026-12-22
updated: 2026-12-22
tool: innovus
tags: [innovus, filler, GDS, LEF, M1, SHORT, IMPVFC-94]
---

選 filler 位置時，對新元件的全高、完整 M1 的真 GDS，以及原 LEF PG pin，都要驗間距，包含同邊零面積接觸。

- 例：CLKINVX4 的 VDD LEF 右邊正好碰到原信號 VIA12 M1 左邊。連通與正面積交集檢查都沒有發現，但 fresh Innovus 報 Metal Short。
- 換位時，背景窗要涵蓋完整 cell 與周邊間距，不可只掃 A/Y 落孔高度。
- 比較 DEF/GDS 的精確差分時，要把 top PATH 與 stock via SREF 內的 enclosure 合併。只驗 PATH 會誤報增減。
- filler ECO 預檢時，要展開新元件原 LEF 各層的 OBS 與 signal pin 間距，並對照原 DEF 線段與 via enclosure。原 LEF OBS 與既有網的 M1 有正面積重疊時，fresh native 仍會報 SHORT，即使實際 GDS 的 M1 沒有碰到（例：TIELO）。
- 搬移前要辨識從舊網移交的導體類型。已移除 via 的多餘 enclosure 不要改寫成兩段普通 PATH，否則會形成未被消費的尾線。
- 用 IMPVFC-94 座標反查實際 PATH 與 cuts，只裁掉未被消費的區段，再逐端點核對原接觸，並檢查全片 GDS scope。

相關：[[innovus-postroute-eco-closing]]

---
title: "Innovus post-route：DRC 0 看不到的違規、filler 與 ECO 的 M1 SHORT，以及 PG 浮接"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
tags: [innovus, verify_drc, filler, GDS, LEF, M1, SHORT, IMPVFC-94, antenna, PG]
---

## DRC 盲點

- **兩顆 FIXED cell 重疊時 DRC 不報。** GDS DRC 報 M1 違規，LVS 報 VDD／VSS short。腳本若會產生 FIXED 的 clock cell，之後跑 `checkPlace`。修法是解除 fixed 後重新 legalize。
- **某些 cell 緊貼會違反 M1 間距**，Innovus 報 0，GDS DRC 每次報幾個，換佈局也會再出現。重擺點名的那幾顆或換成大一級的同功能 cell，再做只修 DRC 的 finish。每次 finish 後固定跑一次 GDS DRC。
- 修 M1 spacing 前先查 marker 兩側在 DB 裡各是什麼。報告點名的 net 在那一側可能沒有圖形，重繞它沒用；加暫時的 M1 blockage、重繞另一條 net 才清掉。
- **macro 側邊電源 strap 上反覆出現 M4 short**：擁擠時 router 把 via 疊在 strap 上。拉開 macro 沒有用；只在 strap 上方對上下兩層 cut 加 route blockage 就消失。
- 同網 bridge 加上 via enclosure 後的金屬聯集可能有 notch 或 min-area 違規，只查異網 spacing 抓不到。
- 移 via 避開 LEF OBS 的重疊區後，cut 到 OBS 的間距仍可能違規；零交集不等於合法。寬金屬旁另有較大的 spacing 規則，不能只用最小間距估。
- 新 via 接 pin 時，下層整個 pad 要落在 LEF pin 與實際 GDS pin 的交集內。pad 從窄 pin 兩側露出時，換另一個方向的 via。
- 加 cut blockage 要用科技檔裡的 cut 層名，記錄與查驗也不能只靠上層金屬名稱。
- 要求全片 `verifyConnectivity -type all` 為零時，先在未修改的基底跑一次，分清繼承的 dangling（`IMPVFC-94`）。signoff LVS 乾淨仍可能有這類訊息。

## PG

- 移除 macro 後，原本靠它的 PG strip 串接的局部供電可能浮接。剩下的 macro 都通不代表 PG 完整，要找沒有保留端點的支路。

## Filler 或 ECO 搬移前的間距預檢

選 filler 位置時，對新元件的全高、完整 M1 的真 GDS，以及原 LEF PG pin，都要驗間距，包含同邊零面積接觸。

- 例：新 filler 的電源 pin 在 LEF 裡，邊緣正好碰到既有訊號 via 的 M1 enclosure。連通與正面積交集檢查都沒有發現，但 fresh Innovus 報 Metal Short。
- 比較 DEF/GDS 的精確差分時，要把 top PATH 與 stock via SREF 內的 enclosure 合併。只驗 PATH 會誤報增減。
- filler ECO 預檢時，要展開新元件原 LEF 各層的 OBS 與 signal pin 間距，並對照原 DEF 線段與 via enclosure。原 LEF OBS 與既有網的 M1 有正面積重疊時，fresh native 仍會報 SHORT，即使實際 GDS 的 M1 沒有碰到。
- 搬移前要辨識從舊網移交的導體類型。已移除 via 的多餘 enclosure 不要改寫成兩段普通 PATH，否則會形成未被消費的尾線。
- 用 IMPVFC-94 座標反查實際 PATH 與 cuts，只裁掉未被消費的區段，再逐端點核對原接觸，並檢查全片 GDS scope。

相關：[innovus postroute rc coverage](innovus-postroute-rc-coverage.md)、[macro pin feedthrough open](macro-pin-feedthrough-open.md)、[innovus postroute eco closing verification](innovus-postroute-eco-closing-verification.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus library cell examples」。

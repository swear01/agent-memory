---
title: "Innovus ECO 合法化：refinePlace -eco 搬動沒改過的 cell、重疊卻檢查乾淨、IMPSP-2020"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
tags: [innovus, ECO, refinePlace, ecoRoute, checkPlace, IMPSP-2020, IMPSP-2021, useful skew, ecoAddRepeater]
---

「checkPlace 的解析」以下各節：Innovus 25.1，density 約 90%。

## 症狀與原因

- 只換幾顆 cell，WNS 由 −0.096 掉到 −0.509 ns；每輪都退到同一個數字，跟換了哪些 cell 無關，最差路徑上也沒有被改過的 cell。
- 高密度 DB 上什麼都不改、只跑 `refinePlace -eco`，也會搬動數百顆 cell。搬完當下時序不變，到 `ecoRoute` 照新位置重繞才變差，所以容易怪錯步驟。鎖 clock cell 沒有用。

## 做法

1. 跑 `refinePlace -eco` 前，把這輪沒改的 placed cell 暫設成 fixed，跑完只還原自己改過的。印出實際移動顆數。同一輪改成只動 1 顆後，−0.509 變成 −0.114。插 clock buffer 的 ECO 也一樣。
2. 有重疊時（`IMPSP-2020`，DRC／connectivity 抓不到，只有 `checkPlace` 看得到），只放寬周圍一小圈再合法化，逐步加大，並設位移上限。放寬後仍可能把鄰居推開數十 µm，這種輪次退回。局部 row 已滿時，放寬到 12 µm 也救不回來。

## 其他

- 約 97% 密度下整批換 cell，合法化把鄰居推開最多 200 µm，每輪更差。
- cell 一直無法合法擺放時，查它是否受 region／fence 限制。這時換尺寸沒有用。
- 收尾不需要搬 cell 時，可略過 refinePlace，用 `editTrim` → `ecoRoute` → `ecoRoute -fix_drc`。
- `place_detail_check_route true` 會造成數萬顆的大量搬移，不要和 blockage 一起試。
- 放大 cell 後冒出十幾個 DRC，多半是新 pin 撞到沒重繞的 M1，1～3 輪 DRC 修復通常可清掉。

## checkPlace 的解析

- `checkPlace` 除了重疊，還會報 Region/Fence 違規；`verify_drc`、`verifyConnectivity`、antenna 都是 0 時一樣看不到。
- 解析 checkPlace 要逐段計數（Overlap、Region/Fence、Out of Core）。只抓 overlap 的 parser 漏掉了 fence。固定的 macro 可能本來就在 core 外，先記基準值。
- flop 放大後一直 `IMPSP-2020`：查它是否屬於已塞滿的 region group。把它移出 group 再 legalize。

## 合法化的兩難

- 只放開被改的 cell、其餘固定：放大的 cell 沒有空位，重疊留在原地。`refinePlace -eco` 只找現成空位，加大最大位移或放開周圍都沒有移動任何 cell。
- 一般 `refinePlace` 會讓鄰居讓位，能放進去，但可能把無關的關鍵 cell 推走數十 µm：同樣做法一次收到 0.000，另一次掉到 −0.298。
- 所以一次只放大一兩顆，合法化後重量時序，並記錄最大位移。density 91% 以上時成組放大會大幅變差。
- 把 output buffer 搬到 pin 旁，被擠走的 cell 會弄壞別的 path。改讓輸出 flop 的 clock 從上一層、同極性的節點接出（提早到達）才收掉。

## Useful skew 用小 clock buffer

- 在失敗的 capture flop 的 CK 前插一顆小 buffer。只挑「它當 launch 時 slack 夠大、D 端 hold 也夠」的 flop：門檻 0.25 ns 有效，0.05–0.08 會讓它自己發出的 path 變成新的最差。
- 大 buffer 反而更差。逐顆試；曾有一顆拖累共用時鐘的鄰居，拿掉它就變好。
- clock buffer 若是 dont_use，`ecoAddRepeater` 會一顆都不插，結果看起來像「沒有改善」。插入前暫時解除，並核對實際插入數。

## 判斷改善的規則

- 單顆換 cell 後重新繞線，WNS 自然起伏約 ±3 ps，有時更大。小於 5–10 ps 的改善不算。
- WNS 只印到 ps，−0.000 和 0.000 看起來一樣，曾因此丟掉已收斂的版本。保留條件要加「違規端點數變少或變 0」。
- 剩下的違規若起點 flop 已是最大尺寸，換尺寸和 skew 都到頭了，要改邏輯或換 netlist。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus high density collapse](innovus-high-density-collapse.md)、[innovus eco script rollback traps](innovus-eco-script-rollback-traps.md)

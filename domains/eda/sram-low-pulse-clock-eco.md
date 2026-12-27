---
title: "SRAM CLK 低脈寬不足的繞線後 ECO：換主幹反相器、分批換時鐘支路、量測陷阱"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [sram, min-pulse-width, cts, eco, innovus, inverter]
---

症狀：縮短時脈週期後，全片 setup／hold 都過，但 SRAM CLK 的 minimum low pulse 違例。成因的完整推導與 CTS 階段的修法見 [sram clock low pulse cts duty](sram-clock-low-pulse-cts-duty.md)。

## 成因

- clock tree 裡小顆 clock inverter 的不對稱會吃掉低脈寬，限用大顆有幫助。為縮面積精簡 clock tree，或只准用 clock inverter，都曾更糟。
- clock 型與一般型 inverter 的偏斜方向可能相反。先量每級 rise／fall 延遲，再決定換哪一級。

## 有效的做法

- **換所有 SRAM 共用的主幹級。** 原位把一顆 clock 型 inverter 換成相近驅動力的一般型（奇偶位置要對），繞線後最差低脈寬約多 50–65 ps，多個 DB 重現。
  - 若那一級也帶 flop，全部時脈一起晚約 40–60 ps，reg-to-reg 幾乎不變，output 餘裕少掉相近的量。
  - 要讓 flop 不受影響，在 CTS 前替所有 flop 插一顆保留的 clock buffer，SRAM 留在原網，繞線後只換 SRAM 私有幹線。換之前確認下游恰好是全部 SRAM；有些樹長不出這樣的 inverter，CTS 後先檢查。
- 只差十幾 ps 時，縮小末級時脈反相器（5 顆，約 +12 ps）。改父級一次能救兩顆，但會吃掉 macro 讀出路徑的 setup。
- 每個 macro 的 clock pin 前都加一對專用 inverter，約 +10 ps。只替不足的幾顆加守不住：繞線或換網表後，不足的名單就變了。用前確認規則允許。

## 效果有限或有副作用

- 一級一級換末端反相器很快飽和，奇偶級互相抵銷。
- 收緊末端 transition 目標沒有幫助。
- 單純加速分支源級可修低脈寬，卻會把最緊的 SRAM 輸入 setup 壓到零附近。同時加可控的獨立主幹負載，曾讓脈寬與 Q setup 一起轉正。
- 縮小的時脈 cell 可能和鄰近時脈線留下 M1 間距 DRC，而修 DRC 的腳本不碰時脈線。只剪掉違規處那一小段重接。

## 量測

- 用 DB 內建的約束週期量，會把低脈寬高估「(約束週期 − 實際週期)/2」。量測前把 period 設成實際值。
- 在下限附近，Innovus 的 pulse-width 報告曾把 post-sim 全過的版本標成違規。從 SDF 沿 clock path 計算的結果和 post-sim 一致，可以在模擬前先篩。
- 逐級資料用 `set_global report_timing_format {instance arc cell net slew load delay arrival required}` 取 early rise／late fall，以及資料 setup 的 late rise。幾何模型估為正的候選，原生結果曾仍約 −20 ps。
- 換完必須重繞、重抽 RC，跑完整 setup／hold 與慢快兩個 corner 的 SDF 模擬。

# 分批換時鐘支路

## 只差十幾 ps

找弱分支上的單顆 clock inverter 放大一級。一顆就讓 28 個 macro 的最短 low 多約 19 ps。依分支在樹上的位置與反相次數找，不要照抄另一份 DB 的 instance 名稱。改完重看 reg2reg，有的候選會讓別的端點掉十幾 ps。

## 差很多（一例 28 顆有 25 顆不足，最多約 120 ps）

1. 從上游時鐘節點另拉支路給 SRAM，不再掛在原本和 FF 共用的時鐘葉。多批的末級是一個輸入接固定值的 NOR。
2. 位置相鄰的 SRAM 共用一條長幹，各自有末級。
3. 原時鐘葉失去 SRAM 的負載後會變快，留在上面的 FF 會提早收到 clock。補平衡負載，或換驅動強度。
4. 每批只動一到四顆，從上一個通過的 checkpoint 接續。每批都重抽 RC，查全片 setup／hold、每顆 SRAM 的 I/O 與所有 SRAM 的脈寬。

這樣分批修到 0，全片 setup／hold 與 DRC 都通過。

## 走不通的做法

- 只放大共用主幹的 buffer：五級換型的模型補不滿最大缺口。
- 直接把 SRAM 掛到別的時鐘節點：該節點原有的負載變慢，另一顆 SRAM 的 setup 在模型中轉負。
- 逐顆看有沒有可用節點：23 顆各自都有候選，限制每個節點只接一顆後，同時只配得出 6 顆。要以整批配對判斷。
- 佈局已約 91% 滿時才替每顆 SRAM 插獨立 inverter：有些 macro 旁沒有空位，插進去的也讓 setup 變差。

## 估算會出錯的地方

- 主幹用實際繞線長度算。有三顆換成實長後，脈寬仍為負。
- 先查新支路有沒有被 RC 抽取略過（見 [innovus postroute rc coverage](innovus-postroute-rc-coverage.md)）。曾有一個「差 1.7 ps」的結果，其實三條新網都沒有寄生值。
- 新支路的長線可能耦合到先前修好的支路，舊的 SRAM 也要重查。

相關：[innovus postroute eco closing](innovus-postroute-eco-closing.md)、[innovus skew closure feasibility](innovus-skew-closure-feasibility.md)

私人細節：用 `qmd.sh --private` 搜尋「sram low pulse clock eco」。

---
title: "Innovus SI（串擾）：整條流程沒開、開啟後 setup 與 SDF 大幅變差、弱長線突然跳幾百 ps"
scope: domains/eda
tool: innovus
status: active
updated: 2027-01-01
tags: [innovus, SIAware, setSIMode, SDF, signoff, crosstalk, switching-window, routing]
---

實測版本 Innovus 25.10。

## 症狀一：時序全過，其實沒算 SI

繞線（`routeWithSiDriven false`）、postRoute opt、ECO、評分、STA 與 SDF（`SIAware false`）全都關著，數字都偏樂觀，候選佈局的名次也不能沿用。流程的 checklist 若沒有這一項就抓不到。查實際證據：

- log 與 timing report 標頭的 `Signoff Settings: SI Off`／`SI On`，每一次都看。
- 每一階段讀回 `getDelayCalMode -SIAware`：繞線後、opt、restore 後、評分、匯出 SDF。restore 後讀到 false 可能只是設定沒存進 DB，標頭才說明當時的狀態。
- 同時列出殘留的自訂 `group_path`；它會跟著 DB 留到最後。

## 症狀二：在 SI-off 的佈局上打開 SI，setup 掉幾百 ps

**真正有效：** 沿用同一份 placement 重新繞線，route（`routeWithSiDriven`）、postRoute opt、restore、評分全程開 SI。reg2reg 從約 −450 ps 回到 −56 ps，SI 增量只占最差路徑延遲的 0.23%。不必重抽 placement。

**沒用：**

- 只載入 cdB noise library：幾乎沒變或更差。
- 在該 DB 上用 SI-on 結果做資料路徑 ECO：−446 惡化到 −1153 ps。
- 逐條修受干擾的 net：最差 50 條只占 TNS 的 39%。

## 長週期 STA 匯出的 SDF 太悲觀

情境：STA 與 SDF 用較長的 APR 週期，模擬用較短的週期。預設只有 slack 差的路徑會用 timing window 重算 SI；長週期下大家都是正的，於是把最悲觀的增量寫進 SDF。

```tcl
setSIMode -setup_slack 3.0 -hold_slack 3.0   ;# 門檻大於該週期的最大 slack，讓所有路徑都重算
```

- 同一顆 cell 在 SDF 的延遲：SI 關 555 ps、SI 預設 1598 ps、調門檻後 618 ps。
- 它不改善短週期的 STA；目標週期的 WNS 完全沒變。
- 在每個會重設 mode 的步驟（route 存檔前、opt 前、restore 後、匯出前）重新明設並讀回，再重匯 SDF 比對。
- 能不能改這個門檻，先看交付規則。

## 週期會改變 SI 延遲

增量跟著分析週期的 timing window 走，同一顆 cell 在長週期 618 ps、在短週期 1044 ps。比較兩個版本要固定分析週期，報告寫明。短週期的 SI-on STA 會比「長週期 SDF 加短週期模擬」嚴格。

- 長週期產生的 SDF 不含短週期才出現的串音，**短週期模擬全過不能證明短週期 STA 會過**，兩者分開寫。由長週期換算的 slack 也看不到這項；要把時脈直接設成短週期、開 SI 再算一次，並和關 SI 對照。
- 端點數會隨 SI 迭代次數與 CPPR 改變（同一佈局 2 次迭代 25 個、10 次 18 個）。比較與引用都要附這兩個設定；計數時直接比原始值，先取到 1 ps 再比「小於 0」會漏。
- 收斂後才做的小修有效過一次：在受害長線插 15 顆 buffer、移開幾條線，25 個端點降到 4 個，最差 −0.447 到 −0.034 ns。第一輪修改有退步而不採用；每輪都要重查關 SI、hold 與 DRC，也要比對 DEF，自動修補繞線會順帶改到沒列出的鄰近線。

# 弱 buffer 推長線造成的 crosstalk 跳動

**症狀：** 週期縮 0.01 ns，最差 slack 突然多掉約 200 ps，而且只有一條路徑，下一條差很遠。或者修好一條後，另一條突然差幾百 ps。

**原因：** 一條近 0.8 mm 的線只由小 buffer 驅動。switching window 重疊後，wire delay 由十幾 ps 跳到約 300 ps。

**怎麼發現：**
- 在目標週期附近多算兩三個週期。slack 應大致隨週期線性變化，有一條跳開就查它的長線；關掉 crosstalk 計算後該路徑會恢復正常。
- PrimeTime 讀單一 SDF 時看不到隨週期改變的 crosstalk，要在開 SI 的 Innovus 看。

**沒有用的做法：**
- 繞線後才在擁擠的通道裡加強。每修好一條，跳動就移到同通道的下一條弱線；三輪之後 TNS 差了數倍，那份佈局放棄。
- 開 timing-driven 加 SI-driven 繞線：剛繞完時違規較少，修正一輪後看不出好處（只比一對）。
- 繞線前全面加 slew 限制：不過的條數變少，但最差的一條沒變好，元件面積多約 2%（只比一對）。

**該做的：**
- 繞線前先找出「長而且驅動弱」的 net 加強，那時旁邊還有空位（未驗證，紀錄裡沒有成效數字）。
- 繞線後只剩一兩條時，一次只修一條，改完重新開檔確認沒有新的跳動。

相關：[gate level sdf sim debug](gate-level-sdf-sim-debug.md)、[innovus overdrive and si mode](innovus-overdrive-and-si-mode.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)

私人細節：用 `qmd.sh --private` 搜尋「innovus si aware signoff」。

---
title: "Innovus 靠 useful skew 收 setup 或 clock-to-output：先判斷做不做得到，CCOpt 移動少數 sink 的限制"
scope: domains/eda
tool: innovus
status: active
updated: 2026-12-28
tags: [innovus, ccopt, cts, skew-group, useful-skew, insertion-delay, clock-to-output, IMPCCOPT-2441, lp]
---

情境：繞線後 reg→reg 還差約 20 ps，想用 LP／最短路徑算每顆 FF 的時脈位移，再用 ECO 或 CCOpt 實作。實測 Innovus 25.10。

## 算上界時不能漏的約束

- 只放 reg→reg 路徑的模型會得到「可行」的假結論。第一版模型說各 ±44 ps 就能收，補進不能動時脈的 SRAM 與輸出暫存器後，上界變成 −18 ps，根本無解。
- 必須當硬約束：兩端時脈都固定的路徑（任何 skew 都救不了，只能改邏輯或繞線）、自我迴圈的 FF、多顆 FF 的環、兩個 corner 的 hold、輸出埠、SRAM 輸入與 clock low 脈寬。

## 連續解通常無法實作

- 解出來是約 250 顆 FF 各移幾 ps，實際手段的步階是幾十到上百 ps（見 [innovus postroute skew eco loop](innovus-postroute-skew-eco-loop.md)），而且同一種改動換個地方方向就不同。200 個 CK 腳試插 buffer，只有 1 個落在目標 ±10 ps 內。
- 加一個 clock 分支會牽動同一條 net 上其他 sink，曾動到 131 顆不該動的，最多 29 ps。
- 較可靠的順序：先把每種合法的 clock ECO 各自繞線、量出實際位移與連帶影響，再只從量過的選項裡求解。這樣很快就能證明有沒有解。

## CCOpt 的逐 sink 絕對目標不能當精密控制

- 工具讀回全部設定，但 239 顆目標只有 18 顆落在 ±5 ps 內；只給 9 顆時是 0 顆，方向還相反；加 `-shared_sinks` 也是 0。另一次量到誤差 σ 約 21–38 ps。
- 沒給目標的 sink 被連帶推晚 72–580 ps，整體比不給目標的對照組差。
- 重建 clock tree 等於重新抽樣，原本那份好佈局的優勢不會保留。

## 有效的替代

- 時脈不動，改兩端固定路徑的邏輯：把旁支負載從 Q→BUF 移到 QN→INV、做邏輯等價的改接。逐條繞線、逐條驗證，清掉了 17 條。一次套用 29 處則弄出一條 −1.2 ns 的路徑，整批退回。
- ECO routing 可能順手改動 clock net 走線。要宣稱「時脈沒動」，除了比 pin 連接，也要比 clock 的實際走線。

## CCOpt：只想移動少數 sink，整棵樹卻跟著變

目標是讓幾顆 flop 或 SRAM 早一點或晚一點收到 clock，其餘不動。以下在約一萬個 sink 的設計（Innovus 25.10）試過，都沒有做到。

- **在大 skew group 裡給 pin 設 insertion delay offset**：CCOpt 會移動另一側來抵消，相對差沒有出現。
- **獨立（exclusive）skew group 加絕對 `target_insertion_delay`**：指定的 sink 有到位，但其餘所有 sink 晚了 125～200 ps。只把 SRAM 獨立成組、或只設相對關係，副作用相同。
- **鎖住部分 SRAM 的 clock**：若後面的修整步驟要求同一顆 inverter 驅動全部 SRAM，會直接失敗。
- **CTS 後調 leaf 驅動大小**：一個 leaf 混了 32～40 個 sink，目標只佔 1～3 個。縮小一顆 leaf 會移動幾百個無關 sink，最好只賺 2 ps。
- **只准用 clock inverter**：SRAM 的最短 low pulse 反而變差。

比較可行的是多抽幾份 placement／CTS，挑自然 skew 合適的。繞線後 skew 還會再漂 20～53 ps，要在繞線後的 DB 判定。

## 設了 `target_max_trans`，結果有變，但不是因為它

- 試了四個值，全被 `IMPCCOPT-2441` 夾到同一個數。log 裡看得到 `set_ccopt_property` 執行成功，不代表數值生效。
- 樹還是會變，但不隨設定值單調變化，只等於重抽一次 CTS；早先歸功於這個設定的改善因此作廢。
- 查法：同一份 placement 只跑 CTS，加一組對照（設成被夾後的有效值），並在 log 搜 `IMPCCOPT-2441`。
- 副產品：同設定的結果可重現，可以拿來做便宜的 CTS 重抽，不必重擺。

## 理想 skew 的下限與實作誤差

- 用 LP 解「理想 skew 下的最短週期」只是下限。實作一次的誤差標準差約 21 ps、最差 79 ps；從 CTS 到繞線後同一點還會再飄約 40 ps。把 ±誤差加進 LP 後，下限從 1.64 退到約 1.72 ns。
- 餘量只差幾 ps 時，局部做法比整棵樹重做有效：輸出 flop 的時脈從上游同相位的線分出來，用 3 顆 clock buffer 就把 17 顆輸出 flop 的路徑收正。
- 最後一次 post-route ECO 可能在關鍵路徑上多加 200 ps 的資料延遲。前後各存一個 checkpoint，比較後取較好的。
- macro 讀出路徑若 clock→Q 佔絕大部分、連線只有幾 ps，換 macro 位置幫不了週期。

## 提早輸出 flop 的時脈前，先逐位元算可行性

對每個輸出位元，固定其他延遲，算 `setup slack + output slack − 需要的餘裕`。小於 0 的位元，不管時脈怎麼移都過不了。例中 34 個輸出有 19–33 個無解，花在 CTS 上的多輪嘗試本來可以省掉。無解就改 RTL：提早一拍準備輸出資料，讓輸出 flop 前面幾乎沒有邏輯。改後合成可通過；佈局後的最終效果未驗證。

## 只看 CTS 目標會誤判

- 目標越早不等於真的越早。三種 insertion delay 目標繞線後的中位數：913→1117、700→992、500→1092 ps。500 那組在 CTS 當下達標（約 490），但工具加了更多延遲級（8→14）。一律在繞線後量。
- 同一設定換一份 RTL，結果可能相反，不能直接沿用。
- 34 顆全掛在一個時脈 buffer 上，clock slew 由 34 變 207 ps，光 clock-to-Q 就多約 46 ps。每個 buffer 最多 8 顆，並用 `pin_target_max_trans` 限制，slew 可回到 40–50 ps。`max_fanout` 不能按 skew group 設。
- 工具在 place/CTS 階段就可能把輸出 flop 縮小，到後段才鎖尺寸已經太晚。
- 鎖大尺寸加早時脈：輸出餘裕 +428 ps，reg-to-reg 卻是 −641 ps。

相關：[innovus floorplan cts pitfalls cts](innovus-floorplan-cts-pitfalls-cts.md)、[innovus postroute skew eco loop](innovus-postroute-skew-eco-loop.md)、[innovus postroute eco closing](innovus-postroute-eco-closing.md)

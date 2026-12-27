---
title: "IC Validator LVS：netlist 格式、black-box 改名與負向對照"
scope: domains/eda
status: verified
updated: 2026-12-28
---

# IC Validator LVS：netlist 格式、black-box 改名與負向對照

實測版本 IC Validator Y-2026.03。

- 版本預設的 Nettran 輸出 `$PINS` 語法，會拒絕舊 wrapper 傳的 `-sp-dollarPins`。
- 供 LVS 的 netlist 可用 `saveNetlist -phys -excludeLeafCell -exportTopPGNets`，由 library 提供 leaf 介面。只有 pin／outline 抽象的 GDS 只能驗連線與 macro 邊界，不能當元件級 LVS。
- Innovus `verifyConnectivity` 乾淨不代表沒有 PG short。
- LVS 報一條線沒接好、Innovus 連線檢查卻乾淨：先找只差大小寫的 net 名（例如 `N123` 和 `n123`）。Verilog 分大小寫，這套 LVS 不分，會當成同一條。在 Innovus 改名、整套重新輸出，再逐行比對只差這個名字。完成佈局前先掃一次。
- black-box pin 被改名成 `ICV_<n>_<pin>` 並出現 `text_open_rename`：先查是不是同一支 pin 的多層金屬在 macro 內沒接通。診斷用的 pin alias 只能當診斷，原名比較仍是 FAIL。
- black-box comparator 可能略過只接到未配對 macro port 的萃取根。要沿萃取階層展開所有接觸根，逐網核對聯集和 PG。
- comparator 列出的 net 編號不一定等於萃取 netlist 的根，用座標與 formal binding 對回去。
- 萃取可能把相鄰 macro 重包成合成階層，直接數頂層 instance 會少算。逐層展開後再核對顆數與 PG terminal。
- 標準元件 black-box 比較少一支輸出 pin（例如沒接線的互補輸出）：先用單顆原廠 leaf 做 A/B，確認只是沒引出，還是 GDS 沒有該 pin。pin 介面可能在同一 master 的所有實例間彙總，只要有一顆真的接了該 pin，整個 master 就會配對。改接線或換 master 後要重驗 setup／hold，所以在 finish 前就用網表掃出「某個 master 的所有實例都沒接同一支輸出」並停下。
- 報 DRC 乾淨時附上 runset 的 SHA，並列出原檔本來就 unselect 的規則（例如 density）。「執行的規則零違例」和「全部規則零違例」分開寫。
- 換主機重跑時，同名 container tag 可能是不同 image。核對 image ID、執行檔 SHA 與報告內的 build。
- PG 驗證要有負向對照：切斷 top label 到 PG 網的金屬（保留 label），deck 應報 `schematic port net equated to layout non-port net`。同時看 comparator 與萃取 netlist。
- `exec icv` 取代 shell 的寫法曾停在 license 啟動；讓 Bash 以子行程執行 ICV。

私人細節：用 qmd.sh --private 搜尋「ICV LVS black-box」


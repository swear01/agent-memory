---
title: "Innovus：用 DEF 匯入單網、只重繞指定 net、刪繞線與複製 checkpoint 的陷阱"
scope: domains/eda
tool: innovus
status: verified
updated: 2026-12-28
tags: [innovus, defIn, nanoroute, selected-net, globalDetailRoute, editDelete, IMPSYT-7153, IMPIMEX-7024, checkpoint]
---

適用情境：手工 ECO 只改少數 net。實測版本 Innovus 25.10。

## `defIn`

- `defIn -nets <清單> -incremental_routing` 可只匯入指定 net 的 regular route，保留其他既有路線。
- 完整替換的 `defIn -nets` 中，新 branch 若和既有線段的 centerline 重疊，匯出的 DEF 可能整段丟掉延伸部分，留下 open、dangling 與孤立 via 的 min-area。在原 via junction 切開，只寫不重疊的延伸段。匯入前沒有 spacing 錯誤不代表匯入後正確。
- DEF 同一條 `ROUTED` 的所有 `NEW` 要放在 `USE`／`WEIGHT` 之前。
- 解析 DEF `COMPONENTS` 要先按分號切完整記錄，再找 `PLACED`／`FIXED`。假設 master 後面立刻接 placement，會漏掉帶 `+ SOURCE TIMING` 的邏輯和 `+ SOURCE DIST` 的 filler。

## 比對腳本的假性失敗

- 重匯的 DEF，`BLOCKAGES` 記錄順序可能和輸入不同，內容一樣。用完整記錄的 multiset 比對，並用負例確認改座標、屬性、layer 或重數都會失敗。
- Tcl 查詢含中括號的端點名稱（`inst/Q[1]`）會回單元素 list，直接和字串比對不相等。改為比對 instance 與 terminal 的 DB 指標。自製 mock 要收錄真工具的原始輸出，否則測試全過、到真工具才失敗。檢查放在 `saveDesign` 之前時，誤判會讓整次匯入作廢。

## 刪單一 wire／via

- `dbDeleteObj` 對單一 signal wire／via 可能回 `IMPSYT-7153`。改用 `dbGet` 核對 net、layer、box，`select_obj` 後以 `editDelete -selected -type Regular -object_type Wire|Via` 刪除。
- 只選一個 fixed net 的 pWire 就執行 `editDelete -selected`，可能連同該網所有 patch 一起刪掉。改用保留物件的 DEF 以 `defIn -nets` 重建該網。
- 一條 DEF wire record 可能同時帶著要保留的終點 via；刪一個 via 後，相鄰 wire 的舊指標也可能失效。逐件刪除前重新查 DB。
- 附在 PATH 末端的 via token 不會因為刪掉 standalone via 而消失。

## `saveDesign` 與 checkpoint 複製

- 不要從 checkpoint 刪掉 `inn.cmd.gz`（歷史指令紀錄），Innovus 會報完整性錯誤。交付檔不能帶某些歷史指令時，只在打包副本移除那幾行，再於全新 process restore，確認沒有錯誤且 timing 數值相同。
- 換了 LEF 後 restore 觸發 `IMPIMEX-7024` 時，從鎖定的 DEF 用新 LEF 重新匯入，不要繞過完整性檢查。
- 驗證 checkpoint 能搬到別台主機：先把外連的 LEF、timing library、cap table、RC tech 換成包內實體檔，在新目錄用全新 process restore，再用 `report_analysis_views` 查 timing／RC 的實際載入路徑，用 restore log 查 LEF 路徑。重匯的 netlist 與 SDF 只略過日期與檔頭註解，其餘逐位元組比對。

## 合併多個已驗證的 ECO

- 每個來源的差異先扣掉它自己的原基底，確認元件與 net 的變更集合沒有交集，再重放到同一個基底。
- GDS 的導體 XOR 為零，頂層 PG 文字標籤仍可能在 restore 後換層或換位置。先用未修改的 DB 做同樣的 restore／stream 對照，再判斷差異是不是 ECO 造成的。
- 刻意留下的單端無負載導體用 `PATH` 畫會報 `IMPVFC-94`；同形狀的 `RECT` 可消除。先證明它真的單端，有負載的網不要這樣改。

# 只重繞指定 net：實際範圍會變大，bbox 也限制不住

在已有手工跨層接點的 routed DB 上，若只想重繞指定 net，`setNanoRouteMode -route_selected_net_only true` 加上 `ecoRoute -target -modifyOnlyLayers 1:4`，router 實際 selected 的 net 可能多於指定數量。例：在 Innovus 25.10-p002_1 上指定 5 條 nets，日誌實際為 13 條 selected。

- 驗收要做：fresh-restore 後的全網 DEF ROUTED delta、窗外 GDS XOR，以及原名 ICV 的全部 raw endpoint partitions（包含同一 macro pin 的分層接點）。
- 實測中，3 條窗外 macro 網的 M2/M4 landing stub 消失，7 個 layer-specific 端點脫離原本的根。這是 fresh GDS 確認的結果。
- 用離線 pin-access 證明時，要把鄰近 via instance 內的 metal 與 cut 一起展開。

## 用 bbox 限制範圍行不通的情況

- `globalDetailRoute` 的 bbox 只限制 detail route，`globalRoute` 沒有 bbox 可給。
- 只對窗內選定的 net 跑區域 detail route，沒有 global guide 的 net 會讓它中止（實例 23 條有 21 條缺 guide）。有窗外真實端點的 net，窗內也不可能繞完。
- 先離線列出每條 net 的所有端點與現有 guide，再決定窗的大小。有窗外端點的 net，放大窗，或手工給定完整路線後用 `defIn -nets` 匯入。

私人細節：用 qmd.sh --private 搜尋「Innovus defIn 合併 ECO」

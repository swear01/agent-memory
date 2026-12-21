---
title: "Magic Storage 資源、chemical 與 EMI 整合的契約"
scope: projects/magic-storage
status: active
updated: 2026-12-22
---

## Registry alias 能寫入，卻在 terminal 看不到（Other 分頁被隱藏）

歷史唯讀審查指出，registry 接受 `magic_storage:chemical`，但 `TerminalResourceView` 只把 `mekanism:chemical` 分到 Gas。前者被歸入 Other，而 Mekanism-only 環境又隱藏 Other 按鈕，於是出現「可寫入、不可見」的資源。

- 對 registry alias 與 canonical ID，從接受輸入、分類到可見分頁逐層核對同一資源的語意。
- 回歸案例須同時覆蓋兩種 ID，並確認已接受的 key 至少能在一個可用 view 中顯示；不能只測 alias 的正常路徑。
- 未驗證。這裡保留邏輯漏洞與應驗證的契約，不宣稱目前仍有缺陷或已修復。

## Chemical isValid 把目前 tank 內容當成型別合法性

保存的 review 指出 Mekanism `isValid` 錯把 tank 目前內容當成型別合法性。

- 按當次介面契約區分「型別是否可接受」與「目前指定 tank 能否插入」。
- 維持 generic 多種類插入能力，不以暫時庫存內容宣告某 chemical 永遠無效。
- 未驗證。反射 linkage 診斷是另一個原因，分開記錄。

## 消費端不存在的資源不應新增（Bottle Energy 案例）

歷史助手追蹤 Bottle Energy 後回報，只有物品轉成 `bottle_fuel` 與顯示，沒有 recipe cost consumer，於是提出移除；其他 brewing 資源則仍屬未來規劃。

- 把資源生產、儲存、顯示與消費連成可驗證的流程，避免增加只有數字而沒有用途的狀態。
- 沒有移除完成或測試結果的紀錄；也不能據此直接刪除使用者存檔，或把舊值偷偷轉成另一資源。

## 同 kind 的 Gas 共用 Brewing Stand 圖示

歷史唯讀分析指出，Gas 共用 Brewing Stand 圖示，原因是 `StorageResourceKind` 的 `Supplier<ItemStack>` 只為每個 kind 提供一個代表物，呈現介面看不到個別 chemical key。來源把這個問題與 chemical key 損壞區分開來。

- 如果同一 kind 內的資源必須呈現不同圖示，先檢查呈現介面是否收到個別 key，以及 client renderer 如何解析它。
- 只改顯示名稱可以修正文字，不能證明共用圖示已改變。名稱與圖示應分別驗證。
- 此問題與 chemical key 損壞是不同原因。client chemical sprite renderer 只是提出的方向，尚未完成修復，未驗證。

## EMI holder 不應自行加嚴 widget 座標契約

歷史只讀調查指出自訂 holder 拒絕負座標，但 EMI bridge 可合法產生負座標及非空跨界 widget；只特判 zero-size 會漏另一條路徑。

- 遵守上游 widget 契約，保留 null／bounds 檢查，以 diagram scissor 與互動 gate 控制外圍；同時核對 render、tooltip、mouse、keyboard callers。
- 只有調查與建議的 GREEN 測試，沒有 client 修復後 smoke 的紀錄；建議測試 recipe 不是已知 crash recipe ID，不可猜測。

## EMI internal bridge 的版本綁定不能越過使用者相容性要求

助手研究方案為讀 Tree internal fields 提議 client exact-version，使用者明確拒絕並要求接受後續 EMI 版本；同一來源又修正先前認為 Tree 完全忽略 handler inventory 的說法。

- 優先核對公開 API 與可維護的相容邊界，將 UI 資源顯示和 server 權威 planner／交易分開。
- 不要把當時 inspected tag 的存在當採用 exact pin 的授權，也不能直接宣稱未知未來版本必相容；來源沒有後續設計、實作或版本範圍驗證。

## Storage 模組不代管第三方工作站註冊

使用者拒絕讓 storage 模組把第三方 Furnace descriptor variants 註冊到 EMI Smelting workstation，要求先查明附屬模組與整合責任。

- 相容性缺項先調查擁有該 recipe／workstation 的模組及其整合，依公開介面確認責任。不要在 storage 模組加入原本屬於第三方的註冊來掩蓋缺項。
- 使用者已明確糾正此做法；未證明缺項一定來自少裝附屬模組或 tag，修復也未確認完成。

## 機器種類不應被速度變體拆成不同名稱

使用者更正 furnator 各變體屬同類，只是速度不同，玩家可見名稱應沿用 furnator，不能改成自行推測的 fuel 或錯誤分類。

- 先核對原模組的種類與變體關係，再決定分組與標籤；速度差異不自動等於另一種機器。
- 修補與 GUI 驗收結果都未記錄；同則訊息的版面對齊及重複資訊要求另留，不視為此筆記已涵蓋。

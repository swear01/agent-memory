---
title: "Magic Storage 網路、持久化、codegen 與冷開效能"
scope: projects/magic-storage
status: active
updated: 2026-12-22
---

## 衝突解析不能整檔選 ours 或 theirs

歷史只讀 merge-tree 指出兩個 PR 在 selected mod ID、inspectable cache 與 migration 規則衝突；同一 jar 不同 mod ID 需隔離，舊 classifier cache 的測試又必須保留 stale 版本。

- 按行為整合衝突，不能整檔選 ours／theirs。分開 current classifier 版本與故意舊版 fixture，沿 scan、validate、migration、diff 等 consumer 核對身份；migration 例外不能流入正常驗證。
- 此處僅有模擬與計畫；實際合併 head 若改變仍需重驗。

## Recovery 快照不解決常態 chunk 庫存大小

使用者問庫存是否仍存 chunk；歷史助手先說明掉落 Core 的一次性 recovery token，後來才承認常態庫存仍由 BlockEntity `saveAdditional` 寫入 chunk NBT，破壞時 `SavedData` 只另存保險快照。

- 分開追查常態保存、掉落攜帶內容及故障恢復三條資料路徑，不能用掉落物只有 token 回答 chunk 是否膨脹。
- 移出 chunk 需另外設計世界格式與遷移；未驗證。claim 早於還原例外的風險也仍保留，不能稱 token 自動保證原子恢復。

## First open 效能不能在 fixture 預熱後量測

歷史助手發現 30k 報告的 first open 在 fixture 預熱全部索引後量測，因而把預熱後 2ms 當成第一次開啟，無法覆蓋使用者冷開卡頓。

- 將冷開與 warm 操作分開，讓 first-open gate 從符合真實情境的未預熱狀態開始，記錄量測前置條件。
- 不要用預熱數字替代冷開驗收。修改 gate 後的測量結果尚未記錄。

## 網路 BFS 的上限應計算契約中的網路方塊

使用者指出大型合法網路的 BFS 把空氣也加入受限 visited 集合，導致尚未遍歷到 Core 就先耗盡 `MAX_NETWORK_BLOCKS`。

- 分清防止重訪的搜尋狀態與受業務上限計數的網路節點，對三個 traversal 保持一致契約。
- 驗證已載入網路方塊與周圍空氣很多的合法網路仍可找到 Core。
- 尚無修後的 RED/GREEN 輸出；當時只准修改單一檔案的限制不升格成通用規則。

## Java generator 不能直接使用 JVM binary class name

- Scanner 能識別 class，產生的 Java 卻無法引用。保留 JVM binary identity 和獨立 `source_class`，沿 `InnerClasses` 的完整 owner chain 正規化 Java source。合法 top-level 名稱可含 `$`；末端類名看似具名也可能有 anonymous／local／synthetic owner，整條 chain 有不可定址成員就排除。
- 修 owner 規則後仍重用舊分類。讓語意變更使 classifier cache 失效（歷史修補 2→3），用負例核對 scanner/audit、contract 對應和所有 generator shapes。
- 歷史 owner 修補回報 RED→GREEN 及全套測試；未證實 ATM10／IE 實際掃描、完整 generator migration 或發布。

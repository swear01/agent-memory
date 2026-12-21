---
title: Magic Storage 交易、輸出與權限的提交邊界
scope: projects/magic-storage
status: active
updated: 2026-12-22
---

多個步驟必須同時成功或完全回復時，依下列各段處理。

## 合成輸出放不下時，物品消失

- 使用者回報一次合成輸出超過背包容量時，物品會消失。這是要保護的資料遺失邊界，不是已證實的內部根因。
- 在消耗輸入或提交合成前核對輸出可容納性。剩餘物品必須保留、回滾，或轉入明確可恢復的位置。
- 驗證滿背包與部分容納兩種情境。
- 限於此案例及相同條件，不能覆蓋目前任務授權或最新專案規則。修復是否成功未驗證。

## Escrow 回填後，合成交易預檢通過卻在插入或回滾時失敗

- 瓶數達 Long.MAX_VALUE 時，抽取後立即回填，可能讓消耗又產出瓶子的合成交易預檢通過，實際插入與回滾卻失敗。
- 這是歷史 review finding，沒有重現或修復後的通過證據，不宣稱已確認永久物品損失。
- Escrow 測試須涵蓋最外層交易、容量飽和、提交及回滾，不能用直接抽取成功代替。回填時機由實際交易契約決定。

## listener 拋錯後，水已扣除卻拿空桶，或資源被複製

- Core ledger 修改後同步呼叫 listener，返回後才套用 held container。listener 拋錯時，水已扣除但仍拿空桶；反向則可能複製資源。重入也可能使預算 placement 過時。
- 把 core 與容器當成同一提交邊界設計，明確處理失敗及重入。測試中途例外後，只能保持原狀或完成整筆轉移。
- 不能靠聲稱 listener 不會失敗來建立原子性。
- 來源給出可重現步驟與建議的 RED 測試，但未建立那些測試，也未重跑 GameTest。既有 compile 與單元測試綠燈，不代表此路徑已修復。

## held-container transfer 在 spectator 或遠離後仍可存取 core

- 自訂 transfer packet 的 held-container 路徑只驗 menu 與 slot 身份，漏掉 spectator 與 stillValid。開啟後切到 spectator，或在 menu 尚未關閉前移遠，仍可能存取 core。
- 在真正執行 transfer 的 server 入口重查當下玩家與 menu 的有效性。既有 container ID、state ID 與 slot 檢查不能替代這項權限。
- 拒絕時，core 與游標都不得改變。
- 來源為靜態審查與測試設計，沒有修後實測。這與 listener 的原子提交問題分開處理。

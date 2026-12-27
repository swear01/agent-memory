---
title: "Minecraft 儲存類模組：物品遺失、複製與配方解析的邊界"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, storage, transaction, recipe, dupe]
---

標「審查」者來自程式審查，是要防的邊界，未重現；其餘實際遇到，並有 GameTest 覆蓋或實機確認。

## 交易與物品安全

- **數量在 `Long.MAX_VALUE` 時，回滾抽取失敗。** 抽取後立即從保留量補回，佔掉了回滾需要的空間。最外層交易結束後才補回。
- **資料包重載後，開著的介面仍能用已移除的配方吃掉材料。** 每次預覽和提交都用 recipe ID 從目前的 `RecipeManager` 重新解析並核對輸出；已移除或不同就拒絕。
- **同一種材料佔多格，8 個鐵錠被當成能做鐵磚。** 先依 ingredient 彙總需求，再模擬。
- **水已扣除卻拿到空桶，或資源被複製。** listener 在更新手持容器之前同步執行，拋錯或重入時兩邊不一致。把儲存與容器當成同一個提交邊界。（審查）
- **切到旁觀模式或走遠後仍能存取。** 自訂封包只驗 container ID、state ID 與 slot 不夠；在 server 執行轉移的入口重查 spectator 與 `stillValid`。（審查）
- **重新綁定遠端裝置，清掉其他模組的資料。** 不要整個覆寫 `CUSTOM_DATA`，用 `CustomData.update` 只改自己的 key。

## 網路

- **爆炸或指令拆掉中間的方塊後，匯流排仍能存取舊網路。** 只監聽玩家的 `BreakEvent` 不夠，程式觸發的移除也要重建網路。
- **沒有核心時，漏斗或管線每次探測都觸發大範圍 BFS。** 被動的 item capability 也要共用「找不到核心」的短期 cache。

## 配方與轉換

- **同一個配方，伺服器的材料比 EMI 少**（Extended Crafting 的 Ultimate Singularity：9 對 19）。以 tag 定義材料的 Singularity，第一次 `getIngredient()` 時若 tag 尚未綁定，會把 `Ingredient.EMPTY` 永久快取。建立配方目錄之前，先重新載入該模組的 Singularity registry。
- **有些機器不在 `RecipeManager`**，例如 Nutritional Liquifier 由 BlockEntity 即時算出轉換。不能支援時明確寫出。

私人細節：用 `qmd.sh --private` 搜尋「GameTest」。

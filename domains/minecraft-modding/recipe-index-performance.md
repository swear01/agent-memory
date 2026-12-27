---
title: "Minecraft 模組效能：大型整合包的配方索引很慢、冷開量測與 fixture 陷阱"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, recipe, ingredient, performance]
---

NeoForge 1.21.1、約 480 個模組、約 9.2 萬個配方的整合包，首次打開「可合成」頁曾凍結數秒。

- **「列出 tag 成員、逐一查庫存索引」（取代每個配方掃過整個庫存）的捷徑只適用原版 ingredient。** 自訂 ingredient 的 `getItems()` 可能只是代表物，實際 `test` 接受別的物品。只對原版 `TagValue`／`ItemValue` 走捷徑，其餘保留精確掃描，並留一個「顯示 A、實際接受 B」的測試。
- **`Ingredient.getItems()` 被重複展開。** 每個配方反序列化出自己的 ingredient 實例，同一個 tag 會展開幾千次。以內容（tag 位置、物品、component）為 key 共用展開結果，datapack 重載時清空。
- **對自訂 ingredient 呼叫 `getValues()` 會拋例外**，啟動時直接崩潰。先判斷是不是自訂 ingredient。
- **預熱做完了，玩家打開時又重建 4.5 s。** cache key 用了 `RecipeManager` 實例，預熱與實際使用拿到的實例不同。改用配方快照當 key，並在 log 印出命中或未命中。（改後的命中情況未驗證）
- **新註冊的配方類型在目錄裡看不到。** adapter 清單的快照在註冊完成前就建立並凍結。在 server 啟動與 datapack 重載時重設它。

prewarm 移到載入畫面只是換了等待的地方，載入仍多花約 13～20 s。

目錄放在伺服器的設計見 [server-owned catalog](../../tools/games/neoforge-server-owned-recipe-catalog.md)。

## 怎麼量

- **首次開啟的數字好得不合理。** fixture 先預熱了全部索引，量到的是 warm open。實例：3 萬種物品冷開約 1,030 ms，預熱後只有 2 ms。原因是開啟時才重建全部名稱與 component 的排序鍵；改成物品進入儲存時就存好、增量維護索引，冷開降到約 3～6 ms。
- 毫秒級門檻時過時不過，見 [忙碌主機上的效能門檻](../testing/latency-gates-under-host-load.md)。

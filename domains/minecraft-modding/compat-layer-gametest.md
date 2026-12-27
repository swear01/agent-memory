---
title: "對第三方模組寫相容層與 GameTest（NeoForge 1.21.1），含 Item must not be minecraft:air"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, neoforge, compat, gametest, recipe, mekanism]
---

## 載入與相依

- **`Cannot get config value before config is loaded`。** 註冊階段就讀了對方的 config。改傳 supplier。
- **編譯失敗：`class file for ... not found`，缺的是對方的 core library。** 引用了對方存放 recipe type 的常數類別，型別牽到傳遞相依。改用 ID 從 `BuiltInRegistries.RECIPE_TYPE` 查。
- **對方沒安裝時出現 `Unknown registry key`。** 可選整合的 loot table 放在主資源。可選資料要跟著可選模組一起啟用，並測「對方沒安裝」。
- **GameTest 註冊時缺少另一個模組的 class。** 對方 jar 內附的 GameTest 類別引用了沒安裝的模組。只在測試執行用的副本移除該類別，稽核雜湊仍對原始 jar 計算。
- `BuiltInRegistries.ITEM.get(id)` 查不到時回 `Items.AIR`，不會是 null。審查 bot 建議的 null 檢查沒有用，該檢查的是 AIR。

## 測試其實沒測到

- **「不支援」的測試照樣通過。** recipe 改名或解析失敗時，`supports()` 也回 false。先斷言 recipe 存在，再斷言被拒收。「有載入但不註冊任何東西」要另外斷言註冊函式確實跑過。
- **過期 recipe 的測試用了從不存在的 ID**，走不到 validator。先選真實 recipe，用 `replaceRecipes` 移除它再提交交易，確認完全沒有變動。
- **找不到對方的 recipe。** 由 mixin 產生或帶 tag 條件的 recipe，在 fixture 環境可能不存在。用一定存在的 recipe ID，或在 fixture datapack 放一份同形狀的。
- fixture 的 resource 要由 fixture 自己的 GameTest class 載入，從主模組的 class 看不到。
- 相容層什麼都沒註冊，recipe 總數仍會變：對方的 datapack recipe 一樣會進 `RecipeManager`。

## 物品狀態

- **全新的 Mekanism 罐子一開始就有 1,000 mB。** `Capabilities.CHEMICAL.getCapability(item)` 在測試中拿到共享的 handler。改用該模組自己的 per-stack `ItemCapability`。
- **`/setblock` 放有外部存檔 ID 的方塊，多出一筆空紀錄。** 方塊先建立隨機 ID 的暫時儲存，再載入指定的 NBT。換 ID 時只清除確定為空的舊紀錄，非空就拒絕替換。

各模組的實際機制見 [第三方機器](third-party-machine-facts.md)，一般 GameTest 問題見 [測試與部署](testing-and-deploy.md)。

## 列出可合成清單時 crash：`Item must not be minecraft:air`

只有裝了特定模組才發生。原因是把物品轉成資源 key 時，序列化了完整的 `DataComponentMap`；有些模組的預設 component 不能序列化，例如 `mekanism:basic_bin` 裡有空物品。改成只存相對於 prototype 的 `DataComponentPatch`（`stack.getComponentsPatch()`）。只用原版物品測不到，相容測試要掃過對方模組註冊的物品。

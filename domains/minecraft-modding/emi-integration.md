---
title: "EMI 整合：公開 API 的邊界、嵌入配方圖與 widget"
scope: domains/minecraft-modding
status: active
updated: 2026-12-28
tags: [minecraft, emi, recipe, compat, gui]
---

依 EMI 1.1.24+1.21.1 原始碼與實作所得。

## 公開 API 能做到哪裡

- Recipe Tree 會經 `EmiPlayerInventory.of(...)` 呼叫目前畫面註冊的 `EmiRecipeHandler#getInventory()`，所以能把倉庫數量餵給它。只回傳當頁可見的格子時，其他分頁的物品就看不到。
- 公開 API 拿不到目前 tree 的目標與批次，也不能在 tree 畫面加合成按鈕；`BoM`、`MaterialTree` 是內部類別。多步驟合成要由 server 自己規劃和提交，EMI 只負責顯示和選配方。

## 嵌入 EMI 的配方圖，卻一直退回自製摘要

9×9 配方上同時有三個原因，修一個看不出改善：

1. TMRV 轉來的配方用合成 ID，也沒有 backing recipe，不能靠 recipe ID 對應。改用「輸出完全相同，加上完整的輸入 multiset」找唯一的公開配方。
2. 多個材料是同一個 item、只有 data component 不同，EMI 的一般相等規則會當成多重候選而拒絕。比對完整 `ItemStack` 的 components。
3. 圖的尺寸（162×195）超過自訂的高度上限。改成等比例縮放，滑鼠與 tooltip 座標一起換算。

退回摘要時要留下原因。伺服器端的材料數若本來就比 EMI 少，比對永遠不會成功，先看 [配方解析](storage-transactions-and-recipes.md) 的 Singularity 條目。

## 其他

- **自訂 widget holder 拒絕負座標。** EMI 可以合法產生負座標和跨界的 widget。保留 null 與 bounds 檢查，用 scissor 與互動判斷限制範圍。（未驗證）
- 第三方機器缺少工作站分類時，先查擁有該 recipe 的模組和它的整合附屬模組，不要在自己的模組代為註冊。

jar 下載失敗見 [改用 Modrinth Maven](build-dependencies-and-runtime.md)。

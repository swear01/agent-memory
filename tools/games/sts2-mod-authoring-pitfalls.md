---
title: "Slay the Spire 2 寫模組的陷阱：Harmony、開局時機與文字"
scope: tools/games
status: active
updated: 2026-12-28
tags: [sts2, mod, harmony, relic, godot]
---

在 macOS、遊戲 v0.111.0（.NET 9）上得到。排查別人的模組見 [模組排查](sts2-mod-diagnosis-macos.md)，補丁做法見 [自製補丁](sts2-companion-patch-and-mod-settings.md)，實機測試與上架見 [實機測試](sts2-mod-live-test-and-workshop-upload.md)。

## Harmony

- **模組載入成功，patch 卻完全沒作用，也沒有錯誤。** `[HarmonyPatch]` 標在巢狀類別、`Postfix` 寫在外層類別時，`PatchAll` 會靜默跳過。標記和 `Prefix`／`Postfix` 方法必須在同一個類別。`Finished mod initialization` 不證明 patch 掛上；在 patch 裡寫一行 log，或開局後核對效果。
- **對 async 方法做 transpiler 會丟 `InvalidProgramException`。** 改遺物 async hook 裡的 `TurnNumber <= 1`，改跳轉指令和只改比較常數都失敗。改成新增自己的遺物，複製原版邏輯並去掉該條件。

## 開局就給「要選牌」的遺物會黑畫面

`RunManager.FinalizeStartingRelics` 執行時 `NRun` 還沒建立，選牌介面不存在。

- 第一層錯誤是 `Cannot wait for remote choice in singleplayer!`。強制 `ShouldSelectLocalCard` 回傳 true 只會換成 `NullReferenceException`（`NOverlayStack.Instance` 是 null），還會影響所有單人選牌。
- 最簡單：改在開局的 Ancient 事件裡用 `RelicCmd.Obtain` 給遺物，那時 `NRun` 已存在。會加牌的遺物排在刪牌遺物後面。
- 另一法：開局先攔下 `AfterObtained`，記住當時的牌組，等 `AfterActEntered` 再開原生選牌。候選只用記下的牌組，否則會混入後面遺物新增的詛咒。
- 把 `StartingRelics` 改成空清單會讓角色選擇頁讀 `[0]` 時出錯；角色頁預覽要保留原生遺物。

## 改文字

- 初始化時文字表還沒載入，`LocString.SubscribeToLocaleChange` 會失敗。改 patch `LoadTablesFromPath`，切換語言時也會重跑。
- 對話用 key 判斷說話者。只想換台詞就改原 key 的值；換成別人的 key，說話者名稱也會跟著變。
- 自訂遺物要補標題、描述和圖示路徑，缺了會顯示 missing。

私人細節：用 `qmd.sh --private` 搜尋「Slay the Spire 2 自製模組 決定與狀態」

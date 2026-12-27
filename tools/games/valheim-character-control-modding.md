---
title: "Valheim mod：用遊戲內部方法控制角色"
scope: tools/games
status: runtime-unverified
updated: 2026-12-28
---

# Valheim mod：用遊戲內部方法控制角色

在 Valheim 1.0.17 的 `assembly_valheim.dll` 上核對過欄位與參數名稱並編譯；角色控制的完整實測尚未完成。更新可能改變私有成員。

- **在 `Plugin.Update` 送一次控制值會被蓋掉。** `PlayerController.FixedUpdate` 每次都呼叫 `SetControls`，`TakeInput=false` 時也送零。要用 Harmony prefix 改每次 `Player.SetControls` 的參數。
- **防禦停不下來。** `ToggleBlock` 會切換 `m_blocking`，只在結束時送 `block=false` 不夠，prefix 要依目標狀態調整。蹲下也是切換狀態。
- **蓋建築。** 設 `m_placePressedTime` 再走原版 `UpdatePlacement`，才會檢查並扣材料、體力與 cooldown；直接呼叫 `TryPlacePiece`／`PlacePiece` 不會。
- 視角用 `Player.SetMouseLook`（角度增量）；傳送用 `Player.TeleportTo`；互動、快捷列、背包用 `Player.Interact`、`UseHotbarItem`、`InventoryGui.Show/Hide`。
- UI 用 Unity `EventSystem.RaycastAll`／`ExecuteEvents`，只派給遊戲 Canvas。搬物品可以「點物品，再點目的地」（`InventoryGrid.OnLeftDown` 支援），不必做拖曳。

遠端控制的 lease 與寫入失敗分類見 [mod bridge 檢查](mod-bridge-release-checks.md)。

私人細節：用 `qmd.sh --private` 搜尋「valheim character control modding」。

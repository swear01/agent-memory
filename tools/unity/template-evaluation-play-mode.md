---
title: "Unity Asteroids Workshop 編譯通過，進 Play Mode 卻 Serialized reference type mismatch；挑教學模板"
scope: tools/unity
status: active
updated: 2026-12-28
tags: [unity, unity-6, teaching, game-template]
---

## 匯入與編譯通過，Play Mode 才出錯

Unity Asteroids Workshop 的程式與序列化場景不同步（Unity 6000.6.0f1）：

- 場景保存的是 `UnityEngine.UI.Text`，`Game.cs` 卻宣告 `TMP_Text`：`Serialized reference type mismatch`。
- `PlayerPrefab` 保存的是 `engineAudioSource`，`Player.cs` 卻改名成 `thrustSounder`：`UnassignedReferenceException`。
- `Game.cs` 新增 `canvas` 欄位，場景沒有重新綁定：`UnassignedReferenceException`。

## 舊專案編譯失敗

`error CS0246: The type or namespace name 'TMPro' could not be found`（manifest 沒有列 UI 套件）：在 `Packages/manifest.json` 的 `dependencies` 加 `"com.unity.ugui": "2.0.0"`。

## 挑教學模板

- 要同時有舒服的操作、完整的核心循環、適中規模與低修改門檻。學生先讀懂現有功能，再完成一項明確改造。
- 系統完整但耦合高、引導不足的專案，較適合「讀懂並修復既有系統」的進階課。

私人細節：用 `qmd.sh --private` 搜尋「Unity 模板 手動換皮」。

---
title: Slay the Spire 2 模組：實機自動測試、macOS 截圖與工作坊上傳的陷阱
scope: tools/games
status: active
updated: 2026-12-28
tags: [sts2, mod, steam-workshop, macos, screenshot, testing]
---

相關：[寫模組的陷阱](sts2-mod-authoring-pitfalls.md) · [補丁與模組開關](sts2-companion-patch-and-mod-settings.md) · [模組排查](sts2-mod-diagnosis-macos.md)

## 確認測到的是新版

- 本機版放 `SlayTheSpire2.app/Contents/MacOS/mods/<ModId>/`。放遊戲根目錄的 `mods/` 不會載入。
- 已訂閱同一模組的工作坊版時，曾載入工作坊的舊版。看 `godot.log` 的 `Loading assembly DLL` 路徑。
- 沒反應時先查 `Skipping loading mod …, it is set to disabled in settings`。

## 自動測試

- 沒有輔助使用權限時不能模擬點擊。寫一個只供測試的模組，走 `NMainMenu.OpenSingleplayerSubmenu` → `OpenCharacterSelect` → `StartRunLobby.BeginRunLocally`。直接呼叫 `NGame.StartNewSingleplayerRun` 會缺 lobby 和預載狀態。
- 測試模組要處理原生的選牌畫面，否則流程卡住，看起來像功能沒觸發。
- **自動出牌後 context stack 還留著牌。** 只等 `CardCmd.AutoPlay` 的 Task 就強制結束回合。要等整個 `Hook.AfterAutoPrePlayPhaseEntered` 完成。這是測試程式的問題。
- **`Model was accessed before it was set`。** 太早按下事件的 Accept，先等模型載入完成。
- `SceneTree` 暫停時 `ProcessFrame` 仍會觸發。截圖期間要另外鎖住流程，等畫面渲染完再截，並逐張看圖。

## macOS 上找不到遊戲視窗

擷取程式回 `game window not found`，但遊戲有在跑：遊戲在另一個 Space 時，`optionOnScreenOnly` 會排除它，診斷時用 `.optionAll`；額外比對執行檔路徑也曾漏掉視窗。只要幾張宣傳圖時，請玩家按 F12 用 Steam 截圖更快。

## 用官方 ModUploader 上傳

- `SteamAPI_Init() failed`：Steam 沒開。manifest 的版本要高於工作坊目前的版本。
- 主圖是模組資料夾的 `image.png`；`previews/` 只是附加圖庫。uploader 會依檔名移除本機 `previews/` 沒有的遠端圖片，資料夾裡要放齊想保留的圖，每張小於 1 MB。
- 驗證：離開碼 0 之外，用 Steam API 取得遠端主圖和本機 `image.png` 比對 hash，再開頁面看附加圖。
- 多語言標題與描述見 [Workshop 多語言](steam-workshop-localized-metadata.md)。

私人細節：私人庫 `hobbies/slay-the-spire-2.md`

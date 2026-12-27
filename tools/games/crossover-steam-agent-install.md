---
title: 由 agent 在 CrossOver 安裝 Windows 版 Steam 與遊戲
scope: tools/games
status: active
updated: 2026-12-28
tags: [CrossOver, Wine, Steam, computer-use, appmanifest, macOS]
---

實例：CrossOver 26.3、macOS 27、Apple Silicon（2026-11）。

## 圖形介面為什麼走不通

- Wine 視窗在 macOS 上是名為 `SteamSetup.exe` 之類的程序，computer-use 的授權找不到這個 App，截圖會被遮掉，點擊也被擋。重複申請沒有用。CrossOver 本身可以授權和操作。
- 使用者停在全螢幕 App 的 Space 時，CrossOver 視窗叫不過來。請使用者切到一般桌面。
- 第一次開 CrossOver 會問購買或試用，沒處理前命令列安裝可能沒進度（推測）。

## 可行的順序

1. 用 CrossOver 介面選 Steam 安裝，讓它建立 bottle 並裝好相依元件。
2. 卡在 Steam 安裝精靈時，關掉精靈，在同一個 bottle 用靜默模式重跑官方安裝程式。工具在 `/Applications/CrossOver.app/Contents/SharedSupport/CrossOver/bin/`（`cxstart --bottle <名稱> …`）。
3. 第一次啟動時自我更新可能中斷，顯示需要連線才能更新。網路正常的話，關掉 Steam 再開一次就會續完。
4. 登入由使用者自己做。QR code 很快過期，使用者在線時才產生。
5. 按安裝後對話框一直不出現時：關掉 Steam，在 `steamapps/` 寫入該遊戲的 `appmanifest_<appid>.acf`，再開 Steam，它會自己排下載。

檢查：`steamapps/common/<遊戲>` 有檔案，且遊戲能從 bottle 啟動。

## 安裝後

- **Unity 遊戲左右黑邊。** 遊戲用了預設的 1024×768。關掉遊戲，把 bottle 登錄檔裡該遊戲存的寬、高改成 CrossOver 看到的螢幕大小（非 Retina 模式，例如 1470×956），再重開。
- **套用 .NET 補丁。** 跨平台的 .NET 補丁工具可以直接在 Mac 對 bottle 內的遊戲資料夾執行。工具指定 .NET 8、本機只有 .NET 9 時，讓它 roll forward。先備份原檔；Steam 驗證檔案或更新遊戲後要重套。

私人細節：私人庫 `projects/cypher/mac-crossover-setup.md`

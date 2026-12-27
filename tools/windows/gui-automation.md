---
title: Windows GUI 自動化：computer use 做不到的事、PrintWindow 全黑截圖、看圖模型拒給座標
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, gui-automation, computer-use, autohotkey, powershell, screenshots]
---

# Windows GUI 自動化

## 動手前先判斷做不做得到（Claude 的 computer use）

- **以系統管理員執行的視窗點不到**，UAC 確認視窗也一樣；驅動安裝程式屬於這類，換工具沒有用。先把工作拆開：使用者按 UAC 與安裝精靈，agent 準備檔案、核對簽章，事後用指令驗證。
- 安全模式與 BIOS 裡 agent 連不上，步驟先寫成檔案留給使用者。
- 工作列與檔案總管曾不能授權，不能靠工作列切換視窗。別的視窗一直搶焦點時，請使用者關掉它或改用指令，不要反覆重試。
- 縮到最小的視窗無法在背景截圖，要請使用者還原（放在其他視窗後面即可）。
- 使用者正在操作同一個 App 時，背景捲動會被暫停，截圖仍可用。

## 截圖與點擊

- 用 PowerShell `System.Drawing.Graphics.CopyFromScreen` 截全螢幕。**`PrintWindow` 對硬體加速（GPU）視窗抓到全黑圖**，不要依賴它。
- 注音輸入法劫持英文輸入時，網址用剪貼簿貼上；開始前先按 `{ESC}` 收掉輸入法的 candidate window。
- 簡單點擊、選單操作不需要 OpenSpeedy；它只在需要高速連續操作時才用。
- 要操作登入狀態就直接驅動那個已登入的瀏覽器本身。

## 用另一個看圖模型讀截圖

- **有些 App 的截圖會讓它拒絕提供座標**；改問「pure OCR + 純位置、不要評論」會正常回座標。
- 截圖存到 `%LOCALAPPDATA%\Temp\` 供該工具讀取。

從 SSH 擷取桌面見 [排程工作](scheduled-task-hidden-window-and-daemon.md)。

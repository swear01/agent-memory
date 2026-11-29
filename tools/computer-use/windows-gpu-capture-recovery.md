---
title: Windows 更換顯卡驅動後 Codex 畫面擷取失效
scope: tools/computer-use
status: active
updated: 2026-11-29
---

顯卡驅動剛切換，若仍能列出視窗，但截圖回報 `Direct3D11CaptureFramePool.CreateFreeThreaded`、`0x887A0005`，或點選回報 `coordinate input geometry is unavailable`，先查擷取輔助程式的啟動時間。這次重設 CUA JavaScript 工作階段後，舊輔助程序仍在執行。

確認 `codex-computer-use-swift.exe` 位於 Codex 安裝包的 Sky 目錄，且啟動時間早於驅動切換，再依當下 PID 結束該輔助程序，透過 CUA 重新取得目標視窗。以新截圖和實際選單回應驗證恢復。若元素點選仍缺少座標，可按最新截圖的位置點選。

本次在既有 DaVinci Resolve 使用「DaVinci Resolve → Check for Updates → Download」，由原廠更新器啟動下載，免填官網註冊表單。安裝後已核對 Resolve.exe 的產品版本為 21.2.0.6。

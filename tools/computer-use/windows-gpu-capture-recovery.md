---
title: Windows 更換顯卡驅動後 Codex 畫面擷取失效（0x887A0005、coordinate input geometry is unavailable）
scope: tools/computer-use
status: active
updated: 2026-12-28
---

症狀：仍能列出視窗，但截圖回報 `Direct3D11CaptureFramePool.CreateFreeThreaded`。這次重設 CUA JavaScript 工作階段後，舊的擷取輔助程序仍在執行。確認 `codex-computer-use-swift.exe` 位於 Codex 安裝包的 Sky 目錄，且啟動時間早於驅動切換，依當下 PID 只結束它，再透過 CUA 重新取得目標視窗，以新截圖和實際選單回應驗證恢復。若元素點選仍缺少座標，可按最新截圖的位置點選。

---
title: "鍵盤與截圖成功不代表滑鼠互動已驗證"
scope: "tools/computer-use"
status: active
updated: 2026-12-22
---

# 鍵盤與截圖成功不代表滑鼠互動已驗證

## 症狀

Agent 回報在 LWJGL 遊戲中，macOS 合成的 mouse-down/up 被忽略，native pipe 回報 sender unauthenticated。GUI shift-click 因此未完成。

## 規則

依互動類型分別記錄驗證結果。保留失敗操作與未完成的目視風險。不能以其他輸入或 GameTest 成功代替 GUI click 驗證。

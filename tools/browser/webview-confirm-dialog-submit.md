---
title: Webview 瀏覽器點擊送出後遇原生 confirm/alert 對話框自動取消的處理
scope: tools/browser
status: verified
updated: 2026-12-26
tags:
  - browser
  - webview
  - dialog
  - confirm
---

在 webview 瀏覽器中點擊會觸發原生 `window.confirm()` 的送出按鈕時，若未預先設定對話框行為，預設可能將 `confirm` 視窗自動取消（dismiss），導致表單看似「按了送出卻沒反應」。

- **處理方式**：
  1. 先重新整理目標頁面，確認所有前置上傳或狀態變更已在當前分頁生效（避免操作到舊狀態分頁）。
  2. 確認使用者已明確授權不可逆的送出操作後，在點擊送出前先設定對話框預設接受（例如 `setDefaultDialogAction('accept')`），再點擊送出按鈕。
  3. 記錄觸發的 `confirm` 與後續 `alert` 文字，並在頁面重導／重新整理後核對最終完成訊息與鎖定狀態。

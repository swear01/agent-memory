---
title: NTU COOL 下載器錯誤顯示與診斷保存
scope: projects/ntu-cool-video-downloader
status: active
created: 2026-12-22
updated: 2026-12-22
tags: [NTU COOL, 下載器, 錯誤報告, 診斷]
---

## 錯誤要可讀、可複製

- 反覆替換相同 textContent 會破壞使用者選取。改用狀態事件更新，保留 details 節點及沒變的文字。
- 網址輸入框用 readonly 保留選取能力，不用 disabled。
- 錯誤應傳到頁面，而非只顯示一般下載失敗。
- 複製、JSON 匯出使用固定快照。clipboard 被拒絕時，顯示可手動選取的文字框。

## 保存逐支診斷

- 保存逐支 error／errorDetails：stage、HTTP status、resource、track、segment、attempts 等。
- 從批次建立與狀態轉換即保存最新報告。避免第一支未完成便重啟時，退回舊批次。
- 診斷要去掉 URL query、使用者資訊和 fragment，不能保存簽章或憑證。

## 停止與重試

- Stop 保留成功與失敗。
- retry 只重開失敗頁取得新來源，保留 lastError 與 retryCount。
- 瀏覽器重開後不自動續傳。

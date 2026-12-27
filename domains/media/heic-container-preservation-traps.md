---
title: "照片轉 HEIC 的容器檢查：Google Photos 顯示尺寸多 1 或錯誤、動態照片與深度資料"
scope: domains/media
status: active
updated: 2026-12-28
tags: [HEIC, motion-photo, clean-aperture]
---

色彩與 metadata 見 [色彩與 metadata](heic-metadata-color-preservation-traps.md)。

## 尺寸

- **HEIC 比原圖寬高各多 1。** 比對解碼後的尺寸，不比容器尺寸。Google Photos 可能顯示補齊後的尺寸，不要當成壞檔重傳。
- **小圖在 Google Photos 顯示尺寸錯誤。** 它忽略了 HEIC 的裁切欄位。把裁切寫進 HEVC 碼流本身後，本機解碼器和 Photos 都正確。

## JPEG 附加資料

- 影像結尾後只有零值填充或約 16 bytes 尾端資料：當一般照片轉，尾端資料原樣保存。
- 手機人像的深度資料各廠牌不同，Apple 的深度介面讀不出時，改對原 JPEG 做無損縮小，不轉 HEIC。

## 動態照片

- 有 `MotionPhoto=1` 但找不到 MP4，或內嵌影片宣告的長度大於整個檔案：來源本來就缺影片，重跑轉檔無用，要另找完整來源。
- 把影片與聲音逐位元封進 HEIC 並寫好 Motion XMP（要實際讀回），測試檔在 Google 相簿仍未顯示動態播放；能否播放未驗證。播放是必要條件時，先實測一張再大量轉。

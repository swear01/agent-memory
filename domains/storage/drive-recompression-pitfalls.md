---
title: "Google Drive 原位壓縮整理與檔案格式的坑"
scope: domains/storage
status: active
updated: 2026-12-28
---

# Google Drive 原位壓縮整理與檔案格式的坑

- 用原來源壓縮，原位更新同一 Drive ID、名稱與父目錄，不對較低解析度的重壓檔上採樣。移除採可還原垃圾桶；封存要完整雲端讀回、逐檔 hash 後才清已授權來源。
- 舊父目錄已進垃圾桶時，子檔仍有獨立的 `ownedByMe`／`trashed` 狀態。全量快照加 changes token 續接；批次 API 外層 200 仍要逐項查 inner status。
- 回讀遇 `RemoteDisconnected` 可改 HTTP/2 Range，逐段核 `Content-Range` 與全檔 MD5／SHA。
- 影片用 `hevc_videotoolbox` 時停用軟體 fallback，保留幀率、音訊封包與時間戳。快速 seek 因 B-frame 可能對到不同畫面，比對同一解碼幀索引。
- WAV 只在消費端確認支援後才轉 FLAC（Resolve、pygame、寫死 `out.wav` 的程式要先驗）。
- OOXML 要保留 XML default namespace：ElementTree 寫成 `ns0:Types`／`ns0:Relationships` 會讓 LibreOffice 載入失敗。
- PDB 移除就失去原 binary 的符號資訊；有 C source 不代表可重編。

## JPEG Motion Photo
要解析實體 MP4、HDR gainmap 和 MPF。保留尾部元件時重算 MPF offset，用 ExifTool、byte comparison、decode 驗證；HDR gainmap 看得到不等於 bytes 相等或手機實測成功。

## 資料檔
NPZ 壓縮若排序過 COO 資料，重建時設 `sorted=False`；驗 full-row fill、截斷／損毀 footer，以及新舊版 library 的推論結果。

私人細節：用 `qmd.sh --private` 搜尋「Google Drive 清理」。

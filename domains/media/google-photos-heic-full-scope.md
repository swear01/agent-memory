---
title: "Google Photos 全庫轉 HEIC：Takeout、API 上傳與回驗"
scope: domains/media
status: active
updated: 2026-12-28
---

# Google Photos 全庫轉 HEIC：Takeout、API 上傳與回驗

1. **範圍。** 2 GB 分卷或本機磁碟不足只改每批的量，不縮小範圍。
2. **回驗。** 多批上傳完成後，只選驗證用的相簿做一次 Takeout 到 Drive，再用 Drive API／rclone 下載。匯出可能有快照延遲，要按相簿和 SHA 驗聯集。直接寫進 Drive 的原檔不算 Photos 回驗。
3. **`baseUrl=d` 不保證回原容器，** 也可能缺位置 EXIF。實測有一張 API 回 PNG，Takeout 回的是原 HEIC（SHA 相同），不能外推到其他照片。Data Portability 未能代替 Photos Takeout。
4. **身分。** Takeout URL、mediaItem ID、mediaKey、dedupKey 不能互代。檔名或 hash 相同，仍可能是多個雲端項目。
5. **刪除。** Library API 不能刪照片。先確認替代品仍在主圖庫，並補齊相簿、最愛、封存（新上傳的不會繼承）。網頁批次移到垃圾桶用實際查回的 dedupKey（未公開接口）。parser 要展開同一行的所有 frames 並用 ID 集合核對，否則 250 筆回應可能只數到 225。
6. **清 Drive 暫存。** FileProvider 看得到檔案不等於本機有獨立副本，先驗本機 ZIP／MD5 再刪遠端。`rclone lsjson --stat` 對虛擬根可能沒有 ID，改列父層核對。
7. **Takeout 裡的動態 HEIC 變小，不代表雲端遺失影片。** 一次匯出中數千張只剩靜態部分（少了 `mpvd` 影片區段），從 Photos 下載原檔抽查，SHA256 卻都和上傳檔相同（成因未查出）。判定動態是否保住要用原檔下載，不能用 Takeout。匯出成 HEIC＋MP4 時，MP4 尾端會多 119 bytes 封裝資料，直接比整檔雜湊會誤判。
8. **磁碟不夠時串流驗 Takeout。** 逐卷從 Drive 串流，同時算 ZIP 的 MD5、成員的 CRC 與 SHA256，只存索引，整卷通過才提交。

上傳中途停住與日期差 8 小時見 [API 上傳錯誤](google-photos-api-bulk-upload-failures.md)；網頁介面見 [內部介面的誤判](google-photos-web-rpc-traps.md)；尺寸多 1 px 見 [容器檢查](heic-container-preservation-traps.md)。

私人細節：用 `qmd.sh --private` 搜尋「照片 HEIC 偏好」。

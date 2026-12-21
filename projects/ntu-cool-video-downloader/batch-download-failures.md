---
title: NTU COOL 18 支下載失敗：DASH 尾段與 MP4Box 大檔
scope: projects/ntu-cool-video-downloader
status: active
updated: 2026-12-22
---

## 兩類失敗不能混為一談

一次 18 支失敗的批次有兩個根因。不要一律加重試或增加記憶體。

- 4 支：以 MPD 總長度向上取整估算視訊片段，多抓不存在的最後一段，HTTP 404。視訊與音訊的實際長度可差約 20ms。片段數應以各軌連續已解析 sample duration 和 init 宣告時間判斷完整性。
- 其餘 14 支：合併輸出超過 1 GiB，舊 MP4Box DataStream 倍增配置到 2 GiB，Brave 配置失敗。
- 上述 4 支尾段 404 中，另有 2 支輸出也超過 1 GiB。大型輸出共影響 16 支，與 404 的 4 支取聯集後合計 18 支。

4 支有尾段 HTTP 回覆和實際片段證據。14 支大型輸出的判定來自實際大小、舊配置路徑，以及相同 Brave 的 ArrayBuffer 配置重現。

## 最小且有證據的修正

- `utils/remuxer.js` 的 `mp4Blob` 以約 16 MiB 的序列化區塊組成 Blob，避免一次配置整個影片 buffer。MP4Box addSample 產生 per-sample moof/mdat。不要未經檢查就假設只有單一巨大 mdat，也不要誤認 DataStream buffer getter 沒有裁切有效內容。
- 先解析連續片段。只有 sample 累計 duration 已覆蓋該軌 init 時間時，才省略估算尾段。不以 CTS 結束時間代替 sample duration。composition offset 可能掩蓋仍必要的短尾段，回歸測試要涵蓋。
- 保留必要尾段的下載與真正失敗，不以忽略全部 404 作為修復。大型 Blob 修正不代表記憶體無上限。
- 錯誤顯示、複製與診斷保存的規則見同目錄的 error-reporting-and-diagnostics.md。

## 已驗證版本

後續必須使用修復 service worker 啟動的 1.2.3；詳見同目錄 `service-worker-startup.md`。

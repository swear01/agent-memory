---
title: "瀏覽器下載 DASH 影片：最後一段 404 與大檔合併時記憶體配置失敗"
scope: domains/media
status: active
updated: 2026-12-28
---

# 瀏覽器下載 DASH 影片：最後一段 404 與大檔合併時記憶體配置失敗

- **最後一段 404。** 用 MPD 總長度向上取整估算片段數，會多抓不存在的尾段；視訊與音訊的實際長度可差約 20 ms。改用各軌已解析 sample 的累計 duration，和 init 宣告的時間比較，只有已覆蓋時才略過估算的尾段。
  - 不要用 CTS 結束時間代替 sample duration，composition offset 會掩蓋仍需要的短尾段。
- **輸出超過 1 GiB 時失敗。** 舊 MP4Box 的 `DataStream` 以倍增方式配置，會要一塊 2 GiB 的 `ArrayBuffer`。改成序列化為約 16 MiB 的區塊再組成 `Blob`。MP4Box 的 `addSample` 會產生 per-sample 的 moof／mdat，不要假設只有一個大 mdat。
- 診斷紀錄見 [下載器的錯誤顯示](../../tools/browser/download-filename-listener-conflict.md)。

私人細節：用 `qmd.sh --private` 搜尋「DASH 尾段 MP4Box」

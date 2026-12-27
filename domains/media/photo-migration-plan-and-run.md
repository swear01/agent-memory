---
title: "照片庫大量轉檔遷移：plan／run 分離"
scope: domains/media
status: active
updated: 2026-12-28
---

# 照片庫大量轉檔遷移：plan／run 分離

- `--plan` 凍結分類、來源與成品 SHA256、遠端唯一檔名、size、MD5、file ID 和逐項對應，授權綁該 plan 的 SHA。`--run` 依 live 回讀核對後才送出；結果不明先回查，不重送。
- **非原畫質副本的內容 SHA 對不上。** 雲端存的不是原檔 bytes。要改用替代身分證據，需另有綁該 plan SHA 的授權；核對 Takeout sidecar 的 media key、`original_quality=false`、精確檔名與位元組數，確認不在垃圾桶，並記下該筆用了哪種證據。
- **長駐 worker 用的是啟動時載入的分類邏輯**，看不到之後新增的人工決議。改分類後，在它閒置且沒有傳輸子程序時重新載入。
- 在數萬檔的 Drive 資料夾用 rclone 過濾只查一個檔很慢。整個資料夾列一次，再在本機比對。
- 轉檔慢先量各步驟。實例中慢在每張圖啟動 ExifTool 17 次，不在編碼；合併 metadata 讀取成 5 次後總時間減半。

私人細節：用 `qmd.sh --private` 搜尋「Google Photos 遷移 pipeline」。

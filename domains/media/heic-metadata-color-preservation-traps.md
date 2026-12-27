---
title: "JPEG／PNG 轉 HEIC：色彩、HDR 與 metadata 看似保留、其實改變的情況"
scope: domains/media
status: active
updated: 2026-12-28
tags: [HEIC, ICC, HDR, gain-map, XMP, EXIF, ImageIO, libheif, ExifTool]
---

用 macOS 原生編碼器（ImageIO）加 ExifTool，在數萬張圖上遇到的問題。沒有變小或無法證明保留的，留原格式並記為已結案。尺寸與動態的判斷見 [容器檢查](heic-container-preservation-traps.md)。

## 色彩

- **ICC 還在，解碼卻用標準色彩空間。** 只把描述檔放回去沒有用。改用 libheif 以品質 70 重編後，約 4,600 張幾乎全數通過。
- ExifTool 可能讀到主影像沒用到的 ICC。要讀主影像實際使用的色彩設定。
- **灰階原圖沒有 ICC，編碼器自行加了一個。** 移除它，Apple 會改用 RGB 解讀。改為明確寫入和來源隱含色彩一致的 ICC。ICC 名稱或 bytes 不同時，可比 256 個灰階值轉出的浮點色彩是否全同。
- PNG 有非 sRGB 色度或 gamma 但沒有內嵌 ICC、JPEG 有特殊的 Adobe 色彩標頭：該流程無法完整保留，直接留原檔，不要反覆重試。

## HDR gain map

- **剛轉完有 gain map，複製 metadata 後 Apple 就讀不到。** 原因是把 JPEG 的 XMP 搬進 HEIC 的封裝衝突。寫完 metadata 後要再檢查一次。
- 有些來源宣告有 gain map，檔尾卻沒有那張圖。先查來源與雲端原檔，缺資料時重試轉檔無用。

## metadata

- 原圖沒有 EXIF 時，編碼器會塞入預設 EXIF。「原本就沒有」的狀態也要驗。
- XMP 內容沒變，但可能被加上外層包裝，或封包旗標被改寫。修正 HEIC 內的 metadata 指向、還原原始位元組即可，不必重編影像。
- 只保留 Photoshop 資料區塊，系統會讀不到 DPI。DPI 要另外補上並讀回。
- 透明圖的 alpha 可能改變。可保留主影像編碼，另做無損 alpha 修復，但有些檔案修完反而比原檔大。

私人細節：用 `qmd.sh --private` 搜尋「照片 HEIC 偏好」。

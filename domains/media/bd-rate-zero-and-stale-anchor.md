---
title: BD-rate 剛好 0%，或公開集與隱藏集差很多：曲線沒有交集、anchor 不對、缺快取補零
scope: domains/media
status: active
updated: 2026-12-28
tags: [bd-rate, psnr, video-coding, evaluation]
---

用 PSNR／bitrate 四點曲線算 BD-rate，比較升頻、插幀或編碼方法時的陷阱。

- **某些序列剛好 0.000%，看起來和 baseline 一樣好。** BD-rate 只在兩條曲線 PSNR 重疊的區間積分。受測方法的 PSNR 全部低於 anchor 最低點時沒有交集，有些實作把積分當 0（低好幾 dB 仍顯示 0%）。
  - 先印兩邊的 PSNR 陣列，檢查 `min(max1,max2) > max(min1,min2)`。不成立就標「無法比較」，不要填 0。
- **寫死在評分程式的 anchor PSNR，和自己解碼出的 baseline 檔對不上。** 拿 baseline 比自己應該是 0%，曾得到明顯的正值。

## 公開集和隱藏集差很多

- 自己用 OpenCV bicubic 重算的 baseline 可能太弱，分數好得不合理；把編碼器統計表裡的 PSNR 當 baseline 則可能太強。以官方評分腳本實際用的值為準，不看投影片。
- 把 baseline 自己當成模型輸出送評，必須是 0%；再把 `before` 和 `after` 對調確認正負號。不能用「和預期差多少」反推 baseline，否則會先否定正確的那個。
- **推論缺輸入卻沒報錯。** 公開序列有預先算好的快取，隱藏序列沒有，程式找不到就填 0，照常輸出。必要的快取缺檔應直接報錯。
- **依檔名分派。** 沒列到的序列名稱會走備用路徑，公開測試測不到。

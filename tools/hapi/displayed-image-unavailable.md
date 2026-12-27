---
title: HAPI 聊天裡的圖片顯示「Displayed image is currently unavailable」，按 Retry 沒用
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, display_image, display_media, generated-images, 404]
---

# HAPI 貼出的圖片變成 unavailable

症狀：`display_image`、`display_media` 或工具結果的圖片，顯示 `Displayed image is currently unavailable.`（影片與檔案同理），`GET /api/sessions/<id>/generated-images/<imageId>` 回 404 `Generated image not found`。

## 原因

圖片內容只在貼圖那個 session 的 CLI 程序記憶體裡，訊息只存 ID。以下情況會消失：

- session 重啟、停止，或升級時換版。
- 同一程序累積超過 100 個或共 100 MB，最舊的先被丟掉。

Retry 只是再問目前的程序一次，它不會回頭讀原始檔。瀏覽器看過的圖有快取，所以同一則訊息可能在這台看得到、另一台看不到。

## 處理

- 原始檔還在：請 agent 對同一路徑再呼叫一次 `display_image`。給人看的圖檔不要貼完就刪。
- 升級或重啟 session 前，貼出但還沒人打開過的圖一定會遺失；重啟後再貼。
- 確認是不是這個原因：在該 session 機器的 `~/.hapi/logs/`，看 `Read generated image request` 是不是出現在新程序的 log，而且新程序的啟動時間晚於貼圖時間。

## 有暫存功能的 hub

較新的 hub 收到圖片訊息時會自己存一份，保留 3 天、總量 512 MB，session 停了也看得到。hub 的資料目錄有 `media-cache/` 就是有這個功能。這時仍讀不到，通常是過期、被容量上限擠掉，或貼圖當下 hub 沒來得及向 CLI 取得。

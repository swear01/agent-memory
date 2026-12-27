---
title: "Steam Workshop 多語言標題與描述、LINKS 區塊"
scope: tools/games
status: active
updated: 2026-12-28
tags: [steam-workshop, ISteamUGC, localization, sts2]
---

## 每種語言都上傳成功，頁面卻只有最後一種是新的

- 在同一個 update handle 裡連續切換 `SetItemUpdateLanguage`，實測只套用最後一種語言，上傳也不報錯。每種語言各開一個 update handle，等完成再做下一種，最後用 Steam API 逐一語言查回描述。
- Slay the Spire 2 官方的 `sts2-mod-uploader` v0.2.0 只有單一 `title`、`description`，要自己改上傳工具才能分語言。

## 頁面右側的 LINKS（Add Links）

這一區和描述分開，`ISteamUGC` 與上傳工具都沒有對應的 API，要在登入後的網頁上填。只收特定服務：Facebook、X／Twitter、YouTube、Reddit、Sketchfab、Polycount。GitHub 或一般網址會被忽略。

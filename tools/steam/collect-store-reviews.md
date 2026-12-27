---
title: 抓 Steam 全部評論：appreviews 轉回首頁時改用社群頁
scope: tools/steam
status: active
updated: 2026-12-28
tags: [steam, reviews, scraping, appreviews, homecontent]
---

# 抓 Steam 全部評論

- **症狀：** 商店的 `appreviews` JSON 端點對每個 app 都回 302 到 Steam 首頁，curl 和瀏覽器都一樣（2026-11 在一台機器上，原因沒有查明，先試一次再決定）。
- **可行作法：** 改抓社群評論頁的 `homecontent` 分頁。它沒有 `recommendationid`，用作者頁 URL 去重；總數會和商店頁不同（976 對約 870），引用時寫明來源。
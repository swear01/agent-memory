---
title: "HAPI 側欄的陷阱：清單自己跳動、搜尋找不到舊 session、刻度指錯列、預設寬度沒變"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, sidebar, session-list, scroll, overflow-anchor, search]
---

# HAPI 側欄的陷阱

## 背景更新後清單跳動

SessionList 依置頂、連線狀態及 updatedAt 重排（issue #1775）。路由的 `resetScroll=false` 只處理導航，保不住閱讀位置。

- 用 `getSnapshotBeforeUpdate` 在 DOM 變動前記下可見列與專案區塊的位置，`componentDidUpdate` 再補償。跨區塊搬移的列會 remount，要略過已移除的節點。
- 不能選第一個存活的錨點：該專案可能剛取消置頂、被排到最底，跟著它會大跳。比較內容座標（viewport 相對位置加 scrollTop）的位移，選位移最小的可見項目；只比 viewport 座標會被瀏覽器原生補償誤導。
- 驗證用真實 SessionList fixture 在 Chromium 量 bounding box，`overflow-anchor` 開啟與停用都要測，並等收合動畫完成。

## 搜尋與群組

- **搜尋找不到舊 session。** 開著 Active only 時，標題與內容搜尋都沿用這個篩選。改 **Sort and filter → Show → Archived only**（或 All）再搜。
- 搜尋與隱藏列不能截斷群組成員；群組動作的對象取自未篩選的清單。header 的 keyboard handler 只處理自己，否則會吞掉列內按鈕。

## 外觀

- **捲軸旁的「目前項目」刻度看起來指錯列。** 刻度依整份清單高度投影，滑塊又有最小高度，拖到刻度時目標列仍可能在畫面外。目前項目要標在那一列上（[#2639](https://github.com/tiann/hapi/issues/2639)）。
- 選中底色要在焦點移到輸入框後，逐個主題看。OLED 主題曾只有 1.06:1 的對比，平常看得見是靠焦點藍框。
- **改側欄預設寬度，開過 HAPI 的瀏覽器不會變。** 程式一載入就把目前寬度寫進瀏覽器儲存，新預設只對全新瀏覽器有效。
- 側欄變窄時優先保留名稱，不要均分收縮。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 產品偏好」。

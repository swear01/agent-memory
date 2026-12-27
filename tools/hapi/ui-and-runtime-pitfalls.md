---
title: "HAPI 的聊天畫面陷阱：捲動被拉回、切 session 抖動、iOS 版面與主題不更新"
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, web, ios, scroll, session-switch, layout]
---

# HAPI 的聊天畫面陷阱

其他畫面問題：[側欄](sidebar-scroll-anchoring.md)、[輸入框](composer-pitfalls.md)、[hover、觸控與 build](web-hover-and-build.md)、[回覆導航與歷史保護](history-navigation-protection.md)。Peer、ACP 與 runtime 見 [acp-and-runtime-pitfalls](acp-and-runtime-pitfalls.md)。`Maximum update depth exceeded` 見 [assistant-ui 死循環](assistant-ui-snapshot-identity-loop.md)。

## 捲動

- **Windows 切 session 時聊天欄左右抖。** 只在佔寬的傳統捲軸上出現（Windows，或 Linux Chromium 拿掉 `--hide-scrollbars`），Mac 和手機看不到。原因是 [#2461](https://github.com/tiann/hapi/pull/2461#issuecomment-7677521446) 在 `scrollToBottomInstant()` 把 viewport 設成 `overflow:hidden` 一格畫面：捲軸消失、寬度變、觸發 ResizeObserver，又捲到底，無限循環。凡是會改 `overflow` 或捲軸的改動，都要在傳統捲軸下量 viewport 的 inline style。
- **慢慢往上捲會被拉回底部。** `handleScroll` 每次都覆寫 `lastScrollTopRef`，位移要大於 1px 才算往上捲；120 Hz 觸控板或 Retina 每格 ≤1px 的位移都被吃掉。微幅往上時要保留原本的最高點，讓位移累積；恢復跟隨底部的條件也要加 `scrollTop >= lastScrollTopRef.current`。見 [#2939](https://github.com/tiann/hapi/issues/2939)、[#2940](https://github.com/tiann/hapi/pull/2940)。原始回報是「外接大螢幕滾輪捲不動」，未確認這個修正治好它。
- **切進長 session，到了底部又跳回頂部且不恢復。** 問題縮到 HappyThread 初始化期間的取消計時器：瀏覽器恢復位置、DOM 調整造成的 scroll 被當成使用者捲動，永久關掉 auto-scroll。要區分使用者意圖與程式造成的 scroll。修法未實作，也沒查出是哪個更新引入。

## 寬度

**清單左右留白過大。** 共用內容寬度寫成 `min(90%, 1200px)` 時，窄容器只剩 90%。改成固定上限（[#2837](https://github.com/tiann/hapi/pull/2837)）；改共用寬度變數時，側欄也要量。

## iOS

- iOS 15 起 prepared-cell cache 會讓 `cellForItem(at:)` 回傳非顯示 cell。測試時停 prefetch、模擬拖曳通知 renderer，再等實際 cell 寬度與置中。
- Preferred-height invalidation 用 `prepare()` 後的 indexed frames 補償 anchor，不用舊的 `originalAttributes.frame`。延長 sleep 或放寬誤差會掩蓋錯誤。
- **已顯示的訊息列不跟著主題或字級更新。** 有型別插在 `@Observable` 與 `TranscriptContent` 之間時，巨集會改掛到那個型別上，編譯照過。`@Observable` 要緊貼 `TranscriptContent`（[#2600](https://github.com/tiann/hapi/pull/2600)）。

私人細節：用 `qmd.sh --private` 搜尋「HAPI 取捨與畫面決定」。

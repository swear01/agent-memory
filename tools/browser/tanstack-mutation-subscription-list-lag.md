---
title: "長清單閒置也卡：每列 useIsMutating 造成平方級的 mutation cache 掃描"
scope: tools/browser
status: active
updated: 2026-12-28
tags: [react, tanstack-query, performance, hapi, sidebar]
---

# 每列都訂閱 mutation 狀態的清單會卡

- **原因：** 每列各自呼叫 `useIsMutating` 和 `useMutation`。TanStack Query v5 的 `useMutation` 若每次 render 都拿到新的 closure，`MutationObserver.setOptions` 會通知所有訂閱者，每列再搜尋並深度比對整個 mutation cache。卡頓隨列數平方放大，沒有操作也會發生。
- 找出讓整個清單重畫的來源，例如定時心跳更新了共用物件。
- 把訂閱移到真正需要的地方，例如只在刪除對話框開啟時才掛載。
- 收合只用 CSS `grid-template-rows: 0fr` 時，所有列仍掛載著。動畫結束後再卸載；若列裡有開著的對話框，先保留掛載。
- 量測用的 proxy 轉送正式資料時要移除 `content-encoding`。

HAPI 的修正：[#2061](https://github.com/tiann/hapi/pull/2061)、[#2165](https://github.com/tiann/hapi/pull/2165)。

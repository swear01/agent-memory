---
title: "選單搜尋框 autoFocus 沒作用、按 Tab 跳回頁首"
scope: tools/web
status: active
updated: 2026-12-29
tags: [react, focus, popover, portal, accessibility]
---

# 選單搜尋框 autoFocus 沒作用、按 Tab 跳回頁首

## 症狀

- 打開下拉選單後直接打字沒反應；搜尋框明明寫了 `autoFocus`，`document.activeElement` 卻不是它，也沒有任何錯誤訊息。
- 在搜尋框按 Tab 後選單關閉，下一個焦點卻是頁首第一個連結。

## 原因

- 先以 `visibility: hidden` 掛載、量好位置才顯示的浮層，掛載當下不能取得焦點；`autoFocus` 和 `focus()` 都會靜靜失敗。
- 浮層用 portal 掛在 `body` 末端，移除時焦點跟著消失，瀏覽器便從頁首算下一個。

## 做法

- 不靠 `autoFocus`：等位置算好、浮層已顯示，再在 effect 裡呼叫 `focus()`。
- 只在 `matchMedia("(hover: hover)")` 成立時自動聚焦；觸控裝置會跳出鍵盤蓋住清單。
- 處理 Tab 時，先把焦點還給開啟選單的按鈕再關閉，不要 `preventDefault`，瀏覽器就會從按鈕移到下一個控制項。
- Esc 與選取完成後也把焦點還給按鈕。

## 檢查

用真實鍵盤事件（例如 Playwright 的 `keyboard`）：開選單 → 直接打字 → 清單有篩選 → Tab → `document.activeElement` 是按鈕後面的控制項。

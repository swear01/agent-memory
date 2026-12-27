---
title: "AngularJS 表單：fill() 後字數仍是 0/2000、點分類後畫面不動"
scope: tools/browser
status: active
updated: 2026-12-28
tags: [angularjs, playwright, form, automation]
---

# AngularJS 表單：fill() 後字數仍是 0/2000、點分類後畫面不動

2026-09 在新北市市長信箱的表單實測；該站流程見[市長信箱](new-taipei-mayor-mailbox.md)。

- **文字看得到，計數器卻還是 `0/2000`。** `fill()` 或一次注入整段文字沒有更新 AngularJS 的 model，直接送出可能是空的。先聚焦欄位，全選後按 `Backspace` 清空，再用 `pressSequentially()` 輸入。
- **長文輸入超過動作期限，重試後內容重複。** 每次約 50 字元；每段後讀回目前文字，確認仍是預期內容的前綴，再接著輸入剩下的部分。
- **Email、電話讀回來是空的。** 可能是瀏覽器的隱私遮罩，不代表沒填。改看欄位的 validity、`ng-valid-*` class、可見的遮罩格式，以及下一頁的資料檢視。
- **點了分類，網址和畫面都不變。** 等幾秒；仍不動就按一次 `Esc` 停止載入，再重新讀取畫面，表單就出現了。不要重整，已填內容會消失；也不要為了換圖形驗證碼而重整。
- **驗證信已確認，原分頁卻還停在驗證提示。** 該頁不一定會更新。以新寄達的受理通知（含案件編號）為準。

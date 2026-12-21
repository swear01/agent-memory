---
title: "初始化置底不能把所有 scroll 都當使用者取消"
scope: tools/hapi
status: active
updated: 2026-12-22
---

# 初始化置底不能把所有 scroll 都當使用者取消

切入長 session 後畫面已到頁底，但隨即一次向上 scroll 會使畫面回到頂部，初始化保護期結束後仍未恢復。問題已縮到 HappyThread 的取消計時器與關閉 auto-scroll 的路徑；尚未查明是哪個更新引入。

初始化期間要區分使用者捲動意圖與瀏覽器恢復、DOM 調整等程式造成的 scroll，避免非使用者事件永久取消後續置底。此修法尚未實作或驗證。不要把 sidebar 列表錨點問題當成同一機制。

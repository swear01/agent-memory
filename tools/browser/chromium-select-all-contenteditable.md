---
title: 頁面有 contenteditable 時，Chromium 的 Ctrl+A 選不到任何東西
scope: tools/browser
status: active
updated: 2026-12-28
tags: [chromium, contenteditable, selection, clipboard, composer, playwright]
---

# 頁面有 contenteditable 時，Chromium 的 Ctrl+A 選不到任何東西

**症狀：** 聊天頁按 Ctrl+A 再按 Ctrl+C，複製到空字串。看起來像複製功能壞了，其實是 selection 變成空的 caret。

2026-08 用 headless 與有介面的 Chrome 實測，`"true"` 與 `"plaintext-only"` 結果相同（Firefox、Safari 沒測）：

| 情境 | Ctrl+A 的結果 |
|---|---|
| 頁面沒有 contenteditable | 全選整頁 |
| 頁面有 contenteditable，焦點在它外面 | 空的 caret，什麼都沒選到 |
| 焦點在 contenteditable 內 | 只選輸入框內容 |

- 先不要查輸入框的 `onCopy` 或 `user-select`。用一頁純 HTML 加一個 contenteditable 就能重現。輸入框是 `<textarea>` 的頁面沒有這個問題，不能當對照。
- **修法：** 在 window 攔 Ctrl/Cmd+A（排除 Shift）。焦點在 contenteditable、input、textarea 或 dialog 內就交給瀏覽器；其他情況 `preventDefault`，再用 Selection API 選取訊息容器。
- **驗證：** 真實 Chromium 的 e2e 要讀剪貼簿內容，涵蓋全選後複製、焦點在輸入框、焦點在 textarea、滑鼠拖曳選取。

實作例：[tiann/hapi#1595](https://github.com/tiann/hapi/pull/1595)

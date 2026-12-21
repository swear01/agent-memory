---
title: NTU COOL 內建瀏覽器 filechooser 逾時：改按 Enter 的備案
scope: domains/other
status: active
created: 2026-12-21
updated: 2026-12-22
tags: [ntu-cool, browser, filechooser, file-upload]
---

# NTU COOL 內建瀏覽器 filechooser 逾時：改按 Enter 的備案

LSV HW1/HW2、CVSD Lab2 都遇到：AX／locator click 不開檔案選擇器，`waitForEvent('filechooser')` 逾時，檔案尚未選取，不是上傳逾時。有 `tab.ax` 的環境改為先讀最新 AX 取 file input index，建立 filechooser 等待，再對該 index 按 Return，`chooser.setFiles([絕對路徑])`；對 Submit Assignment 按 Return 得「Submitted!」；下載連結 click 無效時同樣先建立 `waitForEvent('download')` 再按 Return。每步前重讀 AX，不沿用舊 index；`DOM.setFileInputFiles` 被拒，不要重試；顯示視窗、多輪 click、CDP、私人瀏覽器都不是解法。沒有 `tab.ax`／`setFiles` 的 `mcp__Claude_Browser__*` 直接用 ntu-cool-api-access 的「上傳和繳交」三步 API。

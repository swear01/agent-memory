---
title: "NTU COOL（Canvas）API：上傳 PDF、繳交作業的陷阱與 filechooser 逾時"
scope: domains/ntu
status: active
updated: 2026-12-28
tags: [ntu-cool, canvas, api, submit-homework, 繳交作業, 上傳PDF, 回執, file-upload, built-in-browser]
---

# NTU COOL（Canvas）API：上傳與繳交

登入、密碼與 CAPTCHA 由使用者自己完成；只在使用者要求繳交該次作業時才送出。

- 先用 `https://cool.ntu.edu.tw/api/v1/users/self/profile` 核對帳號。不同身分的帳號，課程和 token 互不相通。
- 課程 Files 為空也可能有教材：查 `/courses/<id>/modules?include[]=items` 的 ExternalUrl 與 `external_url`。

## 三步上傳（標準 Canvas 流程）的陷阱

- 頁面內 POST 要帶 `X-CSRF-Token`，值是 decodeURIComponent 後的 `_csrf_token` cookie。
- 對 302 的 `create_success` Location 只 GET **一次**。先把 Location 存進變數，不要遮蔽後印出就丟掉。
- 漏了這次 GET，file ID 會一直 404。舊的簽名參數重 POST 會回 400，要從取得 `upload_url` 重來。
- 檔名多了 `-1`：同名檔已存在時，即使用 `on_duplicate: overwrite` 也可能發生，內容沒變。作業對檔名規定嚴格時，先看回傳的檔名再繳交；不符就換新版號重傳，沒附到繳交的檔案不影響作業。
- 選檔視窗打不開時，也可在作業頁用 JavaScript 把檔案放進表單自己的 file input，在頁面內算 SHA-256 核對，再按表單的送出。

## 繳交與驗證

- 繳交前重讀 `submissions/self`。小組作業的隊友可能已交了新的一次，回傳資料看不出是誰傳的。比對附件大小、檔名版號和 attempt 編號，不符就先停。
- 有 file ID 或按鈕變化都不算已繳交。看 submission 的 `workflow_state`、`submitted_at`、`late`，再下載已交檔比對 SHA-256；帶 verifier 的下載連結不留在 log。
- 清單頁可能仍顯示 No submission，先看詳情頁，避免重交。

只查公告、討論串或下載檔案，見 [唯讀查詢](ntu-cool-readonly-query.md)。

私人細節：用 `qmd.sh --private` 搜尋「學校帳號 COOL」。

## 內建瀏覽器選檔：`waitForEvent('filechooser')` 逾時

AX／locator click 打不開檔案選擇器時，檔案尚未選取，不是上傳逾時。有 `tab.ax` 的環境：重讀最新 AX 取 file input 的 index → 先建立 filechooser 等待，再對該 index 按 Return → `chooser.setFiles([絕對路徑])` → 對 Submit Assignment 按 Return，看到「Submitted!」。下載連結 click 無效時，同樣先等 `download` 事件再按 Return。`DOM.setFileInputFiles` 被拒、多輪 click、CDP 都不是解法；沒有 `tab.ax` 就用 Canvas API 三步上傳。

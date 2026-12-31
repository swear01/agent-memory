---
title: "NTU COOL（Canvas）API：上傳 PDF、繳交作業的陷阱與 filechooser 逾時"
scope: domains/ntu
status: active
updated: 2027-01-01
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

## SpeedGrader：批改與回讀

- 以實際修課名單核對最新繳交版本，排除 Test Student。HTML 作業只抽取並轉義答案與圖片，按題顯示，提供上一份／下一份；不執行繳件腳本。檢查報表正文，不只看檔名。遇到離群結果先比對執行條件，必要時在獨立副本重跑。
- 寫入前核對課程、作業、學生識別碼及原分數；輸入後移出分數欄，等到 graded 才切人。儲存後選單可能不再顯示學號。重新載入逐筆核對身分、分數、留言與 Hidden 狀態，避免重送。登分、留言、公布是分開的動作，勿把登分視為授權公布。

### 紙本試卷：分開控制項目和成績的可見性

- 在建立新項目前，先查作業清單和成績簿，避免把考試填進同名專題。核對原卷總分；若要先登分而不讓學生看成績，須先獲准讓項目本身可見。選 On Paper、Points，確認該欄顯示 MANUAL 再登分。這不等於發布成績。
- 照片依試卷分組、轉正並去重；題目卷正反面與答案紙交叉核對。裁切要留邊，斜寫、淡線回看原圖。先逐題呈現原題、配分、判準，再並列各卷證據和理由。把待核對與明確空白分開，不將早期暫評當定案。
- 從同一份定案資料產生逐題表與各自的短評，驗證小題和、大題和及滿分。第一筆先確認成績欄已顯示 Hidden，再送該生的明細。每次切人重核身分，重新載入後逐人比對留言全文和分數，不憑平均值或筆數判斷成功。個人資料與判分筆記只留在受限位置。
- 發布前先查課程公告，避免重發或寫錯查詢期限。MANUAL 是發布政策，不代表仍有隱藏成績。獲准後逐欄開啟 Post grades，核對標題和 hidden 筆數；只開放已有分數或留言的對象時選 Graded，再按 Post。逐欄核對成功訊息中的項目名稱。發布個人成績、全班公告和送交學期成績是三個不同動作。

---
title: "NTU COOL 繳交作業／上傳 PDF（Canvas API 三步法）與 API 存取"
scope: "domains/other"
status: active
confidence: high
updated: 2026-11-13
tags:
  - ntu-cool
  - submit-homework
  - 繳交作業
  - 上傳PDF
  - 回執
  - canvas
  - api
  - access-token
  - file-upload
  - built-in-browser
---

# NTU COOL 繳交作業與 API 和檔案操作陷阱

**要交作業先看這裡。** 使用者已授權提交時：(1) 登入由使用者在內建瀏覽器自己完成，我不輸入密碼；(2) 課程頁取 course id，`/api/v1/courses/<c>/assignments?search_term=<名稱>&include[]=submission` 找作業並確認 `unsubmitted`、截止時間；(3) 下方「上傳和繳交」三步法，任何瀏覽器工具都能用，2026-12-04 錯誤更正碼 1204 用此法 201 submitted，下載附件 SHA-256 與本機相同；(4) 工具能選檔時才用文末的「UI 備案：Enter 開 filechooser」。回執以 submissions 的 `workflow_state`、`submitted_at`、`late` 與逐位元比對為準。

- 研究所與大學部帳號、課程和 token 狀態獨立，數位系統設計用大學部帳號。先用現有授權的 `https://cool.ntu.edu.tw/api/v1` 核對 `users/self/profile`，再選課程／作業。不要假定任何主機已存 token；舊部署筆記不能當 live 憑證來源。API 不可用再走 Codex 內建瀏覽器；Brave 等外部瀏覽器只在使用者指定或授權時使用。COOL API 不靠 VPN；校內 ADFS 等入口依當時連線設定。
- 以授權介面申請或撤銷 token，不存正文、log 或截圖。頁面同源的 API request 可使用現有登入，Canvas 的 JSON 有時以 `while(1);` 前綴。HttpOnly cookie 無法從 JS 讀取，也不應移到另一台。頁面 API helper 以 `startsWith('/api')` 判斷完整 API path，避免把課程相對 `/assignments` 打到站根路徑。SSO 的真實欄位是頂層頁面，公告 iframe 和過期 snapshot ref 勿混用。
- 課程 Files 為空也可能有教材。查 `/courses/<id>/modules?include[]=items` 的 ExternalUrl 和 `external_url`，一般 `url`／`html_url` 可能只是 Canvas redirect。授權下載用登入分頁或 API；若以 API 為該檔取得帶 verifier 的臨時下載連結，也當成私有資料，不留 log。PDF 章節頁序應由渲染或原文確認。

2026 年數位系統設計的 course id 是 `45284`，大學部帳號。已下載教材存於 `gdrive:document/學校講義/大二/數位系統設計`。API 404 的舊檔曾標記 hidden_for_user，未下載不能說全量；Box 傳檔失聯時曾改核准 Drive 中繼再 rclone 拉取。[2026-09-29 個別教材、下載排除及傳檔收據](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/domains/other/ntu-cool-dsd-45284-materials.md)

## 上傳和繳交

2026-12-07 錯誤更正碼 1207（course 66838、assignment 434206）用混合法 201 submitted、SHA-256 相同：內建瀏覽器同源 fetch 取 `files` 的 upload 參數（上傳主機就是 cool 自己，免 CSRF 以外認證），本機 curl multipart 上傳並只 GET 一次 302 Location 取得 uuid，再回瀏覽器 POST submissions；下載用 `/files/<id>/download?download_frd=1&verifier=<uuid>`。create_success 只能 GET 一次，要先存 uuid。

1. 驗課程、作業、檔案與既有回執。Browser 缺 file chooser 時用 Canvas 官方三步檔案上傳：先 POST 至作業 `submissions/self/files` 取得 `upload_url`、`upload_params`，再用核准本機上傳介面送 multipart。Upload fields 放在 file 前，實際欄位名依回傳確認；`on_duplicate: rename` 可能在 display name 加 `-1`，不等同檔案內容改變。
2. 若返回 302，GET `create_success` Location 才完成，拿到 file ID、大小與 `upload_status: success`。漏 GET 時，file ID 可一直 404；舊簽名 policy 重 POST 可 400，從第一步重建。本機 curl 上傳時把 302 Location 存進變數直接 GET，不要先遮蔽 uuid 印出；2026-12-04 因此漏掉 create_success，第一份成了孤兒檔，重建後即使 `on_duplicate: overwrite` 檔名仍變成 `-1`。在獲准登入的路徑完整下載對本機 SHA-256。簽名參數和重導向 URL 不落共享記憶。
3. 上傳和繳交是不同操作。已明確要求繳交該次作業時，以 `POST /courses/<c>/assignments/<a>/submissions` 提交 `online_upload` 和 file_ids，驗 201、submitted、late 欄及回讀原附件。不要以按鈕變化或已存在 file ID 當作繳交證據。發文、寄信、發布作業或改設定依各寫入授權。

## 助教評分及留言

- 對學生用該作業 `submissions/<user_id>/comments/files` 上傳留言附件，再 PUT submission comment 的 `file_ids`。GET 帶 `include[]=submission_comments` 驗附件。輸入 `posted_grade` 後讀回 score，`post_manually` 下 `posted_at` 仍可為 null，學生還看不到。未發布作業曾拒絕打分 403；正式發布會讓學生看到、可能通知，不能為測試寫入私自打開。區分已儲存分數、已發布分數、留言附件和學期正式成績。

[整理前的完整證據與逐批紀錄](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/domains/other/ntu-cool-api-access.md)

### SpeedGrader 的未公開儲存

- 作業手動公布時仍需核對已公布狀態；寫入後以重新載入的分數和自己的留言回讀為證。SpeedGrader 僅 fill 可以顯示數值卻未儲存，實測逐字輸入且 Submit 後才為 graded／Hidden。不得把已儲存狀態視為已公布，禁止在未另取得授權時 Post Grades。既有的學生留言不當刪除候選。
- 教學驗收用該次正式 rubric、指定 top 和原始測試資料。沒有新增要求時不以語言偏好、字數或同一缺失觸發多少 testcase 重複扣分。對人工作了未聲明的前處理或修改的測試，要和原始可直接重跑結果分開；私人逐人成績、留言和原始檔案留在受控來源。[HW1 原 rubric、cell-count 判斷與批改驗證](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/domains/eda/hw1-cell-count-grading-policy.md)

## UI 備案：內建瀏覽器 filechooser 逾時改按 Enter

LSV HW1/HW2、CVSD Lab2（2026-10）都遇到：AX／locator click 不開檔案選擇器，`waitForEvent('filechooser')` 逾時，檔案尚未選取，不是上傳逾時。有 `tab.ax` 的環境改為先讀最新 AX 取 file input index，建立 filechooser 等待，再對該 index 按 Return，`chooser.setFiles([絕對路徑])`；對 Submit Assignment 按 Return 得「Submitted!」；下載連結 click 無效時同樣先建立 `waitForEvent('download')` 再按 Return。每步前重讀 AX，不沿用舊 index；`DOM.setFileInputFiles` 被拒，不要重試；顯示視窗、多輪 click、CDP、私人瀏覽器都不是解法。沒有 `tab.ax`／`setFiles` 的 `mcp__Claude_Browser__*` 直接用上面的三步 API。

完成證據：正確課程與作業的回執、檔名、時間，並下載已交檔以 SHA-256 對本機；清單頁可能仍顯示 No submission，先看詳情頁，避免重交。登入與 CAPTCHA 留給使用者。使用者已明確授權該次繳交就直接送，不重問，授權不延伸到下次作業。`show_pane preview` 在 session 未顯示於視窗時不會出現，再呼叫一次。


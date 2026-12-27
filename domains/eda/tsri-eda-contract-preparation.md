---
title: TSRI 申請：EDA 續用合約、製程名單 .xls 範本、No Permission 與狀態判斷
scope: domains/eda
status: active
updated: 2026-12-28
tags: [tsri, eda, contracts, pdf, xls, BIFF8, eTAS]
---

# TSRI EDA 續用合約

- **入口：** eTAS 的 Software Application 與製程／矽智財申請分開，不要套用製程名單、年度測驗或代理人規則。先看當年度 guidelines 與實際項目清單。
- **底稿：** 以下載的原始 ZIP 為準，網頁預覽不代表已下載。檔名 Sample 只作示例。各家要交哪幾頁每年可能不同，照當年 readme 核對；頁碼跳號不一定是缺頁。
- **預填：** 姓名可預填，簽名與簽署日期留給本人。產品、用途與使用者身分不能沿用 sample 的內容；缺正式資料就留白。英文合約可能要求英文親筆簽名，不收印章，送出前先向承辦確認。
- **上傳：** eTAS 顯示解析錯誤時先重新載入，查是否已受理，避免重送。連續上傳時，等 upload-success 和有效的送審按鈕出現再傳下一個。
- **狀態分開驗：** 掃描檔上傳、合約送審、合約核准、軟體核准、license checkout 是五件事，前一項完成不代表後一項。

# TSRI 製程使用者名單：BIFF8 與年度授權

- 使用該期官方 `auditscoreimport` 工作表，與 EDA 軟體續用表分開。電話（保留前導 0）和識別碼欄位先設文字格式 `@`。身分證件欄位查官方當期接受格式。語言和機構地址用一致的課程／單位資料，避免把私人住址任意匯入。
- 保存 BIFF8/OLE `.xls`。用原生 Excel 直接編輯官方範本副本；`xlwt`／`xlutils.copy` 重寫曾剝掉 drawings、樣式和 metadata，不能以 Excel 可開判定 TSRI 匯入可用。Mac Excel 正常重存也可能因 Windows printer PLS record 被替換而減少約 8 KB，從原內容和匯入欄位驗證，勿只比大小。AppleScript 用 `open (POSIX file "<file_path>")` 開實檔，先 `set number format of range … to "@"` 再寫 cell，避免用路徑字串彈出文件選擇阻塞。
- 製程申請代理人可用本人登入進案件協助行政。PDK/CBDK 的 NDA 下載資格仍需列於當年度核准使用者名單，代理權不會代為取得，介面也沒有切換教授身分按鈕。年度法治測驗須本人作答；上一年度通過不沿用，先查當年度資格規定。
- 學生看到「查詢製程授權名單」No Permission 不足以判斷個人資格，請看「檢視下線資格」中的「您的製程授權」（英文預設可能收合）。測驗完成後授權可能隨即顯示，但並非所有案件都保證立即匯入。若被導回 SSO 請走正常登入，憑證異常需先驗官方端點。

私人細節：用 qmd.sh --private 搜尋「TSRI 合約」

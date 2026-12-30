---
title: 讓 agent 編輯線上 Google Slides：直接改原 deck，不要匯入 pptx
scope: tools/google-slides
status: active
updated: 2026-12-30
tags: [google-slides, google-drive, connector, batchUpdate, pptx]
---

# 讓 agent 編輯線上 Google Slides

- **不要先做 pptx 再匯入。** 選「保留原始主題」會帶進外來主題。用 Slides connector 的 batchUpdate，以原 deck 自己的 layout 新增頁面。Drive connector 不能編輯投影片內容。
- **`requiredRevisionId` 過期。** 別人同時編輯時會報 revision 錯誤。曾有一次報錯但修改其實已套用，重試前先重讀該頁，否則會重複插入。
- 用開頭 tab 表示階層時，曾有一次 tab 以文字留在 bullet 裡，插入後讀回檢查。
- 新表格的文字預設為 Arial，要明確設成 deck 的字型。
- 多人編輯時，頁碼會漂移。先用標題和前後頁確認範圍，再按投影片 objectId 定位。換字時用 replaceAllText 的 pageObjectIds 限定頁面，核對替換次數。複製頁面也會帶入舊備忘稿，記得讀回新頁的 speakerNotesObjectId 核對。
- 交付前用 presentations.pages.getThumbnail 看線上成品，檢查換行、對齊、圖表刻度和頁碼。備忘稿另讀文字，縮圖看不到。給原檔連結，不用測試副本代替。
- **Drive 顯示已連線，呼叫卻回 `requires authentication`。** 同帳號的 Calendar 等 connector 正常時，就是 Drive 自己的授權過期，到 connector 設定中斷後重新連線。

## 技術簡報的版面檢查
- 先看相鄰頁的字型、顏色、邊界和字級。重複的「題目：範例」拆成兩個靠左對齊的欄位，同列共用基線，拿最長的例子檢查換行。
- 比大小用同一起點、等比例的長條，數字貼條端。比較兩種單位時，一種畫長條，另一種放同列的數值欄。改寬度後核對各條的「寬度 ÷ 數值」一致。
- 解釋評分，從圖上取一組實際數字算一次，再用一行交代彙總方式。確認聽眾能從圖上找到算式的每個數字。
- 轉場頁若靠兩句對照傳達主張，可把引導問句移到備忘稿。去掉分隔線，放大兩句並按語意斷行，從縮圖確認哪一句先被讀到。
- 主圖若以單次執行的步驟為橫軸，其他組沒有相同步驟時，另用小圖在共同尺度比較，標明統計量與特殊刻度。小圖的線、標籤、圖例用 groupObjects 組成一組，方便整體移動；分組後再看縮圖，確保細線和圖例仍可辨認。
- 技術標籤用具體操作取代「新版」「改進」等泛稱。同步修改該頁備忘稿對應的句子，讀回核對用詞；雙行標籤再看縮圖確認沒擠出第三行。

私人細節：私人庫 `profile/research-report-preferences.md`。

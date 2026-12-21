---
title: TOEFL 2026 external practice downloads and browser limits
scope: projects/toefl-practice
status: verified-with-limits
updated: 2026-12-22
---

# 新制托福題目下載

以下路徑均相對於私人托福衝刺的 `<project-root>`。不要將題目原件、帳號資料、本人作答或錄音提交到共享記憶。

## 已保存內容

- `參考資料/學而思考滿分_20261021/題目合輯.md`：透過本人已登入的 Brave 保存組句 20、Email 3、學術討論 3，共 26 道不重複的寫作題。組句 JSON 保留空格數與固定詞的位置。
- 同資料夾的口說只是部分素材：4 個 MP3、3 張圖片與指示，不是完整的 7 句複誦或 4 題訪談題組。
- `參考資料/網路新制模擬題_20261021/使用入口.md`：ETS 官方 Preparing Students 頁列出學生版 1–2、教師資源版 1–5，共 7 份 PDF 與 7 個對應音檔 ZIP。原 ZIP 保留，並已解壓。
- 學生版 1／2 與教師版 2 曾作為本地教材參考，未確認為本人未見的題目。
- `TST-Prep/音檔目錄.md`（同資料夾）：TST Prep 公開的 7 句複誦、4 題訪談、兩段口說指示與 5 段聽力樣例，共 18 個 MP3。不是完整四科模考的下載。
- 下載檔的來源、大小與 SHA-256 保存於 `下載清單.json`。

## 瀏覽器與驗證界線

- Brave 的 AppleScript `execute ... javascript` 可以讀 DOM、點擊題型與 Next，並擷取已載入的媒體網址。開啟頁籤成功不代表已看見題目。
- 考滿分進入練習會新增平台練習紀錄。沒有填答案或手動交卷，不計為本人作答完成。
- 未查核平台是否保留該段錄音；之後只為取題時，要留意自動錄音流程。
- Magoosh 新制模考入口要求 Email；ETS 線上完整樣題入口要求 Email 與地區。只讀取入口，未送出表單、註冊或完成模考。
- TOEFLMockTests 第一回頁面標示免費、免註冊，後續回數列為 Premium。只確認入口與設備檢查內容，未實測完整流程或評分。

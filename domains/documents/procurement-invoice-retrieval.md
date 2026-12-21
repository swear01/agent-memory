---
title: "實驗室採購發票取得與寄送"
scope: domains/documents
status: active
created: 2026-10-19
updated: 2026-12-22
tags:
  - procurement
  - invoice
  - yahoo-shopping
  - rakuten
  - autobuy
  - apple
---

實驗室採購發票資料夾在 Google Drive 本機同步的 `document/工作紀錄/碩一/實驗室行政/<YYYY-MM>採購/`（2026-10 那批為 `工作紀錄/碩一/實驗室行政/2026-10採購/`）（位於 `~/Library` 底下，用 `find ~` 排除 `Library` 會找不到）。每張發票一個 PDF，檔名慣例為 `平台-品項.pdf`，即 `<平台>-<品項>.pdf`。`待補發票.md` 記錄還缺的發票、已保存但未寄出的檔案，以及已寄給行政助理的檔案。

## 寄送發票給行政

- 發票抬頭為國立臺灣大學，買方統編 `03734301`；電子發票證明聯或官方補印聯都可。
- 從使用者指定的 NTU 學生信箱寄送時，用 Himalaya `-a ntu`（只寄送）。一般預設用 `-a gmail`，不要用預設帳號代寄學生信箱。
- NTU M365 工作信使用 Outlook connector；附檔時才走 [Apple Mail](../../tools/apple-mail/applescript-draft-attachments.md)。
- 收件人從既有通訊錄或歷史往件核對。
- 使用者通常要求一次附上當月全部發票（含先前已寄過的）。內文逐張列出檔名、發票號碼、品項、金額與合計，並說明哪些已寄過、哪些尚未開立。不加「紙本發票可能另寄」這類推測性備註。
- 送出前列出收件人、主旨與附件，核對寄件帳號與檔案，並取得當次寄送授權。寄出後讀回寄送證據，再更新 `待補發票.md`。草稿成功不等於已送出。

## Yahoo 購物中心

- 訂單列表：`tw.buy.yahoo.com/usertool/qryprocess.asp?hpp=qryprocess`（`/myaccount/order` 是 404）。
- 每筆訂單的「發票」連結為 `/morder/invoice/home?orderid=<付款單號>&property=SHOPPING`，頁面顯示發票號碼、抬頭與日期。
- 優先在 Codex 內建瀏覽器開啟發票明細，點「列印公司戶電子發票」，稍等後到 `~/Downloads` 找 `CompanyInvoice-*.pdf`。下載後用 `pdftotext -layout` 核對品項、發票號碼、統編與金額。
- 下載時若顯示 `ERR_ABORTED`，先確認下載資料夾是否已收到檔案。舊版環境的備用方式是從已登入的 Yahoo 頁面請求 `/morder/invoice/print?orderid=<付款單號>&property=SHOPPING` 取得 PDF。
- 第一次列印的證明聯標題是「電子發票證明聯」；之後每次列印都變成「電子發票證明聯(補印)」。若報帳要求非補印版本，要保留第一次下載的檔案。
- 出貨後次日才能列印公司戶發票。

## Apple

- Retail for Business 出貨通知的 `AFE…` 單號不是另一筆訂單。發票 PDF 的「銷售訂單」欄即為 `AFE…`，與 `W…` 網路訂單是同一筆。
- 電子發票由 Apple 台灣分公司另寄郵件，附 `MD<參考號碼>.PDF`。

## 樂天市場（良興等店家）

- 訂單列表：`www.rakuten.com.tw/order/list/`；明細：`/order/detail/?indicationOrderNumber=<訂單號>`。
- 頁面 JS 渲染完才會出現「發票資訊」：類別、發票狀態（未開立／已開立）、統編、三聯電子檔寄送信箱。
- 店家 30 天內未出貨的訂單會自動取消。

## AUTOBUY

- 登入需要帳號密碼與圖形驗證碼，agent 不能代登入，需由使用者自行下載。
- 下載的 `<發票號碼>.pdf` 是「AUTOBUY購物中心購買證明」，下半部附電子發票證明聯（含買方統編），可直接當發票檔使用。

---
title: "台灣電商電子發票的取得方式"
scope: domains/documents
status: active
updated: 2026-12-28
---

# 台灣電商電子發票的取得方式

## Yahoo 購物中心
- 訂單列表：`tw.buy.yahoo.com/usertool/qryprocess.asp?hpp=qryprocess`（`/myaccount/order` 是 404）。
- 每筆訂單的「發票」連結為 `/morder/invoice/home?orderid=<付款單號>&property=SHOPPING`，頁面顯示發票號碼、抬頭與日期。
- 在發票明細點「列印公司戶電子發票」，稍等後到下載資料夾找 `CompanyInvoice-*.pdf`，用 `pdftotext -layout` 核對品項、發票號碼、統編與金額。
- 下載時顯示 `ERR_ABORTED`，先確認下載資料夾是否已收到檔案。備用方式：從已登入的頁面請求 `/morder/invoice/print?orderid=<付款單號>&property=SHOPPING`。
- 第一次列印的標題是「電子發票證明聯」；之後變成「電子發票證明聯(補印)」。需要非補印版本時，保留第一次下載的檔案。
- 出貨後次日才能列印公司戶發票。

## Apple
- Retail for Business 出貨通知的 `AFE…` 單號不是另一筆訂單：發票 PDF 的「銷售訂單」欄即為 `AFE…`，與 `W…` 網路訂單是同一筆。
- 電子發票由 Apple 台灣分公司另寄郵件，附 `MD<參考號碼>.PDF`。

## 樂天市場
- 訂單列表：`www.rakuten.com.tw/order/list/`；明細：`/order/detail/?indicationOrderNumber=<訂單號>`。
- 頁面 JS 渲染完才會出現「發票資訊」：類別、發票狀態（未開立／已開立）、統編、三聯電子檔寄送信箱。
- 店家 30 天內未出貨的訂單會自動取消。

## AUTOBUY
- 登入需要帳號密碼與圖形驗證碼，agent 不能代登入，請使用者自行下載。
- 下載的 `<發票號碼>.pdf` 是「購買證明」，下半部附電子發票證明聯（含買方統編），可直接當發票檔。

私人細節：用 `qmd.sh --private` 搜尋「採購 發票」。

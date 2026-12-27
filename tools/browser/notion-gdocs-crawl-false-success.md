---
title: 批次爬 Notion、HackMD、Google Docs：回報成功，內容卻不完整
scope: tools/browser
status: active
updated: 2026-12-28
tags: [notion, hackmd, google-docs, crawler, cdp, playwright, toggle, login-wall]
---

# 批次爬 Notion、HackMD、Google Docs：回報成功，內容卻不完整

「找不到這一段」多半是管線漏掉，不是作者沒寫：同一份筆記重爬後，曾從缺兩大題變成完整。

| 現象 | 原因與處理 |
|---|---|
| 只有 1～2 KB、像目錄，沒有子頁 | 傳了深度上限，或標題過濾規則對不上子頁名稱（例如 `04/22_…`）。不設深度，用連結規則控制範圍，並對照索引頁的連結清單 |
| 子頁在資料庫檢視（Gallery、List、Table）裡 | 匯出只有純文字、沒有連結。用 CDP 點開每一列取得網址再逐頁爬 |
| 有標題沒有正文，`toggles_clicked` 是 0 或幾十 | toggle 巢狀或延遲載入，展開一輪不夠。重複「展開、捲動、再展開」直到沒有剩餘，並設上限 |
| `Sign in to see this page`、要求啟用 JavaScript | 狀態仍是 `ok`，其實是登入牆或佔位頁。請對方開分享，或用已登入的 profile |
| 上層頁寫沒有存取權限 | 直接開子頁網址試一次，仍可能讀得到 |
| 內容是別人的或無關的一頁 | 名單網址是內頁，或分頁殘留前一頁的導向（推測）。換頁前先到 `about:blank`，存檔前核對作者 |
| HackMD 後半不見 | 有字數上限，文末會連到續頁 |
| 原始檔有內容，擷取檔卻是空的 | 章節切割的錨點和版面不合。以原始檔為準 |

- 整學期寫在同一頁而報 `Target page, context or browser has been closed` 時，深度設為 0，只抓這一頁。
- 公開的 Google Docs 不需要瀏覽器：`https://docs.google.com/document/d/<id>/export?format=txt`，但圖片會變成空行。
- 重爬前保留舊檔：曾有爬蟲先 `rmtree` 舊輸出，重爬只拿到佔位頁，完整的檔案就沒了。續跑模式會跳過標成 `ok` 的項目，要先移走原始資料夾或改 manifest。

## `/json/version` 正常，Playwright 卻卡 180 秒

`BrowserType.connect_over_cdp: Timeout 180000ms exceeded`：該 Chromium 已連續執行約兩週，重啟這個專用瀏覽器後恢復。健康檢查要用短逾時真的連一次並讀一頁。瀏覽器僵死後，迴圈曾空轉約 90 分鐘只多抓到 1 份；連續出現相同的連線錯誤就停下來修。

登入見 [無螢幕主機登入 Google 與 Notion](headless-google-login-number-prompt.md)。

私人細節：用 `qmd.sh --private` 搜尋「Learning Notes 爬取」

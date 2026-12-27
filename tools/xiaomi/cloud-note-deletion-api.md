---
title: 小米雲筆記：批次刪除 API 與回收站、匯出長錄音只剩尾段
scope: tools/xiaomi
status: active
updated: 2026-12-28
tags: [xiaomi, mi-note, api, cookie, cdp, sync, transcript]
---

# 小米雲筆記：刪除 API 與匯出

## 刪除端點與 Payload

- **移至回收站**（自動化刪除一律用這個）：`POST https://us.i.mi.com/note/full/{id}/delete`，`Content-Type: application/x-www-form-urlencoded; charset=UTF-8`。URL 已有 `{id}`，body 仍必須帶 `data` 欄位：

  ```text
  data={"entries":[{"id":"<note-id>","tag":"<note-tag>"}]}
  ```

  漏傳 `tag`（版本戳記）或 body 為空，服務端會回傳格式錯誤或略過。成功時 `data.entry.status` 是 `deleted`，30 天內可復原。
- **永久清除**是另一個端點 `POST https://us.i.mi.com/note/full/{id}/purge`，不經回收站、無法挽回。除非使用者明確要求徹底銷毀，否則不要呼叫。

## Session 期限

- 認證靠 Cookie 中的 serviceToken 與 userId。serviceToken 實測有效期約 6 小時（數小時到半天）；過期時回傳 HTTP 401，或 JSON `{"code":99999,"description":"not logged in"}`。
- 內建沙盒瀏覽器會遮罩 Cookie 與敏感標頭。應改開獨立 profile（`~/.cdp-profile`）的 Brave CDP 視窗，讓使用者登入後用 `Network.getCookies` 對 `https://us.i.mi.com` 取出；事後只關閉該專用 CDP PID。

## 用 mi-note-export 匯出長錄音，只剩尾段

- 症狀：同步後 Markdown 檔只剩尾段。例如 58KB 的錄音被 108B 的尾段覆蓋。
- 原因：小米筆記把超過 20,000 字的長錄音在同一秒切成多筆筆記，而 `apps/node/dist/sync.js` 產出的檔名只精確到秒，後段直接覆蓋前段。
- 做法：後處理直接讀 `public/data/notes.json`，不要讀同步產出的 Markdown。依毫秒 `createDate` 與數值 `id` 排序，拼接 20,000 字分段，並移除完全重複與前綴重複。

私人細節：用 `qmd.sh --private` 搜尋「小米筆記匯出」。

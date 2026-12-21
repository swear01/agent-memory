---
title: 小米雲筆記批次刪除 API 與回收站機制
scope: tools/xiaomi
status: active
updated: 2026-12-22
tags: [xiaomi, mi-note, api, cookie, cdp]
---

# 小米雲筆記批次刪除 API 與回收站機制

自動化刪除時一律呼叫 `/delete`（移至回收站）。`/purge` 不經回收站直接抹除，除非使用者明確要求徹底銷毀，否則不要呼叫。

## 刪除端點與 Payload

小米雲筆記（`us.i.mi.com`）的刪除分兩階段：

- **移至回收站（推薦）**：
  - 端點：`POST https://us.i.mi.com/note/full/{id}/delete`
  - Headers：
    - `Content-Type: application/x-www-form-urlencoded; charset=UTF-8`
    - Session Header：Cookie 需包含 `<service-token>` 與 `<user-id>` 等欄位
  - Body 格式：
    ```text
    data={"entries":[{"id":"<note-id>","tag":"<note-tag>"}]}
    ```
    - URL 中的 `{id}` 是要刪除的筆記 ID，但 POST body 內也必須帶 `data` 欄位，其 `entries` 陣列要包含對應的 `id` 與 `tag`（版本戳記）。
    - 若漏傳 `tag` 或 body 為空，服務端會回傳格式錯誤或略過。
  - 成功回應範例：`{"result":"ok","code":0,"data":{"entry":{"id":"...","status":"deleted",...}}}`。筆記移入「最近刪除」，30 天內可手動或透過 API 復原。
- **永久清除（Purge）**：
  - 端點：`POST https://us.i.mi.com/note/full/{id}/purge`
  - 不經回收站直接物理抹除，無法挽回。

## 認證與 Session 期限

- 認證依賴 Cookie 中的 serviceToken 與 userId。
- serviceToken 實測有效期約 6 小時（數小時到半天）。過期時任何筆記 API 會回傳 HTTP 401，或 JSON `{"code":99999,"description":"not logged in"}`。
- 更新 token 的方式：透過已登入的瀏覽器（例如 Brave / Chrome）連線 CDP，用 `Network.getCookies` 對 `https://us.i.mi.com` 取出最新的 serviceToken，寫入本機腳本的環境設定（如 `<project-root>/env`），避免在腳本中明文儲存帳號密碼。
- 內建沙盒瀏覽器會遮罩 Cookie 與敏感標頭。應改開獨立 profile（`~/.cdp-profile`）的 Brave CDP 視窗，讓使用者登入後再提取；事後只關閉該專用 CDP PID。

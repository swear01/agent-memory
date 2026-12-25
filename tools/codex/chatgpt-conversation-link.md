---
title: 讀取使用者的 ChatGPT 對話連結（chatgpt.com/c/）
scope: tools/codex
tool: codex
status: active
updated: 2026-12-26
---

# 讀取使用者的 ChatGPT 對話連結（chatgpt.com/c/）

`https://chatgpt.com/c/<id>` 是私人連結。匿名抓取回 HTTP 200，但內容只有登入頁和 `Not Found`，沒有對話。

**直接請使用者貼上全文或上傳檔案。** 以下在 2026-12-26 都讀不到，不要重試：

- Mac 上的 `codex exec`：有瀏覽器工具 `cua_repl`，但瀏覽器清單是 `[]`，錯誤為 `The browser access host is unavailable`。ChatGPT 桌面 App 開著也一樣，命令列的 Codex 連不到它的內建瀏覽器。
- HAPI 裡的 Claude：沒有 Claude 桌面版內建瀏覽器的工具。用 System Events 讀 ChatGPT App 畫面會被輔助使用權限擋下（`-1728`）。

還沒驗證：使用者自己在 ChatGPT 或 Claude 桌面版裡開對話，請它用內建瀏覽器讀。私人 Brave 要使用者明確同意才用。不要搬 cookies，也不要拿 Codex 的 token 打 ChatGPT 後端 API。

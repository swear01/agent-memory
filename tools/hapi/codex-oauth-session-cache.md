---
title: HAPI Codex 新 session 一啟動就 token_expired，但 access token 還沒到期
scope: tools/hapi
tool: hapi
tags: [hapi, codex, oauth]
status: active
created: 2026-08-30
updated: 2026-12-28
---

# HAPI Codex 新 session 一啟動就 token_expired，但 access token 還沒到期

2026-11-27，一台主機上兩個新 Codex session 一啟動就收到 `token_expired`，接著是 refresh credential 已被用過。Auth 檔的 access JWT `exp` 仍在隔天，所以不能只看本機到期時間。同一台的 Pi `openai-codex` 在啟動時剛換到同一 ChatGPT 帳號的新 access 與 refresh。把這兩筆與 account id 寫回 Codex auth 檔後，`codex login status` 為 ChatGPT，`GET /backend-api/models` 回 200。

Codex CLI 會拒絕缺少 id token 欄位的 auth 檔（`invalid credential JSON`）。只能替換 access、refresh 與 account id，並保留原 id token 欄位。不要在寫入前記錄或印出 token。

已啟動的 app-server 不會重讀檔案：`codex login` 後 `codex login status` 顯示已登入，既有 session 仍可能在 `/v1/responses` 收到 401，要以 session 實際回覆驗證。對 app-server 子程序送 TERM，HAPI parent 會跟著退出（runner 記 `app-server exited`），session 變 inactive。用同一筆 hub session resume，不要另開一筆。

兩個 client 共用 refresh credential 會有憑證分歧風險，適合各自登入。OpenAI 維護者說明服務端曾提供有限的重用寬限期，因此檔案相同只能證明共用，無法倒推出原始失敗的刷新順序。[Codex #10332 維護者說明](https://github.com/openai/codex/issues/10332#issuecomment-3831635259)

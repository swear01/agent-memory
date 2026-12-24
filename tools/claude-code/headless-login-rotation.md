---
title: 長時間 headless Claude 因登入換新而中斷（OAuth token revoked）
scope: tools/claude-code
status: active
updated: 2026-12-24
tags: [claude-code, headless, oauth, 401, docker, long-run]
---

# 症狀

`claude -p` 跑到一半以 rc=1 結束，log 有 `authentication_failed`、`error_status: 401`、`Failed to authenticate: OAuth token revoked`。同一時間可能有好幾個 run 一起斷。機器卡住數小時後醒來，也會因憑證過期看到同樣的 401，init 的 `apiKeySource` 可能變成 `None`。

原因：同帳號任何一個 session 換新登入時，舊的 access token 立刻作廢，約每 8 小時一次。用 `CLAUDE_CODE_OAUTH_TOKEN` 傳進去的值在啟動時就固定，程式只重試兩次、約 2 秒就放棄。

# 做法

- 隔離環境改用登入檔，不用環境變數：給它 `~/.claude/.credentials.json`，內容只有 `claudeAiOauth` 的 `accessToken`、`expiresAt`、`scopes`、`subscriptionType`。**不要放 refresh token**，否則容器會自己換新，把其他 session 登出。
- 主機端每秒比對，有變動就原地覆寫同一個檔（bind mount 單一檔案時不能用 rename）。放在 `/dev/shm`、權限 600，結束時刪除。執行中的 claude 遇到 401 會重讀這個檔，session 不中斷。
- 登入檔在 NFS 時，別台主機可能晚一點才看到新內容，超過那 2 秒的重試。所以 `--resume` 前先用便宜的模型探測，成功才接續；否則自動重試會在幾十秒內用光次數。
- `claude setup-token` 可產生長效 token，要使用者自己在瀏覽器授權。它會不會受其他 session 換新影響，還沒驗證。

# 檢查

- 模擬中斷：先放壞掉的 token 啟動，看到第一個 `api_retry` 就換成好的，結果應是 rc=0。
- runner 印出分數不代表 agent 做完。要看最後一個 `result` 事件的 `is_error`；被切斷後 runner 可能直接拿半成品去評分。
- 對話檔還在時，用同一個 session id `--resume` 接完再重新評分，並比對產物有沒有改變。

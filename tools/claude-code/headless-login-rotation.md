---
title: Claude Code 登入失效：OAuth token revoked 讓 headless 中斷、登入到期、共用 home 一起登出
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [claude-code, headless, login, oauth, 401, docker, nfs, long-run]
---

| 訊息 | 意思 |
| --- | --- |
| `Failed to authenticate: OAuth token revoked`（log 有 `authentication_failed`、`error_status: 401`） | access token 被換新，見下節 |
| `Failed to authenticate: this login reached its time limit and cannot be renewed` | 整個登入到期（憑證的 `refreshTokenExpiresAt` 已過） |
| `OAuth session expired and could not be refreshed` | 更新失敗。多台主機的 home 在同一個 NFS 時共用一份憑證，會一起登出，session 像卡住不動 |

## 登入到期或更新失敗

這兩種 `claude auth status` 都顯示 `loggedIn: false`，重試沒有用，要由使用者重新登入：

1. 執行 `claude auth login --claudeai`。用 `claude login`（少了 `auth`）曾卡住沒有完成。共用 home 時只要在其中一台做一次。
2. 在別的裝置授權時，貼回授權碼或 localhost callback 網址。
3. 用 `claude -p --model haiku "reply only with OK"` 確認真的能呼叫，不要只看 `auth status`。

新登入的期限約 30 天（2026-12 一次實例），每個獨立的 home 分別檢查。被擋掉的訊息不會自動重送。常駐的舊 session 可能要 resume 才會用新憑證（未驗證）。

## 長時間 headless 跑到一半 401

`claude -p` 以 rc=1 結束，可能好幾個 run 一起斷。機器卡住數小時後醒來也會看到同樣的 401，init 的 `apiKeySource` 可能變成 `None`。

原因：同帳號任何一個 session 換新登入時，舊的 access token 立刻作廢，約每 8 小時一次。用 `CLAUDE_CODE_OAUTH_TOKEN` 傳進去的值在啟動時就固定，程式只重試兩次、約 2 秒就放棄。

- 隔離環境改用登入檔，不用環境變數：給它 `~/.claude/.credentials.json`，內容只有 `claudeAiOauth` 的 `accessToken`、`expiresAt`、`scopes`、`subscriptionType`。**不要放 refresh token**，否則容器會自己換新，把其他 session 登出。
- 主機端每秒比對，有變動就原地覆寫同一個檔（bind mount 單一檔案時不能用 rename）。放在 `/dev/shm`、權限 600，結束時刪除。執行中的 claude 遇到 401 會重讀這個檔，session 不中斷。
- 登入檔在 NFS 時，別台主機可能晚於那 2 秒才看到新內容。`--resume` 前先用便宜的模型探測，成功才接續；否則自動重試會在幾十秒內用光次數。
- `claude setup-token` 可產生長效 token，要使用者自己在瀏覽器授權。它會不會受其他 session 換新影響，未驗證。

檢查：

- 模擬中斷：先放壞掉的 token 啟動，看到第一個 `api_retry` 就換成好的，結果應是 rc=0。
- runner 印出分數不代表 agent 做完。看最後一個 `result` 事件的 `is_error`；被切斷後 runner 可能拿半成品去評分。
- 對話檔還在時，用同一個 session id `--resume` 接完再重新評分，並比對產物有沒有改變。

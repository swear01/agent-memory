---
title: "LLM gateway 備援沒觸發：額度、訂閱與金鑰錯誤的分類"
scope: tools/llm
status: active
updated: 2026-12-28
tags: [gateway, failover, quota, 401, 403, 429, opencode-go, command-code]
---

Gateway 若只把 429 當成額度問題，其他錯誤會直接傳給用戶端，不會換到下一個帳號。**先比對內文判斷額度，再判斷認證**：

| 回應 | 意思 | 處理 |
| --- | --- | --- |
| 429 `GoUsageLimitError`，`limitName` 為 `weekly`／`monthly` | OpenCode Go 額度用完 | 切換並冷卻 |
| 403 `Upstream request failed: An active OpenCode Go subscription is required to use Go models.` | Go 訂閱失效 | 當成額度類，切換並冷卻 |
| 401 `CreditsError`／`Insufficient balance` | OpenCode Zen 餘額用完（或 [打錯端點](../opencode/go-responses-api-direct.md)） | 當成額度類 |
| 400 `insufficient credits` | 餘額用完 | 當成額度類 |
| 其他 401，例如 `api_key_expired` | 金鑰失效 | 換下一個帳號，但不要記成額度用完，否則會掩蓋失效的金鑰 |
| 一般 permission-denied 的 403 | 權限問題 | 原樣回傳 |

- 全部上游都回 401 時回報「上游認證失敗」；混有網路錯誤時才回報「上游連不到」。用旗標記「出現過非 401 的失敗」，比較計數曾判錯。
- 同一個 endpoint 在路由裡重複出現時，回過 401 後，同一請求內都跳過它。用 `response.clone()` 讀錯誤內容時，原本的 body 要 `cancel()`。

## 分辨金鑰問題

- 直接打 OpenCode Go，每把 key 都回 400，不是金鑰的判定結果，通常是漏了 `x-opencode-session`。
- 新建的金鑰回 403，先查該 workspace 有沒有 Go 訂閱，不要再重建金鑰。
- 輪替時先用一次真實請求驗證新金鑰，通過才寫入。舊金鑰常另存在各 agent CLI 自己的登入檔。

## 用 API key 查不到剩餘額度（2026-11-29 實測）

- OpenCode Go 沒找到用量端點，Command Code 的 `/usage`、`/credits`、`/balance`、`/me` 都回 403，數字只在網頁後台。

## CLIProxyAPI

- 路由、冷卻與換版見 [routing 與備援](../cliproxyapi/routing-affinity-and-failover.md)，`reasoning_effort` 被改掉見 [reasoning effort](../cliproxyapi/deepseek-reasoning-effort.md)。
- `requests.payload.default` 只在用戶端沒帶值時補；`override` 會蓋掉用戶端的值。
- 設定檔在本機磁碟時改檔會熱載入；放在 NFS 家目錄時不會，也沒有 `config_reload` 記錄，確認該 port 沒有連線後重啟服務。
- `usage-statistics-enabled` 為 false 時沒有歷史數字，打開後只從當下開始算。

私人細節：用 `qmd.sh --private` 搜尋「Go 訂閱失效」。

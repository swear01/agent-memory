---
title: HAPI 看不到 Claude 或 Codex 用量：CLAUDE_CODE_OAUTH_TOKEN 與 5 秒查詢上限
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, claude-code, codex, runner, usage, quota, oauth, timeout]
---

# HAPI 看不到用量

網頁上的訂閱用量（5 小時、每週）整格消失，也沒有錯誤訊息。Web 遇到 `status !== 'ok'` 就把整格隱藏，所以先用 hub API 逐台看額度的 `status`，不要先查前端或帳號。

## 只有 Claude、某一台一直沒有：runner 環境帶了 token

- 原因：runner 啟動時載入的 secrets 檔 export 了 `CLAUDE_CODE_OAUTH_TOKEN`。用這個 token 時 Claude 回報 `rate_limits_available: false`，HAPI 還把它當成自訂 provider。
- 確認：同一個用量檢查，拿掉該變數再跑一次。有用量就是這個原因。
- 修法：在 runner 的環境設定裡，載入 secrets 之後加 `unset CLAUDE_CODE_OAUTH_TOKEN`，再重啟 runner。Claude 改用本機登入（macOS 是 Keychain），用量恢復，原有 session 都還在。環境檔若由部署腳本產生，要改腳本，否則下次升級會被蓋掉。
- 代價：之後由 runner 開的 Claude session 也改用本機登入，過期時不再有 token 備援。

## 查詢逾時（Claude、Codex 都會）

每次用量檢查上限是 5 秒（`cli/src/agent/agentQuotas.ts` 的 `DEFAULT_PROVIDER_PROBE_TIMEOUT_MS`；0.36.7.3 與 0.37.2.1 相同）。Codex 每次都冷啟動一個 `codex app-server`，超時後 hub 回 `Codex quota probe timed out` 和空的 bucket。

- **整個機群剛升級時一起消失**：各台同時查而逾時。過一會再查，不要急著改設定。
- **忙碌的機器持續逾時**：load 約 10 的主機單查 Claude 就要約 10 秒。改從別台看同一帳號的用量。
- **某幾台的 Codex 一直沒有**：量該機 `codex app-server` 的冷啟動時間。同機開 Codex session 若也回 `Codex startup is still unconfirmed`，方向一致，見 [Codex NFS 冷啟動](codex-nfs-cold-start.md)。在正常的機器直接打 `account/rateLimits/read` 可確認帳號端；`secondary: null` 只表示目前沒有 5 小時窗口。只調高 Codex 這項的上限（例如 15 秒）應可解決，但沒有實際改過。

顯示 `Expired — log in again` 是登入過期，要在那台重新 `/login`。不要從別台複製憑證：refresh token 可能互相作廢（未驗證）。

私人細節：用 `qmd.sh --private` 搜尋「HAPI Runner 各機特例」。

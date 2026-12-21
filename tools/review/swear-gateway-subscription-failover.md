---
title: Swear Review 因 Go 訂閱失效 403 中斷備援的修復
scope: tools/review deepseek-latch-gateway and Swear Review on Oracle
status: fix merged; Oracle deployed and end-to-end verified; other hosts not deployed
updated: 2026-12-22
---

# Swear Review 因 Go 訂閱失效 403 中斷備援

Gateway 碰到 OpenCode Go 訂閱失效的 403 時，舊版會直接把 403 轉給 Swear Review，不會換到下一個健康帳號。修復後，這類 403 與 quota 錯誤一樣觸發 failover 與 cooldown。

## 症狀與判讀

- 訂閱失效的上游回應是 HTTP 403，錯誤內文為 `Upstream request failed: An active OpenCode Go subscription is required to use Go models.`
- 額度用完時回應是 HTTP 429，`GoUsageLimitError` 的 `limitName` 為 `monthly`。
- 上述帳號狀態是 2026-10-12 當時的情況，之後診斷必須重新測量，不能沿用。
- 只有 HTTP 403 且含上述訂閱要求訊息時，才視為 quota 類錯誤。
- 一般 permission-denied 403 仍原樣回傳，不切換帳號。

## 修復範圍

- 修法在 `swear01/deepseek-latch-gateway` 的 Gateway 共用函式 `isRateLimitOrQuotaError`。priority 與 flat RS-latch 模式都會受益。
- Swear Review 不需要另外加重試或自行切換帳號。
- 重啟服務不能補回月額度，也不能恢復訂閱。
- 修改這段邏輯時，用 `bun test` 跑回歸測試，並涵蓋：一般 403 不切換、穩定 session header、priority cooldown。

## 部署與驗證

- 目前只部署在 Oracle。其餘七台尚未更新，不能宣稱 fleet rollout 完成。
- `/healthz` 與 `/readyz` 只證明程序與資料庫存活。另外要核對實際模型回應、upstream header `X-Gateway-Active-Endpoint`、OCR coverage 與 GitHub 發布。
- 測試 failover 時，用「帳號 1 quota、帳號 2 訂閱失效、帳號 3 健康」的組合。成功時應為 HTTP 200，header 為 `X-Gateway-Active-Endpoint: opencode-go-3` 與 `X-Gateway-Attempt: 3`。
- 必須等 `scp` 完成，並核對完整檔案的 SHA-256，才可啟動候選程式。邊上傳邊執行曾造成 hash 不符與 `Text file busy`，那不是候選邏輯失敗。
- 替換前保留舊 binary 的備份。只在相關 review queue 與 Gateway 的 established 連線清空後原子替換，然後重啟 Gateway。保留設定、憑證、其他服務與使用者工作階段。重啟 Gateway 即可，不必重啟 Swear Review 與 HAPI Runner。

## 全部 upstream 不可用

- review check 顯示 `5 of 5 selected item(s) failed` 且分類為 provider 時，先讀 Gateway `/status` 的 endpoint `circuitState`，再用實際請求核對 `X-Gateway-Active-Endpoint` 與錯誤內文。
- 同時出現 Go 401 `api_key_expired`、monthly quota 與 Command Code 400 `insufficient credits` 時，程序都在線，failover 也正常，但沒有健康上游。
- 被撤銷的 key 依認證與授權流程處理。不要把重啟當成恢復額度，也不要當成問題已修好。

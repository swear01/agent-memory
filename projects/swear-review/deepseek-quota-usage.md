---
title: Swear Review 額度消耗、手動觸發與排隊丟棄的判讀
scope: projects/swear-review
status: active
updated: 2026-12-22
---

## 額度消耗與手動觸發

- 2026-10-22 查 Oracle 正式 DB（14 天）：push（`synchronize`）觸發的 full re-review 約占 review 時間 55%；開始後才被新 push 取消、白跑的 job 約占 25%。
- 修法一：synchronize 改審 `last_successful_review_sha..HEAD`。無前次成功 review、compare 非 `ahead`（force-push）、compare 失敗或 gate 非 off 時退回 full；同一 head 重複 synchronize 直接略過。已知限制：PR branch merge main 時，增量範圍會含 main 的 commit。
- 修法二：`/opt/swear-review/data/config.yaml` 設 `review.auto: false`，只在使用者要求「只在留言時審」時使用。這只關閉自動 review。
- 備份與版本：Oracle 的設定備份為 `config.yaml.bak-pre-auto-off-*`，DB 備份在 `data/backup-pre-push-incremental-*`（ubuntu 無權寫 `/opt/swear-review/backups`）。synchronize 增量見 `swear01/swear-review` 的 `86e5f9f` 之後版本；check rerequest 的 live base 修正（`4b376ba`）已合併，此紀錄不代表正式環境已部署。
- `shared-skills` 中的 github-pr-review-loop 與 personal-pr-workflow 已改為 Swear Review manual-only（`/swear-review` 或 `/swear-review incremental`）。
- 查用量：`sqlite3 -readonly data/swear-review.db` 對 `review_jobs` 依 trigger／status 加總 `finished_at-started_at`；`curl 127.0.0.1:35001/status` 看各帳號 requests。

## 手動 job 排隊與 stale 丟棄

- 症狀：只看到 queued、job 沒有開跑。通常是佇列塞車加上 stale 丟棄，不是 worker 卡死。例：一次排了 8 個手動 job，`workers.max_review_jobs: 2`，多個跑滿 `hard_timeout_minutes: 45` 後以 `timed out` 取消，兩個槽位一直被占，例如 job 2019 在 03:10 排入，05:41 才開跑。
- `review.auto: false` 時，synchronize 不會重新排 job。手動 job 排隊期間有新 push，會白跑後丟棄，且不會自動重排，要再留一次 `/swear-review`。
- 判讀順序：先用 `sqlite3 -readonly data/swear-review.db` 查 `review_jobs`（status、started_at）與 `review_runs.error_message`，區分 timed out、stale、failed，再看前面排了幾個 job。systemd cgroup 裡的 `ocr review --repo .../job-N` 可看出正在跑哪個 job。
- 不要直接當成卡死就重啟；重啟會中斷正在跑的 review。

## Check 重跑的 full range

- Incremental job 的 `base_sha` 是前次成功 review 的 head，不是 PR base。`check_run.rerequested` 不能只把 mode 改成 full 後沿用此值，否則 merge-base 仍是增量起點，會漏審較早的改動，並誤標為 full。
- 重跑時讀取 live PR base。PR 已關閉，或 live head 與原 job head 不同，就忽略該重跑，避免舊 check 請求取消新 head 的 review。

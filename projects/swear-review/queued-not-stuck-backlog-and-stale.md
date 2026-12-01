---
title: Swear Review「只回 queued 不開跑」通常是佇列塞車＋stale 丟棄，不是 worker 卡死
scope: projects/swear-review
status: diagnosed on Oracle 2026-12-01; no code/config change
updated: 2026-12-01
---

- 2026-12-01 AIG #11 的 job 2019 在 03:10 排入，05:41 才開跑。原因是 02:49–03:01 hapi 一次排了 8 個手動 job，而 `workers.max_review_jobs: 2`，其中多個跑滿 `hard_timeout_minutes: 45` 後以 `timed out` 取消，兩個槽位一直被占。之後 2019 在 05:54 跑完（8 findings），但 PR 已在 03:54／03:57 push 新 commit，結果以 `stale`（head sha changed before publication）丟棄，sticky summary 只寫 Superseded。
- 根據 [[deepseek-quota-usage]]，`review.auto: false` 時 synchronize 不會重新排 job。手動 job 排隊期間有新 push，就會白跑後丟棄，而且不會自動重排，要再留一次 `/swear-review`。
- 判讀順序：先用 `sqlite3 -readonly data/swear-review.db` 查 `review_jobs`（status／started_at）和 `review_runs.error_message`，區分 timed out、stale、failed，再看前面排了幾個 job。systemd cgroup 裡的 `ocr review --repo .../job-N` 可以看出正在跑哪個 job。不要直接當成卡死就重啟；重啟會中斷正在跑的 review。

---
title: Swear Review 的 review timeout、reasoning effort 與 job 吞吐量調校
scope: projects/swear-review
status: active
created: 2026-10-20
updated: 2026-12-22
tags: [swear-review, ocr, timeout, effort, deepseek, gateway, systemd]
---

## 小 diff 也報 `file review exhausted its task deadline (--timeout)`

- 不要先歸因於檔案大。OCR 1.13.13 每 group 的期限是 `--timeout × MAX_REVIEW_ROUNDS`（`internal/agent/agent.go`）。`--effort` low／medium／high 對應 1／2／3 輪，預設 medium。所以 `timeout_minutes: 15` 實際是 30 分鐘，內含 plan 與兩輪 main loop。
- 改 `--effort low` 會把期限一併砍成 15 分鐘，所以要同時把 `--timeout` 調到 30。
- 逾時的是 400–500 行的 Swift 檔；同一 PR 中 1,719 行的檔案能完成。該 item 剛好跑滿 30 分鐘，同時段 gateway 全為 200，所以不是 gateway 錯誤。
- 時間主要花在思考輸出。`plan_task` 每 group 約 200 秒，4 個中有 3 個頂到 `MAX_COMPLETION_TOKENS` 16384；main loop 每輪 10–50 秒。live job 的輸出字元約 87% 是 `reasoning_content`。`deepseek-flash` 量到約 80 tok/s。以上由 live job、原始碼與 gateway log 推得，該次 item 沒有逐輪紀錄，屬推論。
- 處置：`ocr.effort` 會傳給 `--effort`。schema 要求 `timeout_minutes` × 輪數 小於 `hard_timeout_minutes`，否則啟動失敗。Prod 採用 `timeout_minutes: 30`、`hard_timeout_minutes: 70`，不設 effort（使用者的決定；`effort: low` 曾上線約半天）。

## DeepSeek reasoning effort

- DeepSeek 的 `reasoning_effort` 只有 low／high／max，預設 high；medium 與 xhigh 對應 high（官方 API 文件）。
- 經 gateway 實測（25 行 Swift、`max_tokens` 16000、每值 6 次）：不帶參數、medium、high 幾乎把 16000 全用在思考；low 約 4–8k。opencode 與 Command Code 兩組上游都會理會此參數。
- 不要用「最多五點」這類小 prompt 測試，各等級都只想幾百 token，會誤判成參數無效。

## CLIProxyAPI 改寫與設定熱載入

- **症狀：送出的 effort 值被改掉。** CLIProxyAPI 8.0.53 對沒有宣告 `thinking.levels` 的 openai-compatibility 模型會改寫值：`max`→`high`、`none`→`low`。`thinking: {"type":"disabled"}` 會原樣轉發。
- 由 gateway 指定時，在 `requests.payload.default` 加規則。它只在用戶端沒帶值時補；`override` 會蓋掉用戶端的值。`models[].name` 寫別名或上游模型名都會匹配；寫上游名可只套用到特定 provider。
- 規則正本在 transfer_MAC 的 `config.template.json`。全 fleet 都有 `reasoning_effort: medium` 的 default 規則，只套用 opencode 與 Command Code 的上游名。
- 家目錄在本機磁碟的機器（Oracle、Mac）改檔會熱載入，進行中的串流與非串流請求都會照常完成，所以不必等 review 佇列清空再改。
- NFS 家目錄的 fleet gateway（mazu、cthulhu、athena、valkyrie、Zeus 兩帳號）不會熱載入，在該主機本機寫檔也不會觸發；log 也沒有 `config_reload` 行。逐台處理：用 `ss` 確認該 port 無 established 連線，再 `systemctl --user restart deepseek-gateway.service`，最後用帶 session header 的實際 completion 驗證。
- 要看實際轉發內容，另起一份 `cli-proxy-api -local-model -config <scratch>`，`base-url` 指向本機 echo server。

## Review 排很久與 job 吞吐量

- 主機負載不是指標，跑滿時 load 仍接近 0。查 `review_jobs` 的等待與執行時間，依 status 加總執行分鐘。瓶頸通常是 `workers.max_review_jobs` 乘上每個 job 的模型時間；新 push 取消的 job 與逾時失敗的 job 可以吃掉一半槽位時間。
- job 內的 `ocr.concurrency: 4` 已吃滿，但單一 item 內部是串行（大檔約 20–40 次往返），加大 item 平行度縮不短最長的 item。
- `max_review_jobs` 從 4 調到 8。`ocr.concurrency` 維持 4，所以模型請求最多 32 個同時進行。調整前的實測：調成 4 之後的 77 個 job 都沒有排隊；調成 4 之前的 271 個 job，平均等 10 分鐘，最久等了 150 分鐘。
- 同時跑 2 個 review 時 CPU 大量閒置。service cgroup 的 `memory.peak` 是 448 MB，每個 OCR 程序約 75 MB，MemoryMax 是 5 GB，所以 RAM 不是限制。
- Gateway 用 round-robin 搭配 1 小時的 session affinity，在 5 個 priority 0 的來源之間分流（opencode-1/2、command-code-1/2/3）；另有 3 個 priority -1 的備援來源（nvidia-nim、openrouter、amd-radeon），出錯的來源會冷卻 60 秒。
- 如果開始出現 429 或 review 變慢，退回 4。
- **調到 8 後 job 失敗，錯誤是 `OCR output is not valid JSON: Unexpected end` 或 `git: unable to create thread: Resource temporarily unavailable`。** 原因是 systemd `TasksMax=64`（unit 第 21 行；repo 的 `deploy/swear-review.service` 也是 64）。cgroup 的 pids 會計入執行緒，node、OCR（Go）與 git 的執行緒加總很快超過 64；`pids.events` 會記到 max。
- 即時修正：`sudo systemctl set-property swear-review.service TasksMax=512`，不需重啟，會寫入 `/etc/systemd/system.control/.../50-TasksMax.conf`。repo unit 與 `/etc/systemd/system/swear-review.service` 都應為 `TasksMax=512`。
- Oracle 的部署方式：`/opt/swear-review/app` 是 git checkout。在 `~/sr-build-<sha>` 開 worktree 做 build 與測試，再 rsync `dist/`。
- 量測方法：job 執行中讀 `workspaces/job-N/ocr-home/.opencodereview/sessions/*/*.jsonl`，依 `filePath`／`taskType` 加總 `llm_response.duration_ms` 與 `usage`。Gateway 延遲看 `~/.local/log/deepseek-gateway.log` 的 gin 行（35001 現為 `cli-proxy-api`，`/status` 回 404）。

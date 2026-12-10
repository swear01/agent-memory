---
title: Swear Review OCR 升級時的 contract fixture 擷取方法與陷阱
scope: projects/swear-review
project: swear-review
status: active
created: 2026-10-20
updated: 2026-12-11
tags: [swear-review, ocr, open-code-review, fixtures, upgrade, gateway]
source_refs:
  - https://github.com/swear01/swear-review/pull/11
---

- **升 OCR 後啟動報 `tools_file` validation 或假裝 YAML 已切版本。** 1.13.8 移除 `--tools`，目前 adapter 拒絕舊工具檔欄位，部署前移除 prod `ocr.tools_file`。Oracle 的 `ocr.version` 只是標籤；核實 PATH 的 `/usr/local/bin/ocr` 及服務 startup log。1.13.13 process native 名稱 `opencodereview`，CLI 還是 `ocr`。Unknown JSON 如 groups/retry_report/thinking 不自行當 contract break；驗 status、coverage、classification、run_failure。
- **抓 fixture 看到 404 或 MissingSessionID。** 用 `npm install --prefix <scratch> @alibaba-group/open-code-review@<ver>`，platform binary 由 optionalDependencies 裝。沿 runner 的隔離 HOME、`OCR_NO_UPDATE=1`、`--concurrency 1 --format json --audience agent --timeout 15` 和本機 gateway；`OCR_USE_ANTHROPIC=false` 避免把 `/v1/messages` 接到 OpenAI 路徑。本機 gateway 依現行設定帶 session header；清理 fixture comments／code／thinking 及私人資訊。
- **Cancelled 沒有 JSON、partial 變成全 failed。** 只向 native child 送一次 SIGTERM，group SIGTERM 可能由 shim 再送一次而丟 stdout。Partial 用三個可拆 group 的獨立目錄；1.13.13 的 50K budget 在 dispatch 前全失敗，120K 可作 fixture 起點。Failed 用本機 500 stub、skipped 用純 README 改動。1.13.12 起 complete／skipped／budget-only partial exit 0，failed／quota／cancelled exit 1；先解析 stdout，不能從 RC 單獨判定所有 groups。
- **服務看似 idle 或 health 綠就報完成。** 在 Oracle 用唯讀 DB 確認 `review_jobs`／`review_runs` 無 queued/running，檢查 OCR 程序，累計 metrics 不能代替。保留 OCR 全域目錄、app dist、config 和適當 DB 備份，再升級 build/runtime，核 startup 及 health/ready。用 open PR 的真實 full review 核版本、terminal coverage 和結果；已合併 PR 上指令不建立 job。Rollback 同時復原 binary、app revision/dist 與 config，重啟後再驗。
- **忙碌時段等不到佇列空檔就想直接裝。** 先用 `npm install --prefix <scratch>` 裝新版做回歸重播，不碰 `/usr/local/bin/ocr`；之後用一支遠端腳本迴圈等「DB 無非終態 job 且無 `opencodereview review` 程序」，再 `sudo npm install -g @alibaba-group/open-code-review@<ver>`、改 `ocr.version`、再等一次空檔才重啟（2026-12-11 1.14.11 實測，約 10 分鐘內等到）。備份在 `/opt/swear-review/data/backup-pre-ocr1411-20261210T182754Z`（舊套件 tgz、config、DB、app dist、重播 JSON）。

[原始紀錄](https://github.com/swear01/agent-memory/blob/9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e/projects/swear-review/ocr-upgrade-fixture-capture.md)

- **大 PR review item timeout／compression exhausted。** 先查逐 item manifest、部署版本、工具與 `code_search` 回應尺寸，再確認 gateway 獨立 inference 和精確 PR head。1.13.13 曾成功處理 #288 的兩個大項目，單一樣本不足以保證其它 PR。舊 v1.12.9 的自訂 tools file 已退役。check 綠只證明 review 執行範圍，另讀實際 findings。
- **小 diff 也報 `file review exhausted its task deadline (--timeout)`。** 不要先歸因於檔案大。OCR 1.13.13 的每 group 期限是 `--timeout × MAX_REVIEW_ROUNDS`（`internal/agent/agent.go`；`--effort` low/medium/high = 1/2/3 輪，預設 medium），所以 `timeout_minutes: 15` 實際是 30 分鐘，內含 plan 與兩輪 main loop；改 `--effort low` 會把期限一併砍成 15 分鐘，要同時把 `--timeout` 調到 30。2026-12-07 hapi fork PR #76／#77：逾時的是 400–500 行的 Swift 檔（同 PR 1,719 行的檔案完成），單一 item 的 job 剛好跑 30 分鐘；同時段 gateway 全為 200。當日 live session 量到 `deepseek-flash` 約 80 tok/s，`plan_task` 每 group 約 200 秒且 4 個裡 3 個頂到 `MAX_COMPLETION_TOKENS` 16384，main loop 每輪 10–50 秒。失敗 job 的 session 隨 workspace 刪除，這段是由 live job、原始碼與 gateway log 推得，沒有該次 item 的逐輪紀錄。
  處置（swear-review PR #24）：`ocr.effort` 會傳給 `--effort`，schema 要求 `timeout_minutes` × 輪數小於 `hard_timeout_minutes`，否則啟動失敗。prod 自 2026-12-08 保留兩輪：`timeout_minutes: 30` + `hard_timeout_minutes: 70`、不設 effort（使用者決定，`effort: low` 只上線半天）。
  Review 時間主要是思考輸出：live job 的輸出字元約 87% 是 `reasoning_content`，`plan_task` 頂到 16384 就是想到上限。DeepSeek 的 `reasoning_effort` 只有 low／high／max，預設 high，medium 與 xhigh 對應 high（官方 API 文件）。經 gateway 實測（25 行 Swift、`max_tokens` 16000、每值 6 次）：不帶參數、medium、high 幾乎把 16000 全用在思考，low 約 4–8k；opencode 與 Command Code 兩組上游都理會這個參數。別用「最多五點」的小 prompt 測，各等級都只想幾百 token，會誤判成參數無效。
  CLIProxyAPI 8.0.53 對沒宣告 `thinking.levels` 的 openai-compatibility 模型會改寫值：`max`→`high`、`none`→`low`；`thinking: {"type":"disabled"}` 原樣轉發。由 gateway 指定就在 `requests.payload.default` 加規則（只在用戶端沒帶時補，`override` 會蓋掉用戶端的值）；`models[].name` 寫別名或上游模型名都匹配，寫上游名可只套特定 provider；家目錄在本機磁碟的機器（Oracle、Mac）改檔會熱載入，進行中的串流與非串流請求都照常完成（scratch 實測），所以不必等 review 佇列清空再改。NFS 家目錄的 fleet gateway（mazu、cthulhu、athena、valkyrie、Zeus 兩帳號）不會熱載入，在該主機本機寫檔也不觸發，log 沒有 `config_reload` 行；要逐台挑 `ss` 顯示該 port 無 established 連線時 `systemctl --user restart deepseek-gateway.service`，再用帶 session header 的實際 completion 驗證。規則的正本在 transfer_MAC 的 `config.template.json`（PR #119），全 fleet 自 2026-12-08 都有 `reasoning_effort: medium` 的 default 規則，只套 opencode 與 Command Code 的上游名。要看實際轉發內容，另起一份 `cli-proxy-api -local-model -config <scratch>`，`base-url` 指向本機 echo server。
- **重啟 Swear Review 後，進行中的 review 變 failed。** `recoverStaleJobs` 把 running 的 job 改回 queued，但 `workspaces/job-N/repo` 還在，重跑時 `git clone failed: destination path ... already exists`，job 幾秒內 failed，不會自動重審。重啟前先記下 running 的 PR，重啟後逐一重新留 `/swear-review`；別對使用者說「會自動重新排隊」。等佇列空再重啟在忙的時段等不到（2026-12-08 等了 110 分鐘沒空過）。
- **Review 排很久。** 主機負載不是指標（跑滿時 load 仍接近 0）。查 `review_jobs` 的等待與執行時間，依 status 加總執行分鐘：瓶頸是 `workers.max_review_jobs`（2026-12-08 由 2 調為 4）乘上每個 job 的模型時間，而且新 push 取消的 job 與逾時失敗的 job 可以吃掉一半槽位時間。job 內 `ocr.concurrency: 4` 已吃滿，但單一 item 內部串行（大檔 20–40 次往返），加 item 平行度縮不短最長的 item；同時 5 條請求每條仍約 76 tok/s，gateway 24 小時無 429。
- **2026-12-10 將 `max_review_jobs` 從 4 調到 8。** `ocr.concurrency` 維持 4，所以模型請求最多 32 個同時進行。調整前的實測：
  - 調成 4 之後的 77 個 job 都沒有排隊；調成 4 之前的 271 個 job，平均要等 10 分鐘，最久等了 150 分鐘。
  - 同時跑 2 個 review 時，CPU 有 97.5% 閒置。service cgroup 的 `memory.peak` 是 448 MB，每個 OCR 程序約 75 MB，systemd 的 MemoryMax 是 5 GB，所以 RAM 不是限制。
  - gateway（CLIProxyAPI）用 round-robin 搭配 1 小時的 session affinity，在 5 個 priority 0 的來源之間分流（opencode-1/2、command-code-1/2/3）；另有 3 個 priority -1 的備援來源（nvidia-nim、openrouter、amd-radeon），出錯的來源會冷卻 60 秒。12/8–12/10 共 10,102 個 200，沒有 429，各來源 1,500–2,500 次，所以 gateway 設定沒有改。
  - 設定備份在 `config.yaml.bak-pre-workers8-20261210T193952Z`，是在佇列清空後才重啟的，healthz/readyz 回 200。如果開始出現 429 或 review 變慢，就退回 4。
  - **調到 8 之後撞上 systemd `TasksMax=64`（unit 第 21 行，repo 的 `deploy/swear-review.service` 也是 64）。** cgroup 的 pids 會把執行緒一起算進去，所以 node、OCR（Go）和 git 的執行緒加總很快就超過 64。`pids.events` 記到 max 84 次，job 2385–2388 失敗，錯誤是 `OCR output is not valid JSON: Unexpected end`；job 2395 失敗，錯誤是 `git: unable to create thread: Resource temporarily unavailable`。用 `sudo systemctl set-property swear-review.service TasksMax=512` 即時改成 512，不需要重啟，會寫入 `/etc/systemd/system.control/.../50-TasksMax.conf`。之後 7 個 job 同時跑，pids 是 77/512。
- **重啟時被中斷的 job 不會自動恢復（app 的 bug，2026-12-10）。** `recoverStaleJobs` 會把 running 的 job 改回 queued，但不會清掉 `workspaces/job-N`，重跑時 `git clone` 會失敗，錯誤是 `destination path ... already exists`。重啟之後要對受影響的 PR 重新留 `/swear-review`。同一天 app 部署到 `adb63e2`（PR #25）；備份在 `dist.bak-pre-adb63e2-20261210T205938Z`，DB 在 `data/backup-pre-adb63e2-20261210T205938Z.db`。
  量測方法：job 執行中讀 `workspaces/job-N/ocr-home/.opencodereview/sessions/*/*.jsonl`，依 `filePath`／`taskType` 加總 `llm_response.duration_ms` 與 `usage`；gateway 延遲看 `~/.local/log/deepseek-gateway.log` 的 gin 行（35001 現為 `cli-proxy-api`，`/status` 回 404）。

[合併來源](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/projects/swear-review/ocr-large-pr-recovery.md)

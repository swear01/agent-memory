---
title: DVLab monitoring dashboard deploy and PR review
scope: projects/dvlab-mis
status: active
updated: 2026-12-21
---

- Dashboard `DVLab-NTU/dvlab-dashboard` 合併後直接部署並讀回，不必再問使用者（2026-12-11 使用者授權）。以 checkout owner 執行 `ssh su_zeus 'cd /opt/dvlab-dashboard && git pull --ff-only'`，核對 Zeus LAN/VPN URL `http://192.168.1.201/`。一般 SSH 帳號遇 dubious ownership 時，勿用全域 `safe.directory` 跳過，否則檔案可能留下錯 owner。靜態檔案立即生效，改 `config.env` 或 NGINX template 才處理服務設定。
- 查 repo 現行 review/CI。Codex `@codex review` 曾回傳 review commit 收據，須和最新 head 一致。先前 Gemini／Swear Review 未回應，當時無 CI。
- Glances 部分逾時（PR #28）：先查 `detail.json` 的 `generated`、`status` 和 `errors`。個別 endpoint 失敗時缺欄為 null，沒有任何有效資料才標監控不可達。NIS 故障演練時曾有 `processlist` 等查詢可能受帳號解析拖累；只看 Dashboard 不足以判定斷線。不要在共用主機重演斷線，使用 `python3 -m unittest discover tests` 的假 agent。
- `nobody` 歸戶（PR #29）：五台 NVIDIA Linux 主機另裝 `scripts/workload-owners.py` 至 `/usr/local/sbin/dvlab-workload-owners`（root:root 0755），不隨 Glances 更新。只在 SSH 收集時比對 systemd cgroup、AIG 容器及唯一的附著 Docker CLI 帳號；標的是當下工作提交者，不是歷史建立者。沒對到用戶的容器顯示 Docker，Zeus 的共享 OpenVPN 服務獨立標示，程序在兩輪取樣間退出時可能保留原 UID 名稱。查驗時要對照正式 `detail.json`、工作程序與 helper 的 PID，不能把所有 `nobody` 都視為同一使用者。
- 本機預覽由 production 取 `usage.json`、`detail.json`、`localusage.json`、`overview.json` 放進 gitignored `web/`，在該處 `python3 -m http.server`。
- Storage 用 CSS subgrid 對齊每台第 N 顆磁碟，`grid-row: span 1+maxDisks`、`grid-template-rows: subgrid`，間距放 padding 以收合空 track。Per-owner bar 的 `min-width` 會讓多 owner 的 bar 溢出。Overview／Storage 共用 `web/common.js` 的 `nfsTiles()`。
- NGINX 安全更新應以 Ubuntu 套件版號核對公告，`nginx -v` 只顯示 upstream 版號。核對 master/workers 的執行檔、`nginx -t`、`dpkg --audit`、Dashboard HTTP/HTTPS 與 JSON，以及同機 Valkyrie gateway 的 HTTPS。
- 收集帳號（zeus 的 swear02）SSH 不進 inari 與 utux（publickey denied），所以 macOS 專屬數值要走 Glances：在 agent 的 conf 加 `[amp_*]`（不設 regex、`command=` 單一指令），收集程式讀 `/api/4/amps` 的 `result`。2026-11-30 記憶體壓力即如此（PR #14）；改 conf 後 inari 的 LaunchDaemon 要帶 `-C` 重啟才生效。此 repo 的 `/swear-review` 兩次都無回應，直接用 `@codex review`，並等 `codex-review-state` 的 status 變 completed。
- 記憶體口徑：整機 `mem_pct`/`mem_used` 是 Glances 的 total − available，已含 tmpfs `/tmp`（Shmem 不算 available）。每人／每程序原本加總 RSS，fork 出的 EDA worker 共用頁會重複計（2026-11-30 mazu swear01 顯示 115.8%，整機才 70.4%）；Glances 的 `shared` 欄抓不到 fork 共用頁。PR #18 改用 PSS：Linux agent 以 root 跑 `[amp_pss]`（`/opt/glances-venv/dvlab-pss.sh`，讀 `/proc/*/smaps_rollup`，refresh 30s，mazu 一次約 0.39s sys），收集程式優先用 PSS、缺 AMP 時退回 RSS。驗證：每人數值不超過整機。
- Linux agent 用 `ssh su_zeus 'cat /opt/dvlab-dashboard/deploy-glances-agent.sh' | ssh su_<host> 'sudo bash'` 重裝；utux 用 `ssh utux`、inari 用 `ssh inari`（Mac 走 macOS 腳本，`launchctl kickstart -k system/tw.dvlab.glances`），兩者帳號皆 sudo NOPASSWD。部署腳本的 `pip install` 不會升級既有 venv，統一版本要 `sudo /opt/glances-venv/bin/pip install --upgrade 'glances[web]'` 再重啟；2026-11-30 七台統一為 4.5.9。
- CPU 拓撲（PR #22）：收集程式經 SSH 讀 `thread_siblings_list` 產生 `topo`（每顆實體核心的邏輯核心），`phys` 取 Glances `/api/4/core`。SSH 拿不到（含逾時）時改用 agent 的 `[amp_cputopo]`（`lscpu -p`，PR #30，2026-12-21 六台 Linux 都已啟用），utux 因此正確顯示 6 核雙緒加 8 核單緒；inari 沒有 SMT，`topo` 為 null 是正常的。只加一個 AMP 時不必重跑 installer：在 `/opt/glances-venv/dvlab-glances.conf` 附加區段再 `systemctl restart glances-web`。重啟後第一輪 AMP 結果為 null，要等幾十秒再加一次 cron 才會出現在 `detail.json`。Glances 會以逗號切開 `command=`，指令裡不能有逗號。

[原始紀錄](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/projects/dvlab-mis/monitoring-dashboard-deploy-and-review.md)
- inari（M1、macOS 26.6.2）每程序 GPU：`powermetrics --show-process-gpu` 與 `TASK_POWER_INFO_V2.task_gpu_utilisation` 在實際負載下恆為 0，`proc_pid_rusage` V6 沒有 GPU time 欄位，都不要用。GPU time 讀 `ioreg -r -c AGXDeviceUserClient -d 1 -l -w0`：以 `IOUserClientCreator` 的 PID 歸戶，加總 `AppUsage[].accumulatedGPUTime`（ns，免 root）；若 client 有頂層 `accumulatedGPUTime` 就只取頂層，不可疊加。queue 釋放後該筆會消失，總和倒退，差分要逐筆處理或重設基準。GPU 記憶體用 `task_name_for_pid` + `TASK_VM_INFO` 的 `ledger_tag_graphics_footprint`，先檢查 count；一般帳號只讀得到自己的程序，root 幾乎全可讀。inari 無開發工具，測試程式在 Mac 編好再 scp。2026-12-21 以受控 Metal 負載驗證。
- iGPU 監控（PR #25–#27，2026-12-21 上線）：inari、utux 的 GPU 都走 agent AMP（`applegpu`、`applegpuproc`、`intelgpu`），JSON 以 `unified: true` 標示共用記憶體。使用率拿不到時留白，不報 0%。inari 只更新 AMP 時，改 `/opt/glances-venv/dvlab-glances.conf` 後 `kickstart` 即可，不必重跑整支 installer。agent 重啟後第一筆的 CPU 可能是 0% 而各核心 100%，下一輪再判讀。
- utux（UHD 770、i915）GPU 負載測試不要用 `gltestsrc ! fakesink sync=false`：指令會無限堆積，2026-12-21 因此觸發 GPU hang 與 rcs0 reset（自行恢復）。改用 `framerate=60/1 ! gldownload ! video/x-raw ! fakesink sync=true` 加 `timeout`；不加 `gldownload` 時指令不會真的送到 GPU，讀數恆為 0。

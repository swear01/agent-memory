---
title: DVLab Glances 監控數值與收集陷阱
scope: projects/dvlab-mis
project: dvlab-mis
status: active
created: 2026-11-30
updated: 2026-12-22
tags: [glances, monitoring, memory, pss, cpu-topology, nobody, dvlab-mis]
---

- **Glances 部分 endpoint 逾時。** 先查 `detail.json` 的 `generated`、`status` 和 `errors`。個別 endpoint 失敗時缺欄為 null；沒有任何有效資料時才標監控不可達。只看 Dashboard 不足以判定斷線。
- NIS 故障演練時，曾見 `processlist` 等查詢可能受帳號解析拖累。不要在共用主機重演斷線，改用 `python3 -m unittest discover tests` 的假 agent。
- **程序顯示成 `nobody`。** 五台 NVIDIA Linux 主機另裝 `scripts/workload-owners.py` 至 `/usr/local/sbin/dvlab-workload-owners`（root:root 0755），不隨 Glances 更新。它只在 SSH 收集時比對 systemd cgroup、AIG 容器及唯一的附著 Docker CLI 帳號。標的是當下工作的提交者，不是歷史建立者。
- 對不到用戶的容器顯示為 Docker；Zeus 的共享 OpenVPN 服務獨立標示。程序在兩輪取樣間退出時，可能保留原 UID 名稱。查驗時對照正式 `detail.json`、工作程序與 helper 的 PID，不要把所有 `nobody` 視為同一使用者。
- **每人記憶體加總超過整機。** 原本加總 RSS，fork 出的 EDA worker 共用頁會重複計入（例：mazu swear01 曾顯示 115.8%，整機只有 70.4%）。Glances 的 `shared` 欄抓不到 fork 共用頁。
- **改用 PSS。** Linux agent 以 root 跑 `[amp_pss]`（`/opt/glances-venv/dvlab-pss.sh`，讀 `/proc/*/smaps_rollup`，refresh 30s，mazu 一次約 0.39s sys）。收集程式優先用 PSS，缺 AMP 時退回 RSS。驗證方式：每人數值不超過整機。
- **整機記憶體口徑。** `mem_pct`／`mem_used` 是 Glances 的 total − available，已含 tmpfs `/tmp`（Shmem 不算 available）。
- **收集帳號不能 SSH 進 inari。** 收集帳號（zeus 的 swear02）不能 SSH 進 inari（utux 可以），所以 macOS 專屬數值要走 Glances。在 agent 的 conf 加 `[amp_*]`（不設 regex，`command=` 為單一指令），收集程式讀 `/api/4/amps` 的 `result`。例：記憶體壓力即用此方式取得。
- 改 conf 後，inari 的 LaunchDaemon 要帶 `-C` 重啟才生效。Glances 會以逗號切開 `command=`，指令裡不能有逗號。
- **只加一個 AMP。** 不必重跑 installer。在 `/opt/glances-venv/dvlab-glances.conf` 附加區段，再 `systemctl restart glances-web`。重啟後第一輪 AMP 結果為 null；要等幾十秒，再跑一次 cron，數值才會出現在 `detail.json`。
- **CPU 拓撲。** 收集程式經 SSH 讀 `thread_siblings_list` 產生 `topo`（每顆實體核心的邏輯核心），`phys` 取 Glances `/api/4/core`。SSH 拿不到（含逾時）時，改用 agent 的 `[amp_cputopo]`（`lscpu -p`）。utux 的正確顯示為 6 核雙緒加 8 核單緒。inari 沒有 SMT，`topo` 為 null 是正常的。

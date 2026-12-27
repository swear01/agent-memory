---
title: Glances 監控數值與收集陷阱
scope: tools/observability
status: active
created: 2026-11-30
updated: 2026-12-28
tags: [glances, monitoring, memory, pss, cpu-topology, nobody]
---

# Glances 監控數值與收集陷阱

情境：用收集程式讀多台主機的 Glances web API，做成自己的儀表板。

- `processlist` 等查詢可能受帳號解析（NIS、LDAP）拖累。不要在共用主機上重演斷線來測，改用假 agent。
- **程序顯示成 `nobody`。** Glances 本身對不到帳號時，可在收集端比對 systemd cgroup、容器及附著的 Docker CLI 帳號。標的是當下工作的提交者，不是歷史建立者。
- 對不到用戶的容器顯示為 Docker；共享系統服務獨立標示。程序在兩輪取樣間退出時，可能保留原 UID 名稱。查驗時對照收集結果、工作程序的 PID，不要把所有 `nobody` 視為同一使用者。
- **每人記憶體加總超過整機。** 加總 RSS 會重複計入 fork 共用頁，而 Glances 的 `shared` 欄抓不到 fork 共用頁。
- **改用 PSS。** 用自訂 AMP（`[amp_pss]`，讀 `/proc/*/smaps_rollup`，需要能讀所有程序的權限，refresh 30s，一次約 0.39s sys）。收集程式優先用 PSS，缺 AMP 時退回 RSS。驗證方式：每人數值不超過整機。
- **整機記憶體口徑。** `mem_pct`／`mem_used` 是 Glances 的 total − available，已含 tmpfs `/tmp`（Shmem 不算 available）。
- **SSH 收集拿不到的數值走 Glances AMP。** 例如 macOS 專屬的記憶體壓力：在 agent 的 conf 加 `[amp_*]`（不設 regex，`command=` 為單一指令），收集程式讀 `/api/4/amps` 的 `result`。
- 改 conf 後，macOS 的 LaunchDaemon 要帶 `-C` 重啟才生效。Glances 會以逗號切開 `command=`，指令裡不能有逗號。
- **只加一個 AMP。** 在 Glances conf 附加區段，再重啟 Glances 服務。重啟後第一輪 AMP 結果為 null；要等幾十秒，下一次收集才有數值。
- **CPU 拓撲。** 收集程式經 SSH 讀 `thread_siblings_list` 產生 `topo`（每顆實體核心的邏輯核心），`phys` 取 Glances `/api/4/core`。SSH 拿不到（含逾時）時，改用 agent 的 `[amp_cputopo]`（`lscpu -p`）。混合架構 CPU 會同時出現雙緒與單緒核心。沒有 SMT 的機器 `topo` 為 null 是正常的。
- **系統碟在合併清單中消失。** Glances 回報根掛載點，lsblk 卻回報同一裝置的 bind-mount 路徑，用 mountpoint 字串 join 會落空。改用裝置名稱對應，並允許一對多掛載（修正後未驗證）；裝置名稱可能隨開機改變，不能當永久 ID。
- **Glances 5 的 REST API。** 路徑改為 `/api/5`，舊路徑回 404。清單型 endpoint（`fs`、`amps`、`processlist`、`percpu`、`gpu`、`diskio`）包成 `{"data": [...]}`，收集端用到的欄位名不變；plugin 尚未更新時回 `null`。per-core 使用率不再含 iowait（整機 `quicklook.cpu` 一直不含）。綁 loopback 時只接受 localhost 的 Host；綁 LAN 位址時預設不過濾、不限速。AMP 設定照舊可用。

私人細節：用 `qmd.sh --private` 搜尋「Dashboard 部署」。

---
title: cthulhu 2026-12-02 凌晨因 innovus 吃滿記憶體卡死約 85 分鐘
scope: machines/cthulhu
machine: cthulhu
status: active
updated: 2026-12-02
---

- 經過：01:52 earlyoom（`-m 5 -s 100`）開始對 innovus（PID 1271292，RSS 38G，`x_flow.tcl`）送 SIGTERM，每 10 秒一次；innovus 一直不退出（`process_mrelease ... Invalid argument`、`did not exit`），earlyoom 也從沒送過 SIGKILL。系統在 01:56–02:12、02:20–03:20 兩段卡死，journald 和 timesyncd 都因 watchdog 逾時被砍。直到 03:20:42 kernel OOM killer 砍掉 innovus 才恢復。主機沒有重開（uptime 從 11/19 起算）。
- 判斷：earlyoom 預設等可用記憶體降到 SIGTERM 門檻的一半才送 SIGKILL；系統在那之前就卡在 reclaim 動不了。swap 只有 2G 而且滿了，`/tmp` tmpfs 約 27G 又無法回收，讓情況更糟。
- 只有 swear01 的帳號讀不到系統日誌；要看 kernel 和 earlyoom 的紀錄，用 `ssh su_cthulhu`（swear02，有 sudo），`sudo -n journalctl -k` / `-u earlyoom`。
- 相關：[[scratch-lifecycle]]（/tmp 累積）。

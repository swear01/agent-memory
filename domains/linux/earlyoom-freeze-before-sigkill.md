---
title: 裝了 earlyoom 主機仍卡死、SSH 停在 banner：等不到 SIGKILL，或一直砍小程序，沒碰吃記憶體的 worker
scope: domains/linux
status: active
updated: 2026-12-28
tags: [earlyoom, oom, swap, tmpfs, innovus]
---

- 一直對同一個程序送 SIGTERM 卻不退出，紀錄有 `process_mrelease ... Invalid argument`、`did not exit`：預設要降到 SIGTERM 門檻的一半才送 SIGKILL，系統在那之前就卡在 reclaim。可用 `-m <TERM 百分比>,<KILL 百分比>` 提早（效果未驗證）。
- ping 有回、TCP 連得上，但 SSH 停在 banner。用 `journalctl -b -1 -u earlyoom` 統計送訊號的對象：案例共 634 次，`sleep` 占 391 次，各占 3 GiB 以上的平行 worker 一次都沒被選到。earlyoom 預設依 OOM 分數排序，小程序可能排在前面，而 worker 的 comm 不在 `--prefer`。跑一種新的大量平行工具時把它的 comm 加進去（效果未驗證）。
- `--avoid` 只影響 earlyoom，kernel OOM killer 不看它。受保護的服務若帶正的 `oom_score_adj`，反而更容易被 kernel 砍。
- 惡化因素：`/tmp` 是 tmpfs，裡面的大量檔案無法回收。大型暫存檔不要放 tmpfs。
- 更根本的做法是替整批工作設共用的 cgroup 上限，見 [user slice 記憶體上限](../../tools/systemd/user-slice-memory-limits.md)。

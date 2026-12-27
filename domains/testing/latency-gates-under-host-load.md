---
title: 固定毫秒上限的效能測試在忙碌主機上失敗：分辨負載與真正退步
scope: domains/testing
status: active
updated: 2026-12-28
tags: [testing, benchmark, latency, flaky, ci, parallel-agents]
---

**症狀：** 上限 50 ms 的測試，同一份程式碼量到 16 到 265 ms。多個 agent 同時跑重建置時幾乎必敗，CI 接在一長串測試後面也會失敗。

- 同時看工作量指標（候選數、輸出數、索引大小）。工作量沒變、只有時間變長，多半是負載；在安靜的主機上獨占跑一次確認（曾有 CI 64 ms、獨占 19 ms）。
- 記憶體上限超標不是負載造成的，是資料真的變多。
- 用跨 worktree 的 semaphore 限制重工作，量效能時一次拿走全部的槽。已拿著全部槽時，裡面的指令不要再包一層同樣的 semaphore。
- 判斷「安靜了沒」看實際的 Java 或測試程序。把閒置的 agent 程序也算進去，或把 load 門檻訂太低，會一直等不到。

**不要做的事：** 放寬上限、加自動重試、反覆抽到綠為止。這些會蓋掉真正的退步。

私人細節：用 `qmd.sh --private` 搜尋「相容模組 效能門檻」。

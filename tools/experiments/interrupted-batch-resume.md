---
title: 批次實驗中斷後：用 boot_id 分辨重開機，只數行數會算錯進度
scope: tools/experiments
status: active
updated: 2026-12-28
tags: [experiments, resume, benchmark, timeout, provenance]
---

執行工具只回報 `aborted` 或 `Unknown process id` 時，查主機開機時間與 `boot_id`、launcher 和它的子程序、結束記錄檔。重開機後 systemd unit 顯示 inactive 或不存在，不能證明中斷前已完成。沒有退出碼就記為未知。比對主機身分用穩定欄位，不要用會隨開機改變的 `MemTotal`。

- 換了主機或重開機後補跑的案例，不能和原來的當成配對計時。
- 數進度要按狀態分開數，並直接查停止標記。紀錄檔可能把「因停止而未啟動」也寫成一行，只數行數會算成已完成。主機重開機後狀態檔可能一直寫著 `running`，靠 `boot_id` 分辨。
- 單題的 native crash 記為該題 INVALID，其他題繼續；官方答案不符、來源 hash 改變、基礎設施錯誤才停止派題。一次 303 題的執行因一題 SIGSEGV 停在 129 題，只能全部重跑。事後才改停止規則就要另開版本並重新登記，不能回頭改已經停掉的那批。

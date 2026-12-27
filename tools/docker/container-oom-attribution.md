---
title: 容器批次實驗：記憶體耗盡要算誰的，怎麼標記才不會誤判
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, cgroup, oom, OOMKilled, memory.events, pids.peak, exit-137, benchmark]
---

# 容器批次實驗的記憶體耗盡判定

適用：在有記憶體上限的容器裡跑別人（例如 LLM agent）寫的程式，要分開「受測程式的結果」和「基礎設施故障」。

## 仍算基礎設施錯誤的情況

- 受測程式自己吃光記憶體（`memory.events` 的 `oom` 不為 0）算它的結果，不停整批；剔除該題會讓寫出吃記憶體程式的一方得利。當基礎設施錯誤的是：容器死亡、限制值和設定不符、`pids.events` 的 `max` 增加、`docker exec` 無法啟動。

## 標記單次呼叫

- Docker 的 `OOMKilled` 一旦成立就不會清掉，之後因逾時被 SIGKILL 的呼叫會被誤標。
- 兩個條件都要成立：這次呼叫前後 `oom_kill` 有增加，**而且**結束碼是 137 或 -9。
- 被 OOM 終止的程式可能什麼都沒印，只找 `MemoryError`、`Cannot allocate memory` 會漏掉；只看 cgroup 計數又會漏掉程式自己接住的配置失敗。兩種都要記。
- 讀不到計數時記成「無法讀取」並繼續。
- 程序數峰值看 `pids.peak`，需要 Linux 6.1 以上；5.19 是 `memory.peak`。

## 開跑前核對實際限制

- 把開發時的小容器設定（1 CPU、512 MiB、32 pids）帶進正式批次，會出現大量 `OCI runtime exec failed`，整批作廢。
相關：[工具呼叫失敗，包裝程式卻 exit 0](exec-unfinished-tool-calls.md)、[swap 限制在 daemon-reload 後失效](swap-limit-lost-after-daemon-reload.md)

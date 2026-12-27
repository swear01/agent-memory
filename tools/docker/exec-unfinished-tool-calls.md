---
title: 容器內工具呼叫失敗，包裝程式卻 exit 0
scope: tools/docker
status: active
updated: 2026-12-28
tags: [docker, cgroup, exit-code, OCI]
---

# 容器內工具呼叫失敗，包裝程式卻 exit 0

適用：程式在 Docker 容器裡代跑一連串工具（例如 LLM agent 的 `docker exec`），出現過早停止、逾時或重複失敗。

- Python 包裝程式可能 exit 0，卻把下層執行檔的資源錯誤轉印到 stdout。同時看文字輸出與 stderr。
- 核對 `docker exec` 是否真的啟動了程序，以及執行前後 cgroup 的 `pids.events`、`memory.events` 和實際 cpuset。
- 判斷某次呼叫是不是被 OOM 終止，見 [記憶體耗盡判定](container-oom-attribution.md)。
- OCI 在啟動前就失敗時，產物檔可能只存到診斷文字。保留原始紀錄，先排除基礎設施錯誤，再解讀結果品質。

私人細節：用 qmd.sh --private 搜尋「docker exec 批次證據」

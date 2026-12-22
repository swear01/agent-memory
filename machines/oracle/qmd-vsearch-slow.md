---
title: Oracle：QMD 逾時改用 BM25，重運算移到遠端
scope: machines/oracle
project: agent-memory
status: active
confidence: high
evidence: QMD 2.8.3 的 vectorSearchQuery；2026-12-22 透過 shared-memory wrapper 驗證搜尋結果與模型檔案存取。
created: 2026-10-22
updated: 2026-12-22
tags:
  - qmd
  - oracle
  - performance
  - android
  - gradle
  - resources
---

# Oracle：QMD 逾時改用 BM25，重運算移到遠端

## 無 GPU 時的 QMD 搜尋與更新

Oracle 上 QMD 查詢逾時，先用 shared-memory 的 `$Q search "關鍵字" -c memory`。原版 QMD 2.8.3 的 `vsearch` 也會跑 1.7B 查詢擴寫，只跳過 rerank 或停止文件 embedding 都不能避免這一步。

- 本機 `~/.local/bin/qmd` 把 `query`、`vsearch` 轉成 BM25 全文搜尋。結構化查詢優先取第一個非空的 `lex:`，否則把第一個搜尋子句當關鍵字。`vec:` 不代表真的做了向量搜尋。需要語意搜尋時優先用 GPU 主機；明確需要本機原生行為才單次加 `QMD_ALLOW_MODELS=1`。
- 寫入記憶後只跑 `$Q update`，再用 `$Q search` 查新內容。看到 pending 不必補向量；`qmd: embedding disabled on this CPU host.`（exit 2）是預期的保護，不要重試或刪索引。
- 若又逾時，先用 `command -v qmd` 確認啟動腳本未被其他安裝取代。`$Q query "qmd timeout embedding" -c memory` 應在 stderr 顯示 `→ BM25 search`，結果應與相同關鍵字的 `$Q search` 一致。

## 索引設定：漏掉 shared-memory 前綴

- Oracle 用 `shared-memory` skill 的 config/cache/model 前綴。漏前綴出現 `No collections` 時，不要往預設 index 新增 collection。
- 漏前綴的 `qmd update` 不報錯，只會更新空的預設 index，所以新筆記搜不到。
- 現在 `~/.config/qmd` 與 `~/.cache/qmd` 是 symlink，指向 `/var/tmp/qmd-memory-<host>/{config,cache}/qmd`。舊的空目錄備份在 `~/.qmd-default-backup-20261201`。裸 `qmd search swear-review` 也會走正式 index。
- 如果 symlink 不見了，就重建 symlink，不要另建 collection。

## 搬移索引與 snapshot

- Mac 和 Oracle 用同一個 embeddinggemma-300M URI 與 bytes。實際 `models.embed` 設定可以覆蓋環境變數。
- 來源用只含應分享 collections 的 quiescent index，不混入其他本機 collections。目的端以 repo 內容重新 update，再驗 memory 文件、vectors 與 pending。全索引 pending 可能包含其他 collections，不等於 memory 全部待補。通用規則見 [通用 snapshot 規則](../../domains/llm-inference/qmd-snapshot-portability.md)。
- 無法 SSH 到 Mac 時，曾用 Tailscale file 送已停寫的 SQLite。接收端出現 access denied 時，核對 Tailscale operator，再執行 `tailscale file get`。
- 安裝前確認沒有 writer，並保存舊 index set。來源主檔與 WAL/SHM 不可混配。裝入後依本機路徑驗一次 update 與 retrieval。
- 舊快照的副本不與活 DB 共用。不要在 Oracle 重跑全部向量來當作修復。

## 重運算與 Android build 移到遠端

- Oracle（hostname `swever`）是 aarch64、2 vCPU、11 GB RAM，同時跑 Vaultwarden、swear-review、cloudflared 和多個 HAPI session，load average 常在 3～4 以上。
- 實測時在這台跑完整 `qmd embed -c memory`，CPU 吃到 135%，跑 20 分鐘仍未完成，並和其他 session 的 vitest 搶 CPU，最後手動停掉。
- Oracle 沒有 Android SDK（`ANDROID_HOME` 未設，也找不到 SDK 目錄）。Docker 裡只剩 vaultwarden container。
- Android 專案（例如 gpt-voice-input）靠 GitHub CI 跑單元測試、lint、assembleDebug，不在 oracle 上安裝 SDK。
- 使用者偏好：這台限制多，Android build/test 與重運算改到遠端跑。

---
title: oracle 資源小：QMD vsearch 慢與重運算移到遠端
scope: machines/oracle
project: agent-memory
status: active
confidence: high
evidence: 2026-10-22 在 oracle（Neoverse-N1 2 vCPU、11 GB、qmd 2.8.3、CPU-only llama.cpp）上分階段計時，並讀過 dist/store.js 的 vectorSearchQuery 和 dist/llm.js 的 expandQuery。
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

# oracle 資源小：QMD vsearch 慢與重運算移到遠端

## vsearch 慢：卡在 CPU query expansion

- Oracle 上 `qmd vsearch` 慢，主因是 1.7B query expansion，不是向量比對。QMD 2.8.3 會先跑 1.7B expansion，再對原始和 vec/hyde 變體依序 embed，最後才比對 sqlite-vec。CLI 名稱和向量比對耗時都不能解釋整個 query latency。
- Expansion 沒成功就不會留下 cache，下次 timeout 重試仍要重算。
- SwairM5 的 2.9.0 本機 `vectorSearchQuery` 仍有這個 expansion。
- 明確關鍵字用 `qmd search -c memory`，在 Oracle 是秒級，不需要 embedding。
- 需要 pure authored vector 時用 `qmd query 'vec: <查詢>' --no-rerank`，可避開 expansion；但短中文問題仍可能排序差。
- 在 oracle 寫入記憶後只跑 `qmd update`，`qmd search`（BM25）立即就搜得到。Oracle 冷啟 embed 有成本，完整 hybrid 查詢用有 GPU 的 Mac。大批 embed 交給 GPU 主機。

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

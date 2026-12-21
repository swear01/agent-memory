---
title: mazu 的正式 HAPI Codex 啟動入口與 NFS 冷啟動
scope: tools/hapi
status: active
updated: 2026-12-22
tags: [hapi, codex, mazu, nfs, engine.sock, startup]
---

# mazu 的正式 HAPI Codex 啟動入口與 NFS 冷啟動

## 症狀與先看什麼

mazu 再出現 `engine.sock ENOENT` 或 `startup is still unconfirmed` 時，先依回報的 PID 確認原 session 是否仍在啟動，再檢查正式 Runner 的 launcher 與 `hapi-mazu-codex.socket`。修復後用 `spawn-peer --machine mazu --agent codex --permission-mode autoReview` 新建測試 session，等第一則模型回覆。

HAPI v0.36.7.1 的 `thread/start` RPC 等 20 秒。NFSv4.1 大量發出 `TEST_STATEID` 時，技能和外掛目錄掃描可超過此期限。底層診斷與非 NFS 主機對照見 [NFS TEST_STATEID 風暴](../../machines/cthulhu/nfs-test-stateid-storm.md)。

## 掛載與 worker 結構

- 正式 `/home` 與 `/apps` 已改為 NFSv4.0（切換步驟在原 NFS 筆記，本筆記未附）。
- HAPI Codex worker 的私有 mount namespace 只把 `/home` 換成同一個 NAS 的 NFSv4.0 掛載，沿用正式 Runner 原本的 `CODEX_HOME`、群組和本機 SQLite。技能、內建 `skills/.system`、外掛與 rollout 都在原路徑，技能目錄本身可以被 Skillshare 更換。

## 冷啟動與預熱

- 檢查真正的冷啟動時，在排空 worker 後卸載、重新掛載 NFSv4.0。首次未預熱時，約 20 秒仍找不到 `engine.sock`。冷掛載量到 `codex --version` 花 8.65 秒，緊接著啟動隔離 app-server 又花 12.43 秒。
- 部署的 `hapi-mazu-codex-warm.service` 在每次 backing mount 啟用後，先用私有暫存 profile 讀入 Codex 程式，stdin 給 EOF。socket 等到 oneshot 成功才開始監聽。
- 重新掛載後，正式 Runner 收到新 session webhook 用了 25.086 秒，接著收到第一則模型回覆。
- mount 與 socket 已啟用開機啟動，尚未實測整機重開。

## 驗證 profile 別名的封存相容性

- 驗封存相容性要選本次工作自己在部署前用原 profile 建立的測試 session。
- 試行版的 profile 別名雖指向相同 inode，Codex 仍因 canonical rollout 路徑不在它認定的封存目錄下而回報 `must be in archived directory`。改回原 `CODEX_HOME` 後，同一個舊 session 以原 native thread ID 恢復，模型能從前文答出 `MAZU-CODEX-OK`。只驗部署後新建的 session 會漏掉這項回歸。

## 回滾

- 先撤除 Runner 的 launcher drop-in，確認新啟動走原 CLI，等既有 worker 與連線排空，再停 socket、warm service 與 NFSv4.0 掛載。
- 曾部署別名試行版的 mazu 保留原有 `/var/lib/hapi-codex/profile` symlink，讓 SQLite 中記錄的試行版 rollout 路徑仍可讀。全新安裝不建立該別名。
- 部署、回滾與驗證見 [transfer_MAC#109](https://github.com/swear01/transfer_MAC/pull/109)。

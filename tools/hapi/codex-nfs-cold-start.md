---
title: HAPI Codex 在 NFS home 上啟動逾時：engine.sock ENOENT、startup is still unconfirmed
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, codex, nfs, engine.sock, startup, timeout, systemd]
---

# HAPI Codex 在 NFS home 上啟動逾時

## 症狀與當下處理

新開或恢復 Codex session 回 `engine.sock ENOENT`、`Codex startup is still unconfirmed for PID <pid>; the process remains tracked`，或 `Codex app-server request 'thread/start' timed out after 20000ms`。同時間其他主機都能正常開。

- 看到 `still unconfirmed` 時，程序還在啟動。**先等兩三分鐘，不要馬上再開一個，也不要寫自動重試**：hub 會先停掉正在啟動的那個，結果每次都開不完。曾花約 2 分 36 秒才能用。
- 先查 [NFSv4.1 TEST_STATEID 風暴](../../domains/storage/nfsv41-test-stateid-storm.md)；有風暴就把該掛載改用 NFSv4.0。

## 有三個獨立的等待上限

放寬其中一個，慢的主機仍會卡在另外兩個；放寬也只減少失敗，不會變快。改完一定要在慢的那台實際開一次。查失敗時分別記下是哪一個。以 v0.37.4.1 維護版觀察：

| 階段 | 上限 | 超過時看到什麼 |
|---|---|---|
| 等 app-server 開始接受連線 | 約 20 秒 | 新 session 開不成 |
| `thread/start`、`thread/resume` | 原本 20 秒；[上游 #3100](https://github.com/tiann/hapi/pull/3100) 放寬，維護版為 120 秒 | `… timed out after 20000ms` |
| runner 等整個 session 啟動 | 約 30 秒 | `startup is still unconfirmed` |

## 是 HAPI 慢還是 Codex 慢

在同一台主機上不經過 HAPI 直接啟動 `codex`，再到檔案系統健康的主機重測。同一份 Codex 在健康主機 0.2–0.3 秒，在有 NFS 風暴的主機 6–15 秒。Codex 啟動時開的檔案約是 Claude Code 的 3.5 倍，所以同一個慢檔案系統上它特別吃虧。

訊息送出後一直停在等待區是另一件事：先量 Codex 的 prompt hook 花多久，見 [quota guard](../codex/quota-guard.md)。模型清單的 `initialize` 30 秒逾時見 [模型清單](codex-model-catalog-allowlist.md)。

## 減少啟動時的檔案讀取

- **skills 資料夾裡誤放的 Python 環境。** Codex 每次啟動都會掃過它。移出後，新對話從 59–86 秒降到約 9 秒。先查 `skills` 底下有沒有 `venv`、`node_modules`。
- **把 `~/.codex` 的 plugins、cache、skills、tmp 放本機磁碟。** 三組對照：19.8→5.7、14.1→4.7、8.6→3.3 秒。測試的 profile 沒有 `sessions` 目錄，實際改善會少一些。先修好 NFS 掛載，仍慢再做。
- **預熱。** 剛掛載的冷快取也會逾時（`codex --version` 曾花 8.65 秒，接著 app-server 又 12.43 秒）。用 systemd oneshot 在每次掛載啟用後，以私有暫存 profile 執行一次 Codex（stdin 給 EOF），app-server 的 socket 等 oneshot 成功才開始監聽。要測真正的冷啟動，先排空 worker，再卸載、重新掛載。

## 不要用別名路徑當 CODEX_HOME

- `CODEX_HOME` 換成指向相同 inode 的 symlink 或別名後，舊 session 會回報 `must be in archived directory`，因為 canonical rollout 路徑不在它認定的封存目錄下。改回原路徑後，同一 session 能以原 thread ID 恢復。
- 驗證要用**改動前**就存在的 session。只測新建的 session 會漏掉這項回歸。
- 若別名版已用過，保留該 symlink，讓 SQLite 記錄的 rollout 路徑仍可讀。

## 回滾

- 先撤 Runner 的 launcher 設定，確認新啟動走原 CLI，等既有 worker 排空，再停 socket、預熱服務與掛載。

私人細節：用 `qmd.sh --private` 搜尋「Codex NFS 冷啟動」。

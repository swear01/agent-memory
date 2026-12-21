---
title: "Grok Build unified CLI 的 ACP 啟動相容性"
scope: tools/hapi
status: active
created: 2026-12-22
updated: 2026-12-22
tags:
  - hapi
  - grok
  - cursor
  - acp
---

# Grok Build unified CLI 的 ACP 啟動相容性

將 Cursor Agent 換成 Grok Build unified CLI 前，用目標版本測 HAPI 依選項實際傳入的完整 argv。HAPI `v0.37.1` 仍有獨立的 Cursor 與 Grok launcher；兩邊預設 ACP 握手成功時，帶參數的遠端啟動仍可能失敗。

用核對過 SHA-256 的官方 unified `2.0.9`（`a43f92cc35ed`）在隔離、無網路、未登入的 Linux ARM64 環境驗證：

- `agent acp`、`grok --cwd <dir> agent stdio` 都回 ACP `initialize` protocolVersion 1。
- HAPI 的 `--cursor-add-dir` 和 `--cursor-worktree` 會轉成 `agent --add-dir <dir> acp` 和 `agent --worktree <name> acp`。兩組 argv 都在握手前以 exit 2 結束，CLI 回報 ACP 不支援該旗標。

用官方 unified `2.0.15`（`f5c6f2a85b5a`，macOS arm64，隔離 `HOME`）重測，這兩組 argv 仍是 exit 2；`--auto-review`、`--model` 可握手。

官方 `install.sh` 會把 `~/.local/bin/agent` 改指向 unified，而 HAPI 的 Cursor flavor 就是執行 `agent`。相容前只在 Cursor channel 內更新（`agent update`，不加 `--channel grok`）。

## 切換與還原

- `cursor-agent update --channel grok` 不會帶入 Cursor 登入：切換後 `grok whoami` 是 Not logged in，`agent acp` 的 `session/new` 回 `Authentication required`，該機 HAPI Cursor session 全部失敗，直到本人 `grok login`。
- `cursor-agent update --channel cursor` 可完整還原連結並刪掉 `grok-switch.json`。
- 要先安裝但不切換：跑 `install.sh <版本>` 後把 `~/.local/bin/agent` 連回原本的 `cursor-agent` 版本路徑。結果是 `grok` 為 unified，`agent`／`cursor-agent` 仍是 Cursor CLI。
- 完成切換的配置：`~/.local/bin/agent` 連到 `~/.grok/bin/agent`，`cursor-agent` 連到 `agent-host`（等同無 Cursor CLI 時 `install.sh` 的配置，不留 `grok-switch.json`），再刪 `~/.local/share/cursor-agent/versions/*`。曾在 fleet 七台上先以並存方式安裝，登入後逐台切換。
- 刪除版本目錄前，逐版本確認沒有自己的程序在用；仍有 live session 的版本目錄保留。目錄下可能有以點開頭的隱藏舊版本，`*` 不會列到。
- 引擎程序還在不等於 session 還在：`agent … acp` 的 PPID 是 1、往上找不到 `hapi <flavor> --started-by runner` 外層，且 Hub active session 數與各機外層程序數逐一對得上時，它是外層死後漏下來的引擎，沒有 session 可 migrate。對確切 PID 送 TERM 後可刪目錄。
- 用 `pgrep -f`／`ps | grep` 數程序時，包住它的 `bash -c` 參數若含同一字串會把自己算進去；改用 `bash -s` 餵腳本，或用 `[c]` 寫法。
- `grok login --device-auth` 走 cursor.com，每組 home 登入一次即可（NFS 四台共用一次）。
- 登入後 unified 在共用 `~/.grok` 會自己分出每台的 `worktrees.h-<host>.db`（rollback journal）。四台同時 `session/new` 都成功，結束後不留 daemon；長時間多機並行仍未驗證。
- 背景服務首次啟動可能超過 15 秒，探測逾時先加長等待再判定失敗。

## 未驗證的參數

- `grok --cwd <dir> agent --model grok-4.5 --reasoning-effort low stdio` 可握手，但 CLI 警告 `--reasoning-effort` 對背景服務無效。要確認有效值，需登入後讀回 ACP session 設定。
- 既有 session 恢復與權限流程也待端到端驗證。

[官方遷移指南](https://docs.grok.com/build/whats-new) · [官方 unified feed](https://x.ai/cli/unified/latest) · [HAPI Cursor argv](https://github.com/tiann/hapi/blob/v0.37.1/cli/src/cursor/utils/cursorAcpBackend.ts#L31-L62) · [HAPI Grok argv](https://github.com/tiann/hapi/blob/v0.37.1/cli/src/grok/utils/grokBackend.ts#L21-L37)

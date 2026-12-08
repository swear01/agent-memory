---
title: "原生協定有方法不等於 HAPI 已接通"
scope: tools/hapi
status: active
updated: 2026-12-08
evidence_digest: ab18c800cf25225331da4e6c2078f7529fe14ceda0d7e427acd6f494823f130e
---

# 原生協定有方法不等於 HAPI 已接通

歷史助手以安裝版產生的 app-server TypeScript 定義說明 turn/steer，再搜尋當時 HAPI Codex 路徑未找到接入；source 因此將協定能力與整合缺口分開。

用指定版本的生成定義核對 schema，再沿整合呼叫、進行中 turn 身份、拒絕與競爭條件驗證 runtime。沒有字串命中只是限定搜尋範圍的證據，不能當所有版本永遠沒有；自動 fallback 也不能造成重送。來源沒有 PoC 或實際 steer 成功，當時欄位不作現行 API 保證。

## ACP 標題、usage 與 steering 回報

- ACP title 事件分開核對官方 schema、各已安裝 client 的實作與原始事件。某次沒有 title event 或未安裝 client，只能記為未證實。是否加入 fallback 依任務授權；歷史案例使用者要求查官方資料且不要 fallback。
- Usage 順著原始 client 事件、轉換、保存與報表逐段驗證。只找到通用 receiver 不能說每個 client 都會送，沒有原始事件也不能指認特定 client 已修好。
- 搜到 binary 的 steer 字串不證明 SDK 可觸發，鄰近 stream-json 找不到也不證明只限 TUI。先查對外 schema 與實際 callback，保留未完成 runtime 驗證的界線。

來源回查：`git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/hapi/client-event-capability-evidence.md`、`git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/hapi/client-usage-event-proof.md`、`git show 9b2d556e370f3a71736d5dc0a63f3b1e1c8c3a0e:tools/hapi/binary-token-reachability-proof.md`。

## Grok Build unified CLI 的 ACP 啟動相容性

將 Cursor Agent 換成 Grok Build unified CLI 前，用目標版本測 HAPI 依選項實際傳入的完整 argv。HAPI `v0.37.1` 仍有獨立的 Cursor 和 Grok launcher，兩邊預設 ACP 握手成功時，帶參數的遠端啟動仍可能失敗。用核對過 SHA-256 的官方 unified `2.0.9`（`a43f92cc35ed`）在隔離、無網路及未登入的 Linux ARM64 環境驗證：

- `agent acp`、`grok --cwd <dir> agent stdio` 都回 ACP `initialize` protocolVersion 1。
- HAPI 的 `--cursor-add-dir` 和 `--cursor-worktree` 會轉成 `agent --add-dir <dir> acp` 和 `agent --worktree <name> acp`。兩組 argv 都在握手前以 exit 2 結束，CLI 回報 ACP 不支援該旗標。
- 2026-12-08 以官方 unified `2.0.15`（`f5c6f2a85b5a`，macOS arm64，隔離 `HOME`）重測，這兩組 argv 仍是 exit 2；`--auto-review`、`--model` 可握手。官方 `install.sh` 會把 `~/.local/bin/agent` 改指向 unified，而 HAPI 的 Cursor flavor 就是執行 `agent`，所以相容前只在 Cursor channel 內更新（`agent update`，不加 `--channel grok`）。
- `cursor-agent update --channel grok` 不會帶入 Cursor 登入：切換後 `grok whoami` 是 Not logged in，`agent acp` 的 `session/new` 回 `Authentication required`，該機 HAPI Cursor session 全部失敗，直到本人 `grok login`。`cursor-agent update --channel cursor` 可完整還原連結並刪掉 `grok-switch.json`。要先裝不切換時：跑 `install.sh <版本>` 後把 `~/.local/bin/agent` 連回原本的 `cursor-agent` 版本路徑，結果是 `grok` 為 unified、`agent`／`cursor-agent` 仍是 Cursor CLI；2026-12-08 fleet 七台先以此並存，登入後同日完成切換並移除舊 Cursor CLI：`~/.local/bin/agent` 連到 `~/.grok/bin/agent`、`cursor-agent` 連到 `agent-host`（等同無 Cursor CLI 時 `install.sh` 的配置，不留 `grok-switch.json`），再刪 `~/.local/share/cursor-agent/versions/*`。刪除前逐版本確認沒有自己的程序在用，仍有 live session 的版本目錄保留。但引擎程序還在不等於 session 還在：`agent … acp` 的 PPID 是 1、往上找不到 `hapi <flavor> --started-by runner` 外層，而且 Hub active session 數與各機外層程序數逐一對得上時，它是外層死後漏下來的引擎，沒有 session 可 migrate，對確切 PID 送 TERM 後即可刪目錄（oracle 一個 2026-11-27 的行程即此例，起初被誤當成 live session 保留）。該目錄下可能有點開頭的隱藏舊版本，`*` 不會列到。切換後 Mac 上 HAPI Cursor 一般 session 實測可用（模型回報 Grok 4.7）。用 `pgrep -f`／`ps | grep` 數程序時，包住它的 `bash -c` 參數若含同一字串會把自己算進去，改用 `bash -s` 餵腳本或 `[c]` 寫法。`grok login --device-auth` 走 cursor.com，每組 home 登入一次即可（NFS 四台共用一次）。登入後 unified 在共用 `~/.grok` 會自己分出每台的 `worktrees.h-<host>.db`（rollback journal），四台同時 `session/new` 都成功、結束後不留 daemon；長時間多機並行仍未驗證。背景服務首次啟動可能超過 15 秒，探測逾時先加長等待再判定失敗。
- `grok --cwd <dir> agent --model grok-4.5 --reasoning-effort low stdio` 可握手，但 CLI 警告 `--reasoning-effort` 對背景服務無效。要確認有效值，需在登入後讀回 ACP session 設定。既有 session 恢復與權限流程也待端到端驗證。

[官方遷移指南](https://docs.grok.com/build/whats-new) · [官方 unified feed](https://x.ai/cli/unified/latest) · [HAPI Cursor argv](https://github.com/tiann/hapi/blob/v0.37.1/cli/src/cursor/utils/cursorAcpBackend.ts#L31-L62) · [HAPI Grok argv](https://github.com/tiann/hapi/blob/v0.37.1/cli/src/grok/utils/grokBackend.ts#L21-L37)

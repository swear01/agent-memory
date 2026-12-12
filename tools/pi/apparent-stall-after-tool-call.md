---
title: Pi 呼叫 tool 後「突然停住」通常不是 DeepSeek 斷線
scope: tools/pi
project: hapi
tags: [pi, deepseek, hapi, nfs, peer-tools, approval, stall]
status: active
created: 2026-12-13
updated: 2026-12-13
---

# Pi 呼叫 tool 後「突然停住」通常不是 DeepSeek 斷線

2026-12-13 athena 的 Pi session「AIG 問答」（`opencode-go/deepseek-flash`，HAPI 0.37.3.6，Pi 1.10.0）看起來呼叫 tool 後就中斷。查 `~/.pi/agent/sessions/<cwd>/*.jsonl` 與 `/var/tmp/hapi-athena/logs/*-pid-<hapi pi pid>.log`，所有 assistant 訊息的 `stopReason` 都是 `toolUse`／`stop`，沒有 `error`。模型本身沒有出錯，是 tool 一直沒有回來。

## 兩個已驗證的原因

1. **掃描整個 home 的 bash 指令。** athena 的 `/home` 是 NAS 的 NFS4（`192.168.1.200:/volume1/nfs-home`，已用 14T）。DeepSeek 常常下 `grep -r … ~` 或 `find ~ …`，一次要跑 8～20 分鐘，有一次 `grep` 卡在 `D` 狀態超過 40 分鐘。Pi 的 bash tool 沒有預設 timeout，HAPI 上只會一直顯示 thinking。
2. **peer tool 的確認卡。** HAPI 的 Pi extension（`cli/src/pi/hapiExtension.ts` 的 `PEER_TOOL_APPROVALS`）在 `inspect_peer`、`ping_peer`、`spawn_peer` 執行前會呼叫 `ctx.ui.confirm`，HAPI 會跳出 `PiExtensionConfirm` 權限卡，而且沒有 timeout。log 裡會看到 `tool_execution_start` 後緊接 `extension_ui_request`，然後就一直沒有動靜，直到使用者按下核准。當次 `inspect_peer` 等了 911 秒，前一個 session 裡 `ping_peer` 等了 1231 秒、`spawn_peer` 等了 591 秒。`list_peers` 不需要確認。

## 為什麼特別常是 DeepSeek（2026-12-13 統計）

資料是 fleet 共用 NFS home 裡所有 Pi session 的 bash 呼叫：DeepSeek 4551 次、GPT 1055 次、Qwen 522 次。

- 掃整個 home 的比例其實差不多：DeepSeek 1.3%、GPT 1.1%。
- 差別在 bash tool 的 `timeout` 參數。Pi 的 bash tool 寫的是「optional, no default timeout」。GPT 99.9% 的呼叫都會設，DeepSeek 只有 38%，Qwen 22%。所有意外卡超過 20 分鐘的 DeepSeek 呼叫都沒有設 timeout。
- 大範圍掃描：DeepSeek 84 次，只有 10 次設了 timeout，9 次超過 5 分鐘，最長約 2 小時。GPT 12 次全都設了 timeout，最長 60 秒，其中 3 次逾時後就換別的方法。
- DeepSeek 下這種指令前，思考內容幾乎都是「不知道東西在哪，搜一下檔案系統」，而且常常是猜一個可能根本不存在的名字（`LM100`、`*router*`、`*epfl*`）。它 93% 會加 `| head`，但 `head` 只限制輸出行數，不會限制搜尋量。目標不存在時，`find`/`grep` 還是會把整棵目錄樹掃完。
- DeepSeek 91% 的 tool 呼叫都是 bash（GPT 65%，另外 19% 用 read），而且一次常串 4～5 段指令，其中一段卡住，整個呼叫就卡住。
- 使用者不想替每一個 bash 都加預設 timeout。
- Pi 的 system prompt 和 bash tool 說明都沒有提到 timeout。Pi 內建的 `grep`/`find`/`ls` tool 預設是關的，這時 system prompt 會寫「Use bash for file operations like ls, rg, find」。
- 實驗：任務是「在這台機器上找 epfl 目錄」，用 `--append-system-prompt` 比較，每組跑 6 次、每次取前 3 個 bash 呼叫。不加提示時 18 次只有 5 次設 timeout。加上 4 個字的 `Always pass bash timeout.` 之後 18/18 都有設，值多半是 60 或 120 秒。加 9 個字的版本是 16/18。樣本小，只有一種任務。
- 社群做法：`@cad0p/pi-bash-timeout` 和 `@mrclrchtr/supi-bash-timeout`（設定檔 `~/.pi/agent/supi/config.json`）會在模型沒給 timeout 時補 120 秒，模型自己給的值不動。Claude Code 的 bash 預設 2 分鐘（`BASH_DEFAULT_TIMEOUT_MS`），Codex 在 issue #4775 之後也加了預設 timeout。

## 目前部署狀態（2026-12-13）

- **guard v2**（sha256 `689928be…ecb0c0`）：在原本擋 home 掃描的功能之外，`before_agent_start` 只對 DeepSeek 在 system prompt 加上 `Always pass bash timeout.`。統一的 AGENTS.md 是 Claude、Codex、Gemini、Pi 共用的捷徑，所以 Pi 專用的提示放在擴充裡（另一個選項是 `~/.pi/agent/APPEND_SYSTEM.md`，但會套用到所有模型）。`sync-ai-agent-configs.py` 不管 Pi 的擴充和套件，transfer_MAC 裡的 `config/snapshot/home/.pi/` 是舊的快照，不會被套用回機器上。
- **`npm:@cad0p/pi-bash-timeout@0.1.1`**：使用者選的，裝在 `settings.json` 的 `packages`。它把 Pi 的 bash tool 包一層，模型沒給 timeout 時補 120 秒，模型自己給的值不動。原始碼 124 行，沒有依賴。
- **已部署並驗證**：Linux 共用 home（mazu、athena、zeus、cthulhu、valkyrie，`settings.json` 的 inode 完全相同）、Mac、oracle、su_zeus。每台都驗證了三件事：DeepSeek 掃 home 被擋、DeepSeek 自己設 timeout、模型不給 timeout 的 `sleep 140` 在 120 秒被砍。
- **swop 還沒裝**：部署時離線（Tailscale 顯示 52 分鐘沒上線），上面還是 v1 guard、沒有套件。等它上線後要補裝。
- 修改前都有備份，檔名是 `.backup-bash-timeout-<timestamp>`。

## DeepSeek 專用防護

`~/.pi/agent/extensions/deepseek-home-scan-guard.ts` 掛在 `tool_call` 上。只要 `ctx.model` 符合 `/deepseek/i`，就擋下根目錄是 `~`、`/home/<user>`、`/home` 或 `/` 的遞迴搜尋，包括 `grep -r`、`rg`、`ag`、`find`、`fd`、`du`、`tree`、`ls -R`、`~/*` glob，以及 `ssh host "..."` 裡的同類指令。`find`/`fd`/`tree` 深度在 2 以內的放行。被擋下時，DeepSeek 會收到原因並被引導去縮小範圍。也認得 macOS 和 Windows 的 home 路徑（含 Git Bash 的 `/c/...` 寫法）。v1 的 sha256 是 `93b6341d…7f74`，目前版本見上一節。Mac 連不到的機器可以從 Mac 推送。原始碼和 node 測試（`node --test --experimental-strip-types guard.test.ts`）放在 mazu 的 `~/playground/pi-home-scan-guard/`。使用者決定目前只擋 DeepSeek。從 session 紀錄看，Qwen 也有同樣習慣；要擴大範圍就改檔案裡的 `MODEL_PATTERN`。已開著的 Pi session 要重開才會載入。

## 診斷

- 在 Pi 那台機器跑 `ps -eo pid,etime,stat,args | grep -E 'grep -r|find '`。處理程序還在、`STAT=D` 就是在等 NFS。
- 先 `kill` 掉那個唯讀的掃描，Pi 會帶著部分輸出繼續。
- log 裡出現 `extension_ui_request` 卻沒有下文，就去 HAPI 網頁找沒處理的權限卡。

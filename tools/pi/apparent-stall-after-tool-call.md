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

## DeepSeek 專用防護（2026-12-13 已部署）

`~/.pi/agent/extensions/deepseek-home-scan-guard.ts` 掛在 `tool_call` 上。只要 `ctx.model` 符合 `/deepseek/i`，就擋下根目錄是 `~`、`/home/<user>`、`/home` 或 `/` 的遞迴搜尋，包括 `grep -r`、`rg`、`ag`、`find`、`fd`、`du`、`tree`、`ls -R`、`~/*` glob，以及 `ssh host "..."` 裡的同類指令。`find`/`fd`/`tree` 深度在 2 以內的放行。被擋下時，DeepSeek 會收到原因並被引導去縮小範圍。也認得 macOS 和 Windows 的 home 路徑（含 Git Bash 的 `/c/...` 寫法）。整個 fleet 都裝了，sha256 `93b6341d…7f74`，每台都實際用 DeepSeek 驗證過會被擋下：mazu/athena/zeus 一份 home、cthulhu/valkyrie 一份 home、Mac、oracle、su_zeus、swop。Mac 連不到的機器可以從 Mac 推送。原始碼和 node 測試（`node --test --experimental-strip-types guard.test.ts`）放在 mazu 的 `~/playground/pi-home-scan-guard/`。使用者決定目前只擋 DeepSeek。從 session 紀錄看，Qwen 也有同樣習慣；要擴大範圍就改檔案裡的 `MODEL_PATTERN`。已開著的 Pi session 要重開才會載入。

## 診斷

- 在 Pi 那台機器跑 `ps -eo pid,etime,stat,args | grep -E 'grep -r|find '`。處理程序還在、`STAT=D` 就是在等 NFS。
- 先 `kill` 掉那個唯讀的掃描，Pi 會帶著部分輸出繼續。
- log 裡出現 `extension_ui_request` 卻沒有下文，就去 HAPI 網頁找沒處理的權限卡。

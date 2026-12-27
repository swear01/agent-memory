---
title: HAPI session 無法封存或刪除：not found without verified exit、still_alive、首次 archive 誤報失敗
scope: tools/hapi
status: active
updated: 2026-12-28
tags: [hapi, runner, archive, delete, tombstone, verified-exits, stopSession, codex]
---

# HAPI session 的退出確認

Hub 的 `Session.active` 是心跳 lease，30 秒失聯就變 false，不證明 runner 的 child 已退出。

## Row 卡住，runner 反覆印 `not found without verified exit`

復原（先證明舊程序真的退出：核對 PID、start time、runner 記錄；有疑問就保留）：

1. 查出所有卡住的 session ID，不是只有一個。
2. 備份後，把 ID 加進 `<home>/.hapi/runner.state.json.verified-exits.json`。
3. 重啟 runner 讓它重新載入，`stopRunnerSession` 才會改判 `already_gone`，hub 也才能封存。

- 重啟本身不是修復；漏補的那一筆會照樣每 5 秒重試。
- 重啟不會斷掉 session，前提是 supervisor 設定保留 child（systemd `KillMode=process`、launchd `AbandonProcessGroup=true`），見 [監督程序操作](supervisor-safe-operations.md)。

## 改停止、封存或刪除的程式時

- `metadata.startedBy === 'runner'` 或 `metadata.startedFromRunner === true` 都是 runner 開的。用 `SyncEngine.stopSession` 的 `stopRunnerSession` 確認：只有 `stopped`／`already_gone` 能刪除；`still_alive`、RPC 離線、缺 machine id 或回應不合法都要保留紀錄。
- 保護放在共用的 `SyncEngine.deleteSession`，CLI 與其他呼叫者才都受保護。`SessionCache.deleteSession` 再查一次 active，處理等待 RPC 時重新連線的競態。
- Spawn 在建立 child 前就被拒絕時，也要留下退出證據：`spawnSessionOnce` 的 `failBeforeChild` 會記 tombstone。machine RPC 若提前因 workspace roots 拒絕，會跳過這一步，造成沒有 PID 也沒有 tombstone、只能回 still_alive。所以要把 `validateDirectory` callback 傳給 runner，在同一條路徑拒絕。

## Shared Codex 最後一個 root，第一次封存誤報失敗

- 原因：`startRunner` 只在還有 sibling 或 protected PID 時讀 binding。最後一個 root 沒有 sibling，wrapper 又還在收尾，就落入 `unknown`，其實原生已封存。
- 修法在 [#1930](https://github.com/tiann/hapi/pull/1930)（查核時未合併）：inactive binding 就是已封存；active 仍回 still_alive；沒有 binding 又沒有其他證據才是 unknown。有 sibling 不是封存證明，也不能停掉共用 wrapper 的其他 roots。

Codex 封存逾時與 reopen 見 [封存狀態不一致](codex-archived-reopen-path.md)。

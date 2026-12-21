---
title: 把 HAPI session 搬到另一台機器繼續做（跨主機、跨 agent）
scope: tools/hapi
status: verified
created: 2026-12-11
updated: 2026-12-22
tags: [hapi, hub, resume, migration, nfs, codex, claude]
---

# 把 HAPI session 搬到另一台機器繼續做

**適用：** 某台 Runner 主機離線或太忙，要把它的 session 換到另一台繼續做，session ID 和對話歷史不變。HAPI 沒有內建搬移功能（使用者決定不做成功能，用這份手動流程），`hapi resume` 也會拒絕別台的 session。

**先判斷是哪種情況：**
- **共用 home**（mazu／cthulhu／athena／valkyrie 的 `swear01` NFS）：cwd 和 agent 對話紀錄路徑兩邊一樣，只要做下面的「做法」。
- **不共用 home**（例如 zeus、oracle、Windows swop）：先做「搬對話紀錄」，再做「做法」。未實測。

**為什麼可行：** hub 的 resume（`POST /api/sessions/:id/resume`）只依 session `metadata.machineId`（找不到再比 `metadata.host`）挑線上機器，hub 沒有 API 能改這兩個欄位。把它們改成目標機後，runner 用原本的 `--existing-session-id` 加 agent resume token（`claude --resume <claudeSessionId>`、`codex resume <thread>`）起程序。session ID、對話歷史和 agent thread 都不變。`happyHomeDir` 等欄位 CLI 啟動時會自己覆寫。

**做法**（hub 在 mazu，`/var/tmp/hapi-hub/hapi.db`）：
1. 用 hub API 或 `hapi ping-peer --list --all` 篩出舊 machineId 的 session。
2. 用有 sudo 的帳號執行 `sudo systemctl stop hapi-hub.service`（2026-12-22 起是 system unit），確認 inactive 後才開 DB。hub 執行中直接開 DB 會崩，見 [[tools/hapi/hub-sqlite-lock-crash]]。DB 約 7 GB，整份備份太慢，改成把要動的列（`id, machine_id, metadata, metadata_version`）存成 JSON 留作回滾。
3. 用 Python `sqlite3` 在一個 transaction 裡改：`machine_id` 欄、`metadata.machineId`、`metadata.host`，`metadata_version` +1。
4. 啟動 hub，確認本機與公網 HTTP 200，再逐一呼叫 resume API（空 body）。
5. 被打斷的 session 要送接續提示：說明換了主機、背景程序和 `/tmp` 都沒了，請它先查狀態再從中斷處重跑。用 `hapi ping-peer <id> --message-file <f> --delivery-mode queue`。預設 auto 模式對 idle 目標可能卡好幾分鐘不回；queue 模式幾秒就 accepted。

**Codex 的坑：** 若 metadata 有 `codexResumePending`（之前一次未確認的 resume），hub 會先對 `pending.machineId` 送 `stop-session`。舊機離線時會回 500 `RPC handler not registered: <舊id>:stop-session`。舊機已重開、程序確定不在，就把這個 key **刪掉**（停 hub 後改）。不能設成 `null`：schema 是 `.optional()`，`null` 會讓整份 metadata 解析失敗，resume 回 `Session metadata missing path`。Codex 的 sqlite 在各機本地（`sqlite_home`），目標機可以靠共用的 rollout 檔 resume，實測成功。

**搬對話紀錄（不共用 home 時，在第 2 步停 hub 之前做）：**
1. 目標機要有同一個 cwd（同路徑、同 repo 和分支）。路徑不同就改 `metadata.path`，而且 Claude 的目錄名要跟著換。
2. 從 metadata 取 agent 的 resume ID（`claudeSessionId`、`codexSessionId`、`geminiSessionId`、`cursorSessionId`、`opencodeSessionId`、`grokSessionId`、`kimiSessionId`、`copilotSessionId`、`piSessionId` 等，見 `shared/src/schemas.ts`），在來源機找檔案並 `rsync` 到目標機同路徑：
   - Claude：`~/.claude/projects/<cwd 把非英數字元換成 ->/<claudeSessionId>.jsonl`（`cli/src/claude/utils/path.ts`；有設 `CLAUDE_CONFIG_DIR` 就用它）。
   - Codex：`~/.codex/sessions/YYYY/MM/DD/rollout-*-<codexSessionId>.jsonl`。
   - 其他 agent：路徑沒查證。先在來源機跑 `grep -rl <id> ~/.<agent>` 找檔，整個 session 目錄一起帶走。
3. 對話紀錄裡的絕對路徑不改寫，所以 cwd 路徑最好保持一致。
4. 來源機已經不在線、檔案拿不到的話，就沒辦法接著原 thread 繼續。改用 `hapi spawn-peer --machine <目標>` 開新 session，把舊 session 的摘要貼給它。

**判斷誰要叫醒：** 看最後幾則訊息。最後一則是 agent 的最終回報或問答回覆的，不用叫；最後一則是任務指令、或只有工具呼叫沒有文字的，就是做到一半被打斷。

**驗證（2026-12-11）：** valkyrie 的 13 個 session（6 Claude、6 Codex、1 Grok）全部遷到 athena，resume 後都是 `active`，程序在 athena 用原 thread 起來。舊主機回來後，這些 session 仍屬於目標機，不會和舊主機衝突。

相關：[[tools/hapi/planned-reboot-session-resume]]（同一台重開後自動續跑）。

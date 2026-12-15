---
title: HAPI 新 session 漏傳 Auto 會卡在工具核准
scope: tools/hapi
status: active
updated: 2026-12-14
created: 2026-08-26
---

新建 HAPI coding session 時明確傳 permission mode。Claude 包含審查用 `auto`，Codex 用 `autoReview`，其他 agent 核對各自支援的值。MCP 用 `permissionMode`，CLI 用 `--permission-mode`。只有使用者當次指定時才改用其他模式。這個參數只改核准方式，任務範圍由原授權決定。

- **`thinking=true` 卻沒有輸出或檔案變更。** 先查這輪的 permission request。Claude SDK 的 `default` 即 Manual，互動式 Claude 的預設與 `settings.json` 無法覆蓋明確的 SDK 旗標。部分 spawn 路徑或版本的省略行為也曾落到 YOLO，不能靠省略推測實際模式。
- **已切成 Auto，第一個工具仍卡住。** 維護版 0.30.7.7 已驗證 `hapi set-mode <exact-session-id> auto`，只影響之後的呼叫。若舊請求仍 pending，先依該版本中斷確切 session 的本輪，再 `ping-peer` 續跑，核對 requests 清空。HAPI 0.35 的 CLI 已移除 `abort-peer`，用 Web 中斷。封存或重開前先核對 session 和既有工作。
- **收到 `Create Unsafe Agents`。** Claude 的 `bypassPermissions` 是 YOLO，`dontAsk` 是自動拒絕需要詢問的呼叫。依使用者既有偏好傳 Auto，再讀回 agent、model、machine、workspace、permission mode 與 ready。
- SwairM5 的 0.36.7.1 已讀回 `hapi set-mode <id> <mode>`。舊版若沒有此指令，依該版本用 Web。Codex 舊版曾允許 shared session 存成 `safe-yolo`，下次 resume 會失敗。Upstream 已移除 Codex 的這個模式，兩個 PR 均已合併。[set-mode #2095](https://github.com/tiann/hapi/pull/2095) · [Codex #2183](https://github.com/tiann/hapi/pull/2183)
- 0.35 的工具和封存路徑見 [peer CLI 對照](peer-cli-0-35-command-changes.md)。驗證 Skillshare 部署時，查發布 commit 是 source 的 ancestor，再查實際 target 是否包含規則；乾淨的 detached merge 可合法存在。

[原始診斷與查證紀錄](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/tools/hapi/session-permission-preference.md)

- **2026-12-14 使用者指定：pi 的 worker session 一律用 `yolo`。** 從 pi 主 session 派工（`spawn_peer`）要明確傳 `permissionMode: "yolo"`；省略會落到 hub 的 peerSpawnDefaults，被工具核准卡住。既有的 session 可用 `hapi set-mode <id> yolo` 補救（已驗證：`OK - … is now yolo`，四個 worker 一次改完）。這是使用者的偏好，優先於上面「依 agent 傳 auto/autoReview」的一般規則。

- **2026-12-14 使用者指定：不再跑的 peer session 要主動關掉。** 每批 worker 回報並收完結果後，把 idle 的 session 用 `~/.agents/skills/hapi-session-control/scripts/archive-peer.py <id>…` 封存（輸出 `archived` 或 `already_inactive` 才算關閉）；同一時間只留還在跑的線。不要等使用者提醒，也不要把 idle 的 session 留在 `list_peers` 的 active 清單裡。

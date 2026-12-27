---
title: Antigravity 對話停住：說「稍後自動回報」後沒下文，以及用 IDE agentapi 從外面喚醒
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, agy, agentapi, csrf, schedule, subagent, polling]
---

## 說會自動回報，之後沒有訊息

agent 說已排定計時或等 subagent 完成後回報，數小時沒有下文，直到使用者來問。同一個對話至少三次（2026-10-30）。agent 事後說是所在服務重啟，計時與 subagent 一起中斷（未驗證）。

- 重疊的計時會被拒絕：`another active schedule task "…" has a conflicting early termination condition "…"`。看到這行代表新的計時沒有建立，不能回報「已排定」。
- 沒有可靠的喚醒方式就直接說，不要承諾自動回報。
- 背景中的 keeper 或 cron task 仍顯示 RUNNING，不代表 planner 還在做事。

## 從外面喚醒 IDE 的對話

用 `language_server.exe agentapi`，不是 `agy` CLI。`agy --conversation` 對應 CLI 對話，和 `~/.gemini/antigravity/brain/<id>` 不是同一套。

沒帶環境變數時回 `ANTIGRAVITY_LS_ADDRESS is not set`。位址與 token 每次啟動都變，不要寫進檔案，也不要印出 token。

1. 從正在跑的 `language_server.exe` 命令列讀 `--csrf_token`。
2. 用 `netstat` 找出該 PID 正在聽的 `127.0.0.1` port，通常有兩個。直接關掉連線的不是；回 `missing CSRF token` 的才是。
3. 設定後呼叫（2026-10-31 實測 metadata 查詢成功）：

```text
ANTIGRAVITY_LS_ADDRESS=<那個 port 的 127.0.0.1:port>
ANTIGRAVITY_CSRF_TOKEN=<命令列上的 csrf token>
agentapi get-conversation-metadata <conversation-id>
agentapi send-message <conversation-id> <content>
```

只有 `ANTIGRAVITY_CSRF_TOKEN` 這個名字有效；`CSRF_TOKEN`、`ANTIGRAVITY_LS_CSRF_TOKEN` 會被當成沒帶。收件者用 brain 對話 id，訊息以系統訊息進入同一段對話。

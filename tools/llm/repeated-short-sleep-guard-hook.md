---
title: 用 hook 擋 coding agent 反覆短 sleep 輪詢：規則、誤擋與驗收
scope: tools/llm
status: active
updated: 2026-12-28
tags: [hook, sleep, polling, claude-code, codex, grok, antigravity, pi, token]
---

症狀：長指令執行中，agent 反覆 `sleep 5` → `tail log` → `sleep 5`，每一輪都重送整段 context。只擋「單次長 sleep」沒有用。

## 有效的規則

- 同一段工作中第三次短 `sleep` 就擋。中間只看 log 或行程**不歸零**，真的做事（例如改檔）才歸零。
- 計數時限 3 分鐘。用 10 分鐘時，上一回合的 `sleep` 也算進去，會誤擋。
- 單次前景等待的門檻用 30 秒；10 秒太嚴，反而多一次呼叫。
- `click; sleep 3; 截圖` 這種操作後緩衝要放行。

## 拒絕訊息決定 agent 會不會改對

- 給一整行可直接執行的背景等待指令（含期限），並寫明「開了就結束回合，跑完會叫醒你」。留 `<command>` 讓模型填時，較小的模型沒有照做。
- 訊息要短。Grok 只讓模型看到約前 256 個字元。

## 實作陷阱

- **計數檔放在 NFS 家目錄**：寫檔卡超過 10 秒，hook 被中止，指令直接放行。放在共用 `/tmp` 則別人可動手腳讓 hook 覆寫你的檔案。放本機的 `/run/user/<uid>`。
- **誤擋**：`(…) >/dev/null 2>&1 &` 與 `sleep 60 && ls &` 都在背景；`timeout 20 …` 最多只等 20 秒；程式字串或沒呼叫的函式裡的 `sleep` 不算等待；`wait $!` 只等最後一個工作。
- **漏擋**：`sudo -u X sleep 60`、`sleep 60 & wait`、PowerShell 的 `Start-Sleep`。
- 改規則後，拿過去的真實指令紀錄重播，比對新舊版判斷。單元測試全過時，重播仍抓到數十次新增誤擋。

## Codex 的例外

- `write_stdin`／`wait` 的短輪詢不經過 shell hook。只能指示它一次等久一點：同一個 3 分鐘指令，工具呼叫從 10 次降到 2 次（各測一次）。
- 內建的 `clock.sleep` 也繞過 hook，要直接關掉。內建指示若寫「等待不要超過 60 秒」會造成輪詢，要一併移除。只對新 session 生效。機制見 [Codex 輪詢用量](../codex/goal-polling-usage.md)。

## 驗收

不要用一次長 `sleep` 驗收。跑一個幾分鐘的指令，叫 agent 用短 `sleep` 盯著，確認第三次被擋、改成一次背景等待、跑完真的被叫醒。每台主機、每種 agent 各跑一次。

私人細節：用 `qmd.sh --private` 搜尋「wait-guard」。

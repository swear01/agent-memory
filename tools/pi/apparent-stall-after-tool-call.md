---
title: "Pi 「突然停住」一直顯示 thinking：沒有 timeout 的 bash、沒人按的確認卡、串流中斷"
scope: tools/pi
status: active
updated: 2026-12-28
tags: [pi, deepseek, bash, timeout, nfs, approval, stall]
---

症狀：Pi 呼叫 tool 後不再有動靜，介面一直顯示 thinking。查 `~/.pi/agent/sessions/<cwd>/*.jsonl`：所有 assistant 訊息的 `stopReason` 都是 `toolUse` 或 `stop`、沒有 `error`，就不是模型或連線出錯，是 tool 沒有回來。紀錄停在半句文字的，看最後一節。

## 已驗證的原因

1. **掃描整個 home 的 bash 指令。** Pi 的 bash tool 沒有預設 timeout（"optional, no default timeout"）。`grep -r … ~` 或 `find ~ …` 在 NFS home 上一次要跑 8～20 分鐘，曾卡在 `D` 狀態超過 40 分鐘。`| head` 只限制輸出行數，不限制搜尋量。
2. **extension 的確認卡。** extension 呼叫 `ctx.ui.confirm` 時沒有 timeout。經 HAPI 執行時，`inspect_peer`、`ping_peer`、`spawn_peer` 會跳 `PiExtensionConfirm` 卡；log 在 `tool_execution_start` 後緊接 `extension_ui_request`，然後沒有下文，直到有人核准。

## 為什麼常是 DeepSeek

統計多台機器的 Pi bash 呼叫（2026-12）：各模型掃整個 home 的比例差不多（約 1%），差別在有沒有設 `timeout`：GPT 99.9%、DeepSeek 38%、Qwen 22%。卡超過 20 分鐘的 DeepSeek 呼叫都沒設。

## 做法

- 在 system prompt 加 `Always pass bash timeout.`：小樣本測試中，設 timeout 的比例從 5/18 變成 18/18。`~/.pi/agent/APPEND_SYSTEM.md` 會套用到所有模型；只想給某個模型就在 extension 的 `before_agent_start` 加。
- 或裝 `npm:@cad0p/pi-bash-timeout`（也有 `@mrclrchtr/supi-bash-timeout`）：模型沒給 timeout 時補 120 秒，自己給的值不動。
- 要擋掃描，可在 extension 的 `tool_call` 上依 `ctx.model` 擋下根目錄是 `~`、`/home` 或 `/` 的遞迴搜尋（含 `ssh host "..."` 裡的），並回覆原因引導它縮小範圍。
- 已開著的 session 要重開才會載入新設定。驗證：讓模型跑不帶 timeout 的 `sleep 140`，應在 120 秒被砍。

## 當下處理

- `ps -eo pid,etime,stat,args | grep -E 'grep -r|find '`；還在跑且 `STAT=D` 就是在等 NFS。`kill` 掉那個唯讀的掃描，Pi 會帶著部分輸出繼續。
- log 停在 `extension_ui_request`，就去介面找沒處理的確認卡。

## 紀錄停在半句文字：串流中斷但連線沒關

程序還活著、沒有錯誤，外層 keepalive 照常送，所以上層一直顯示執行中。看 session 檔最後一筆的時間，不要只看 `thinking`。

- 可能原因（依症狀與原始碼對上，沒有重現）：pi 0.84.1 的 OpenAI 相容串流只有首位元組逾時，沒有「中途多久沒資料」的逾時，供應商停住又不關連線就永遠等下去。上游 issue #7954，修正 #7959（預設閒置 60 秒中止並當成可重試錯誤）2026-08-13 時已合併、尚未發版，先查安裝版本是否包含。
- 上游 #7336 有人回報，對 RPC 模式送 `abort` 可立刻解開（未實測）。不行就停掉該 session。
- 先排除等待批准，見 [權限模式與卡住的核准](../hapi/spawn-permission-mode-stuck.md)。

私人細節：用 qmd.sh --private 搜尋「Pi 擴充部署 bash timeout」

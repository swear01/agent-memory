---
title: 批次跑 headless Claude Code：modelUsage 多出 Haiku、拒答會自動換模型、帳號信箱會進 context
scope: tools/claude-code
status: active
updated: 2026-12-28
tags: [headless, refusal, fallback, email, benchmark, isolation]
---

適用於比較模型能力、結果必須來自單一模型的批次。隔離檔案與規則檔見 [隔離邊界](native-isolation-stream-usage.md)，其他背景任務用哪個模型見 [subagent 模型解析](subagent-model-force.md)。

## `modelUsage` 偶爾多出 Haiku（2.1.346 實測）

- 症狀：`claude -p --model <Opus>` 的 `modelUsage` 多出 Haiku（約 2 千 input、二十幾個 output token），有白名單的 harness 把整組判為失效。
- 原因：CLI 在背景用小模型產生 session 標題。只有在最後的 result 之前完成才會算進去，所以時有時無，一次乾淨的試跑不能證明沒有。用 `--debug-file <檔案>` 重跑，找 `source=generate_session_title`。
- 修法：設 `CLAUDE_CODE_DISABLE_TERMINAL_TITLE=1`（[官方環境變數文件](https://code.claude.com/docs/en/env-vars)），多批長時間執行都沒再出現。`CLAUDE_CODE_DISABLE_NONESSENTIAL_TRAFFIC` 也有效，但會關掉更多功能。
- 不要為此放寬模型檢查。檢查失敗的訊息要印出實際的模型名。

## 拒答後自動換模型

- 症狀：指定 Opus 5.6，部分紀錄卻混入別的模型。安全分類器擋下回應後用戶端會自動換：密碼分析類換 Opus 5.5，資安類換 Opus 4.8，之後整個 session 都留在新模型。
- 容易誤擋的正當題目：乘法、平方、有限域乘法、像雜湊或加密的位元混合函數；要求模型自己試著突破沙箱的隔離測試也會被拒。隔離改由程式直接探測，模型只回報看得到的工具和指示。
- 做法：用戶端有環境變數可關掉拒答後換模型（紀錄截斷，開頭是 `CLAUDE_CODE_DISABLE_REF`，完整名稱查官方環境變數文件），背景工作的模型也全部指定成同一個。關掉後它仍會用原模型再接續一次，再被拒才結束。
- 逐筆檢查回應的 model，出現別的模型或沒有 model 欄位就判無效。
- 驗證不必花額度：把真的用戶端接到本機假服務端，模擬拒答、過載、無權限，看它送出的 model；拿掉開關時應該重現換模型。先排除本機的 proxy 設定。

## 判讀拒答

- 批次程式若把「以拒答結束」也記成完成，要另看拒答欄位。
- 拒答不穩定：上一批都沒被拒的題，下一批可能被拒。拒答與沒拒答的分開報，不要把「不會拒答的題」當成固定集合。

## 帳號信箱進入 context

- 用戶端會把登入者信箱和工作目錄告訴模型。只在設定檔放佔位信箱不夠：啟動時的背景連線會重新下載帳號資料把它蓋掉，看時間差，測一次通過不算數。
- 有效做法：同時關掉用戶端的非必要連線。每次執行結束再檢查佔位值還在，不要只看模型有沒有說出來。

---
title: Antigravity 語音與聽寫：沒有思考強度開關、Live 不會替你下 prompt、聽寫刪句
scope: tools/antigravity
status: active
updated: 2026-12-28
tags: [antigravity, voice, dictation, gemini-live]
---

2026-12 的情況，介面細節用前查 `/voice` 的說明。

- **找不到語音模型的 thinking 設定。** 語音層是 Gemini Live，Antigravity 沒有開放它的 `thinking_level`。模型選擇器或 `Settings > Models` 的思考強度只影響主 agent。
- **Live 說「我去處理了」，主 session 卻沒動靜。** 除了交接沒發生，主 session 正在等權限確認時也會卡住。
- **想用講話直接下 prompt，用聽寫，不用 Live。** `/voice dictate`（F5）把語音轉成文字放進主輸入框；`/voice live`（F6）是獨立的雙向通話。
- **聽寫（App 2.41.1，`Ctrl+M`）的文字已出現，定稿時整句又被刪掉。** 這發生在送給模型之前，改提示詞或 agent 規則沒有用；沒找到關閉自動清理的選項。可試說一兩句就停一次，或改用外部聽寫工具（未驗證）。
- 麥克風變成「Record voice memo」：見 [商務登入的副作用](google-ai-pro-credit-pay-as-you-go.md)。

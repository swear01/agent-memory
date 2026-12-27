---
title: 讓 Haiku 用真題驗證大抄：context 塞滿、誤報 WRONG 與 MISSING
scope: global/workflows
tags: [claude-code, subagent, haiku, verification, cheat-sheet]
status: active
updated: 2026-12-28
---

# 讓 Haiku 用真題驗證大抄

- **任務切到一個 agent 只拿一道真題和一個文件區段**，不上網、不改稿，工具只給讀檔和本機計算。要求短答 `ANSWER / LINES USED (file:line) / WRONG / MISSING / UNCLEAR`。「讀整份＋找題＋解題＋驗證」交給一個 Haiku 時，context 反覆塞滿，重開也一樣；切小後一百多題都跑完，不必換較大的模型。
- 模型報 `WRONG` 時先獨立計算或對官方解答。誤報來源：PDF 欄位錯位、定義不同、把 don't care 算成 onset。模型只讀一區時，`MISSING` 要先查完整文件。
- 真正抓到的錯多半是三種：抄錯官方範例、規則漏了前提、漏掉邊界情況（例如 n = 1）。校對時優先看。
- 自己出的題也會錯（曾出過 onset 和 offset 重疊的題）。出題後先用程式檢查條件是否一致。
- 剛寫好的自訂 agent 在同一個 session 會回 `Agent type '<name>' not found`，當下改用 general-purpose 並指定 Haiku。
- `Concurrent subagent limit reached` 時等有人跑完再補，不要立刻重試；上限由 `CLAUDE_CODE_MAX_CONCURRENT_SUBAGENTS` 調整。

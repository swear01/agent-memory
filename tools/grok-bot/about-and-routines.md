---
title: 用 gbot 讀寫 Grok Bot 的 about（Instructions）與 Routines 排程
scope: tools/grok-bot
status: active
updated: 2026-12-24
tags: [grok-bot, gbot, about, description, instructions, routines, 排程, rules]
---

# Grok Bot 的 about 與 Routines

用 `gbot`（npm `@tea-agent/grok-bot-cli`），不要用桌面點擊。

## about

- `gbot bots list --json` 讀，`gbot bots update <id> --description "<全文>"` 寫。`description` 就是 App 裡的 about／Instructions，寫入會整段取代，先備份 list 的輸出。
- 常回 `The operation was aborted due to timeout` 或 `Agent render elapsed time exceeds 60000ms`。直接重試，再用 list 逐字比對；逾時不代表有沒有寫進去。
- `gbot thread <id> --json` 可看 Bot 平常被拿來做什麼，再決定 about 要不要寫。

## 排程

- gbot 沒有排程指令。用 `gbot send` 請 Bot 自己改，並請它把排程寫成 JSON 檔傳回 Mac：名稱、是否啟用、時間、下次執行、Instructions 全文。
- 傳回的檔案要跟原稿逐字比對，不能只信 Bot 說「完成」。改之前先用同樣方式匯出備份。

## 內容放哪裡

- about：角色、使用者背景、要先讀哪個檔、哪些事要先經同意。skill 或規則檔已有的內容不要重抄。
- 規則檔 `rules.md`（在 Bot 的電腦上）：多個排程共用的條件與回報格式。面試、好康、活動 Bot 有，about 和排程都叫它先讀，改條件只改這份。
- 排程：只寫這一班要做的事。要穩定執行，就把抓取寫成程式並逐項留紀錄，Bot 只負責判斷；失敗與沒跑要分開回報。
- 用途單純、排程已寫完整，或本來就什麼都做的 Bot，about 可以留空或維持預設。
- 使用者要短、用繁體中文、只留重要資訊。

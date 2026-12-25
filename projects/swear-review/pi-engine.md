---
title: Swear Review 的 Pi 引擎：關思考參數、平行度與 Haiku 查證
scope: projects/swear-review
status: active
created: 2026-12-25
updated: 2026-12-26
tags: [swear-review, pi, deepseek, gateway, reasoning]
---

Pi 是唯一的審查引擎；OCR 與 ChatGPT 備援已移除，其他 swear-review 筆記裡的 OCR 逾時、`--effort`、輸出格式內容只適用於舊版。`config.yaml` 只在啟動時讀取，改完等佇列清空再重啟。退回仍含 OCR 的版本時，設定裡要有 `review.engine: pi`，否則會改用 OCR。

- **調整速度與深度。** `pi.split` 把改動檔案分組，每組各跑三路；`workers.max_review_jobs` 是同時審的 PR 數。瓶頸是上游額度，不是主機的 CPU 或記憶體。出現 429 時先調低 `split`。不要靠縮短 `find_seconds` 加速，大 PR 的嚴重問題會漏得更多。agent 幾乎會用滿給它的時間，所以不到 400 行的 PR 由程式自動縮短；懷疑時間不合理時看 log 的 `pi review started`（`findSeconds`、`passes`）。
- **大 PR 報 0 個問題，懷疑沒真的審。** 看服務 log 的 `pi agent finished`：每一路的 `turns`、`toolCalls`、`cut`。有幾十次 tool call 且沒有 `pi review pass gave no result`，才是真的讀過。
- **Agent 到時間卻交不出結果，請求全是 200。** 上游忽略了關思考的參數，額度都花在思考。各上游要的值不同，所以 `pi.no_thinking_params` 是清單，HTTP 400 時換下一組：
  - Command Code 忽略 `thinking: {type: disabled}`，要送 `reasoning_effort: "off"`。YAML 裡 `"off"` 要加引號。
  - OpenRouter 對 `off` 回 400，只收 `none`。
  - Radeon 也拒絕 `off`；`none` 會被 CLIProxyAPI 改寫成 `low`，而 `low` 幾乎不減少思考。
  - 關思考只用在最後交答案的那一步；找問題與查證時保留思考。
- **摘要寫 `N findings total`，行內留言卻是 0。** 先看服務 log 的 `deduped` 與 `inlineFailed`。去重只比對路徑、類別與行範圍重疊，不看內容，所以在有舊留言的 PR 上重審會全部略過，且略過的 finding 不會存進 DB。要看 Pi 的留言品質，選沒有舊留言的 PR。
- **誤報被貼出來，或嚴重度標太高。** 查證者是 `pi.verify_model`（`claude-haiku-5-5`），不設就由找問題的同一個模型自己查。不要退回 DeepSeek 自查：它會放行約一半的錯誤意見，Haiku 約一成，也快得多，代價是多刪幾條次要的真問題。看 log 的 `pi finding confirmed`／`pi finding refuted`，裡面有理由、依據（`proof`）與改過的嚴重度。
  - 流程要先合併重複再查證。每份各自查證時，只要一個查證者判錯就會貼出來；也不要改成「有人駁回就刪」，那會刪掉真問題。
  - Haiku 會以服務條款拒答部分內容（逆向工程、比較模型輸出的程式碼），屬正常，會改由主模型判斷；`pi verification gave no verdict` 很多時審查會變慢。
- **審查比 `find_seconds` 久很多。** 它是軟上限，進行中的請求不會中斷，超過 20%（最多 45 秒）才切，之後還要寫答案。主要花在模型生成，不是排隊或 CPU。
- 試審前再確認 PR 還開著；已合併的 PR 只會得到 `PR is not open`。

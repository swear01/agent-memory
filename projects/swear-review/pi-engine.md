---
title: Swear Review 的 Pi 引擎：關思考參數、試審與查證
scope: projects/swear-review
status: active
created: 2026-12-25
updated: 2026-12-25
tags: [swear-review, pi, deepseek, gateway, reasoning]
---

`review.engine: pi` 可設全域或單一 repo，預設是 `ocr`。改 `config.yaml` 後要重啟服務才會讀到，先等佇列清空。

- **Agent 到時間卻交不出結果，請求全是 200。** 上游忽略了關思考的參數，額度都花在思考。各上游要的值不同，所以 `pi.no_thinking_params` 是清單，HTTP 400 時換下一組：
  - Command Code 忽略 `thinking: {type: disabled}`，要送 `reasoning_effort: "off"`。YAML 裡 `"off"` 要加引號。
  - OpenRouter 對 `off` 回 400，只收 `none`。
  - Radeon 也拒絕 `off`；`none` 會被 CLIProxyAPI 改寫成 `low`，而 `low` 幾乎不減少思考。
  - 關思考只用在最後交答案的那一步；找問題與查證時保留思考。
- **摘要寫 `N findings total`，行內留言卻是 0。** 先看服務 log 的 `deduped` 與 `inlineFailed`。去重只比對路徑、類別與行範圍重疊，不看內容，所以在有舊留言的 PR 上重審會全部略過，且略過的 finding 不會存進 DB。要看 Pi 的留言品質，選沒有舊留言的 PR。
- **確認是哪個引擎跑的。** 摘要寫 `Engine: Pi …` 才是 Pi，寫 `OCR: …` 是舊引擎；部署前排入的 job 仍由舊版執行。
- 試審前再確認 PR 還開著；已合併的 PR 只會得到 `PR is not open`。

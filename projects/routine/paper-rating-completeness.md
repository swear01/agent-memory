---
title: "Routine 論文細項評分缺漏與補評"
scope: projects/routine
status: active
updated: 2026-12-22
---

- 日報有論文總分但缺星等時，先讀 GitHub Actions 的 `daily-report` artifact，分開檢查四個細項缺漏、有效空選擇、來源或模型失敗，以及 Discord 送出。
- 目前沒有保存 raw reply，缺 key 或格式不符的回覆也未被隔離。
- 選文模型要產出四個細項。只補評入選文章的缺漏一次，保持排名、總分及現有細項。仍缺時顯示「未提供」。
- 來源成功且選擇經驗證為空時保持靜默。空陣列本身不能證明來源查詢完整，也不能吞掉 timeout 或限流。
- Dry run 核對 artifact 的排序、總分和細項；正式 Discord delivery 另外分開驗證。

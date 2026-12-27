---
title: arXiv API 回 406：LLM 產生的查詢夾了布林語法
scope: domains/other
status: active
updated: 2026-12-28
tags: [arxiv, api, llm, search]
---

用排程程式連續查 `https://export.arxiv.org/api/query` 時的問題（2026-05）。

- **LLM 產生的查詢回 406。** 查詢裡夾了 `AND`、`OR` 和括號，再套進自己的查詢語法就壞了。在 prompt 要求只輸出關鍵詞，布林語法由程式組。

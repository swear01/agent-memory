---
title: 對話紀錄做 embedding：去掉圖片後殘留的 metadata、splitter 極慢與長跑續跑
scope: domains/llm-inference
status: active
updated: 2026-12-28
tags: [redaction, embedding, tokenizer, sqlite, resume]
---

# 對話紀錄做 embedding 前的檢查

- **文字 redaction 掃描全綠，內容仍有圖片、音訊、影片的 data URI。** 只去掉 bytes 仍會留下 `input_image` metadata 和空的媒體容器，也要拒絕；同時保留 caption 與並列的文字。
- **Unicode splitter 最後才檢查大小，tokenizer 先吃進數 MB。** 先用字元上限縮窄 binary search 的候選，再建立或 tokenize 字串。
- **長跑續跑。** 交給 enabled user service，用 bounded restart 與「已完成就跳過」的 `ExecCondition` 管理，以一個來源為單位 commit。


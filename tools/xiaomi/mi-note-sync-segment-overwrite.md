---
title: 小米雲筆記同步輸出與長錄音分段覆蓋
scope: tools/xiaomi
status: active
created: 2026-12-01
updated: 2026-12-22
tags: [xiaomi, mi-note, sync, transcript]
---

# 小米雲筆記同步輸出與長錄音分段覆蓋

長錄音同步後的 Markdown 檔會被覆蓋成只剩尾段。後處理要直接讀取 `public/data/notes.json`，不要讀同步產出的 Markdown。

## 同步工具與 skill

- 本地工具位於 `~/Documents/mi-note-export`。
- 端到端流程與腳本已整理為專案內 skill：`<project-root>/.agents/skills/mi-note-sync/SKILL.md`。

## 同秒分段覆蓋

- 小米筆記對超過 20,000 字的長錄音，會在同一秒自動切分成多筆筆記。
- `apps/node/dist/sync.js` 產出的 Markdown 檔名只精確到秒，所以後段直接覆蓋前段。例如 58KB 錄音被 108B 尾段覆蓋。
- 後處理一律直接讀取 `public/data/notes.json`，依毫秒 `createDate` 與數值 `id` 排序，拼接 20,000 字分段，並移除完全重複與前綴重複（見 `scripts/prepare_transcripts.py`）。

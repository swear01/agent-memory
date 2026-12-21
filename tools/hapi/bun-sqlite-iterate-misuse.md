---
title: Bun SQLite 快取 iterator 查詢出現 bad parameter or other API misuse
scope: tools/hapi
status: verified
created: 2026-09-09
updated: 2026-12-22
tags: [hapi, bun, sqlite]
---

# Bun SQLite 快取 iterator 查詢出現 bad parameter or other API misuse

本機 Bun 1.3.14 實測：使用快取的 `db.query(...).iterate()`，找到第一筆即 return 後，重複查詢可能報 `bad parameter or other API misuse`。

改用獨立的 `db.prepare`，並以 try/finally 呼叫 `statement.finalize`。仍逐筆 decode，並於首筆有效內容停止，不載入完整 transcript。

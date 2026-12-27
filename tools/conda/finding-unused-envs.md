---
title: 判斷共用主機上哪些 conda 環境沒人用：盤點本身會把 atime 全改成今天
scope: tools/conda
status: active
updated: 2026-12-28
tags: [conda, atime, relatime, nfs, cleanup]
---

- 在 `relatime` 的掛載上，盤點時讀檔、列目錄就會更新 atime。曾有 125 個環境掃完全部變成「今天用過」，原本的紀錄也沒了。要取 atime，第一步就只用 `stat` 看固定的檔案（例如 `bin/python`）。
- `<env>/conda-meta/history` 的 mtime 讀取不會改動，但它是「上次安裝或更新套件」，不是「上次使用」，只能列為詢問名單。

---
title: 單列數百 MB 的 JSONL、Jackson heap OOM：先查同一物件被重複轉成字串
scope: tools/java
status: active
updated: 2026-12-28
tags: [java, jackson, jsonl, oom, streaming]
---

改成串流寫出（要關掉 `JsonGenerator.Feature.AUTO_CLOSE_TARGET`，否則第一列寫完 Writer 就被關）只省掉一份字串，JSON tree 本身還在記憶體裡。先查 tree 裡有沒有重複內容：一個約 663 MB 的列中，同一個 48 MB 字串出現 13 次，因為每個子項都各自把同一個大物件轉成字串。用函式內的 `IdentityHashMap<物件, String>` 讓同一物件每列只轉一次；不同物件不要假設等價。這減少記憶體，不改變輸出大小。

## 診斷巨大的檔案

用 mmap 掃描，以固定大小的區塊計算各欄位的 hash，找出重複的值，再分開看輸出重複與記憶體配置。

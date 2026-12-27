---
title: "QMD 在沒有 GPU 的主機逾時：改用 BM25，向量在別台算"
scope: tools/retrieval
status: active
updated: 2026-12-28
tags: [qmd, cpu, bm25, vsearch, embedding, timeout]
---

# QMD 在沒有 GPU 的主機逾時：改用 BM25，向量在別台算

- QMD 2.8.3 的 `query` 和 `vsearch` 都會先跑 1.7B 模型做查詢擴寫，跳過 rerank 或停止文件 embedding 都避不開。沒有 GPU 時用 `qmd search "關鍵字" -c <collection>`。
- 可以用 wrapper 把 `query`、`vsearch` 轉成 `search`，避免 agent 誤觸：結構化查詢取第一個非空的 `lex:`，否則取第一個子句。wrapper 要在 stderr 說明已改走 BM25，因為 `vec:` 沒有真的做向量搜尋。
- 新筆記只跑 `qmd update` 就搜得到；pending 的向量不影響 `search`。在 2 vCPU 的 aarch64 上跑完整 `qmd embed`，20 分鐘仍未完成，還拖慢同機的其他工作。
- 向量在有 GPU 的主機算好，再複製靜止的索引過來，見 [snapshot 規則](../../domains/llm-inference/qmd-snapshot-portability.md)。實際 `models.embed` 設定可以覆蓋環境變數，兩邊都要核對。

## 搜不到剛更新的內容，或 `No collections`

自訂 `QMD_CONFIG_DIR`／`XDG_CACHE_HOME` 時，漏掉這些環境變數的 `qmd update` 不報錯，只會更新空的預設索引。先核對環境變數，不要往預設索引加 collection。可把 `~/.config/qmd` 和 `~/.cache/qmd` symlink 到正式位置，讓裸 `qmd` 也走同一份。

私人細節：用 qmd.sh --private 搜尋「QMD 逾時 BM25」

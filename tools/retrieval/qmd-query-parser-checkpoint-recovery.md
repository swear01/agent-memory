---
title: QMD 的 vec 查詢含 -version 這類旗標時被拒絕
scope: tools/retrieval
status: active
updated: 2026-12-28
tags: [qmd, retrieval, evaluation, query]
---

# QMD 的 vec 查詢含 -version 這類旗標時被拒絕

以下是所用 QMD 版本的行為，其他版本未必相同。

- `vec` 文字中的 `ant -version` 被 validateSemanticQuery 當成不支援的負向條件。命令列旗標要加上 code delimiters。
- 詞彙查詢的 `Major／Blocker` 會被 sanitizeFTS5Term 併成 `MajorBlocker` 而查不到。全形斜線改成空格。
- 檢索評測中只調整 query，不改筆記來迎合查詢，也不放寬 top10、精確文件身份或全文比對。

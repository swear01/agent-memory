---
title: "QMD 查詢語法失敗要保留已通過的回讀進度"
scope: tools/retrieval
status: active
updated: 2026-12-22
---

# QMD 查詢語法失敗要保留已通過的回讀進度

症狀一：vec 文字中的 `ant -version` 被已安裝 QMD 的 validateSemanticQuery 當成不支援的負向條件。
症狀二：詞彙查詢中的 Major／Blocker 經 sanitizeFTS5Term 移除全形斜線後變成 MajorBlocker，與索引分詞不符。
以上是所用 QMD 版本的行為，其他版本未必相同。

## 處理方式

- 分開檢查查詢剖析、詞彙匹配與文件內容。
- 把命令列旗標當作字面內容，加上 code delimiters；詞彙查詢中的全形斜線改成空格。
- 只調整 query，不改筆記來迎合查詢，也不放寬 top10、精確文件身份或全文比對。

## 續跑

- 每次失敗都保存原始錯誤輸出與雜湊。
- 核對已完成前綴的筆記身份、內容雜湊及回讀結果後，只續跑未完成的部分。不重做已成功的部分，也不重新 embed。

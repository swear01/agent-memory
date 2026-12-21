---
title: "Help 內的 unsat 字串不能當 solver verdict"
scope: tools/testing
status: active
updated: 2026-12-21
---

# Help 內的 unsat 字串不能當 solver verdict

助手承認測试呼叫 pono 時用了錯誤 flag，工具印出 help，測試卻把 unsat core 子字串當成 UNSAT 成功。

先核對執行狀態與輸出格式，再解析完整 verdict；usage/help、parser error 與 solver 結果必須分開。用錯誤參數輸出的 help 做負例，不能只測正常結果。

未驗證。

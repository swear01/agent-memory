---
title: "失敗收集器須辨識各種正式 failure 格式"
scope: tools/testing
status: active
updated: 2026-12-22
---

# 失敗收集器須辨識各種正式 failure 格式

症狀：`collect_failures` 只匹配 Case-B 的 test FAILED 行，漏掉 Case-A 的 trace mismatch。收集結果中仍有三個 bucket 為零。

- 以實際來源日誌核對各類 failure 的解析與帳冊對應。保留 mismatch 和 assertion failure 的格式測試。
- 零結果先檢查收集器是否漏讀，不能直接當成 patch 無效，也不能直接判為測試映射錯誤。
- 缺少 patch-bucket 欄位是另一項 schema 問題，不併入這個根因。

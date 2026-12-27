---
title: "Mermaid 錯誤圖手測看不出修復前後差別（suppressErrorRendering），以及負零的 property test 兩側一起錯"
scope: tools/testing
status: active
updated: 2026-12-28
tags: [testing, mermaid, suppressErrorRendering, regression, manual-test]
---

# Mermaid 錯誤圖手測，與負零的 property test

- property test 的期望值若用同一組運算產生，兩側會一起錯而通過。例：向量 negate 與旋轉產生 `-0`，`Object.is` 能區分正負零，但兩側都是 `-0`。期望值要獨立寫出；契約要求正零時在建立向量處正規化（未驗證），不要刪掉零案例。

## 實例：Mermaid 的錯誤圖

連續三個手測範例，使用者都看不出修復前有問題，因為元件原本就有 fallback。重看 issue 截圖才發現，那是 Mermaid 自己畫的錯誤圖（`Syntax error in text / mermaid version 11.14.0`），要加的是 `mermaid.initialize({ suppressErrorRendering: true })`。用 11.14.0 比對 `flowchart TD` 加 `A[Start --> B`：設 `false` 會留下錯誤 SVG，設 `true` 不會。

- 檢查 DOM 用 `document.querySelector('svg[aria-roledescription="error"]')`。搜尋整頁文字會誤判，聊天內容可能含同一句話。
- `suppressErrors` 是 `mermaid.parse(code, { suppressErrors: true })` 的選項，放進 `initialize` 會型別錯誤。

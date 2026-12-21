---
title: "去修飾規則不能把所有 dollar 前綴視為內部符號"
scope: projects/pono-llm
status: active
updated: 2026-12-21
---

# 去修飾規則不能把所有 dollar 前綴視為內部符號

歷史助手指出排除樣式把以 $( 開始的函式脈絡變數也排掉，與應排除的 $string.const 混為一類。

以該輸出格式實際語法區分前綴，加入相鄰合法與應排除名稱的對照；pattern 命中數不代表抽出的變數語意正確。未驗證。

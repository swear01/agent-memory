---
title: "pono-llm 解析器與 stdout 輸出契約"
scope: projects/pono-llm
status: active
created: 2026-09-16
updated: 2026-12-22
tags: [pono-llm, parser, btor2, smt, stdout]
---

# pono-llm 解析器與 stdout 輸出契約

## BTOR2 行尾缺 newline，parser 報錯

- 症狀：pono stderr 指出 BTOR2 行尾缺 newline，stdout 顯示 error 與 b0。診斷為缺少 trailing newline。
- 生成或追加 BTOR2 後，先檢查完整檔案語法與末行終止，再執行 solver。
- Parser failure 必須保留為輸入失敗，不能從相鄰 solver 摘要補出 verdict。
- 修後結果未驗證。不採用相鄰自述的普遍加速、任意硬體適用或 soundness 結論。

## 去修飾規則把 `$(` 前綴當成內部符號

- 症狀：排除樣式把以 `$(` 開始的函式脈絡變數也排掉，與應排除的 `$string.const` 混為一類。
- 依該輸出格式的實際語法區分前綴，並加入相鄰合法名稱與應排除名稱的對照。
- Pattern 命中數不代表抽出的變數語意正確。此修法未驗證。

## 讀取 INVAR 時不能把 Bool 再當 BV1 比較

- 症狀：原始 Z3 traceback 顯示 parse_invar 把外層 Bool 的 INVAR 再包成與 `#b1` 的比較，兩個案例都因 Bool／BitVec1 型別不相容而失敗。parser 多包了一層。
- 依實際 SMT sort 處理公式，不要因為內部含有 bitvector 就推論整個 expression 是 BV1。
- Parser 可讀且負例遭拒，不等於 checker 完整合格，也不證明原電路不安全。
- 真有效 invariant 的正例尚未測試。

## Preprocess stdout 混入診斷，導致下游把整段當檔名

- 症狀：使用者的 shell 管線把 preprocess stdout 當 constrained file。模型路由與 invariant 診斷一起流入 stdout，後續程式把整段當檔名而退出。
- 沿所有被呼叫的 helper 把診斷導向 stderr，stdout 只輸出約定的結果。
- Consumer 要核對退出狀態與檔案存在。
- Solver 拒絕候選 constraint 與檔名污染是獨立問題。
- 乾淨 stdout 與端到端成功尚未驗證。

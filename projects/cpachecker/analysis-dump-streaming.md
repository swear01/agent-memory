---
title: VGuide JSONL streaming 與 Writer ownership
scope: projects/cpachecker
status: active
updated: 2026-12-22
---

大型 refinement dump 若先呼叫 `ObjectMapper.writeValueAsString(row)` 再寫檔，會在既有 JSON tree 之外另外配置完整的 serialized String。ECA replay 曾在這條路徑出現 heap OOM。

## 串流寫入

- 來源：`src/org/sosy_lab/cpachecker/cpa/predicate/vguide/VGuideAnalysisDumper.java`。writer 是 UTF-8 append BufferedWriter，直接串流 JSON。
- 若呼叫端還要寫 JSONL 換行，要讓 Jackson 保留外層 Writer 的 ownership：

```java
JSON.writer().without(JsonGenerator.Feature.AUTO_CLOSE_TARGET).writeValue(writer, row);
writer.write('\n');
```

- 外層 try-with-resources 負責 close。停用 generator 的 AUTO_CLOSE_TARGET 不代表檔案不會被關閉。
- 驗證時用多行 row、Unicode 與 escaping、大內容、close/reopen 與 append failure，確認既有完整行仍保留。
- 這個改動移除了完整的 serialized String，但沒有移除原本的 JSON tree，也不保證任意大的資料不會 OOM。
- 對實際 ECA replay 的效果尚未驗證。

## 重複的 block formula 字串

- 一個約 663 MB 的 ECA refinement row 中，一個 47,971,285 bytes 的 JSON 字串值出現 13 次：`block_formulas[1].smt` 一次，十二個 `validated_predicates[*].block_formula_smt`。
- 串流 JSON 不會消除這些重複，因為 tree 內已先建立這些重複 String。
- `validatedPredicatesJson` 內有一個函式內的 `IdentityHashMap<BooleanFormula,String>`。同一個 block formula 物件每個 row 只 stringify 一次。不同物件不假設語意等價，下一個 row 會重新計算。
- 這個快取不改變輸出欄位、順序、字串值或檔案大小，也不能宣稱 OOM 已治癒。
- 回歸測試在 `VGuideAnalysisDumperTest` 中，檢查同物件重用、不同 block 保留、跨 row 不重用，以及 JSON 值相同。

## 診斷巨大 dump

- 再次診斷巨大 dump 時，先按 JSON 欄位與內容 hash 區分輸出重複與記憶體配置。
- 不要用一般 JSON load，或切出完整大字串，來做「低記憶體」分析。
- 一個 report-local 的 stdlib profiler 使用 mmap 掃描與固定大小的 memoryview hash chunks。證據：`<experiments-root>/reports/issue248-dump-20260910/REPORT.md`；原始 refinement SHA-256 `61e9001439dfc241a1cd940fd1b3d07277a423c44ec1d6dd9a072f5180e13854`。

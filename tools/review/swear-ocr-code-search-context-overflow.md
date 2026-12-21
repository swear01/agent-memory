---
title: OCR code_search 回傳超大單行生成檔，導致 review 結果 partial
scope: tools/review swear-review and Open Code Review
status: active
created: 2026-12-11
updated: 2026-12-22
tags: [ocr, code-search, context-compression, partial-review, minified-json]
---

# OCR code_search 回傳超大單行生成檔，導致 review 結果 partial

症狀：review 結果為 `partial`，coverage failures 列出 `tools/stars/*/N.json` 這類單行生成 JSON，原因是 `stopped because context compression exceeded its threshold`。

## 判斷與機制

- 失敗的檔案本身很小，有的只有 590 B；163 KB 的檔案反而審查成功。問題不在被審檔案的大小，而在審查過程中 tool 回傳的內容太大。
- OCR 1.13.13 的 `code_search` 最多回傳 100 個 match，但每行長度完全不截斷。單行生成檔的 match 很長，搜尋 `decoder` 時回傳可達約 1.6 MB。
- 結果加入對話後超過 `MAX_TOKENS 200000 × 0.8`，壓縮也降不下來。`addNextMessage` 回 false，觸發 StopCompression。
- `file_read` 有每行 2 KB 與每次 256 KB 的上限，不是這個問題的原因。

## 修法

- 根本修法是把 Oracle 的 OCR 升到 v1.14.11 以上。上游在 v1.14.11 起修正，literal 與 regex 搜尋都只回傳命中點前後最多 512 B。
- Repo 端的緩解是用 `.opencodereview/rule.json` 排除生成檔。例：game_per_week 排除 `compression-is-intelligence/tools/stars/**` 後，preview 的選入檔案從 138 降到 42。
- rule.json 只影響選檔。`code_search` 仍會 grep 整個 repo，所以審 `.py` 時仍可能碰到這些生成檔。

## 診斷

- 失敗清單從 `journalctl -u swear-review` 的 `coverage.failures` 讀取。workspace 會被清掉，事後無法取得 session。
- 估計 `code_search` 的回傳大小：`git grep -n --max-count 101 -F <key> <sha> | head -100 | wc -c`。

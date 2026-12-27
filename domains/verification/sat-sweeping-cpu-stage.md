---
title: SAT sweeping 的 CPU SAT 階段很慢：改用 citten、不設層 barrier、限制編碼成本
scope: domains/verification
status: active
updated: 2026-12-28
tags: [fraig, SAT, CaDiCaL, AIG]
---

- 剩餘候選配對達百萬時多半是假候選，先加強反駁，不要直接加 SAT 執行緒。
- **每對新建一個 CaDiCaL `Solver` 太重。** CaDiCaL 3.1.0 內附的 `citten` 較輕，可每個 thread 一個並重用。它沒有 conflict limit，要自己補。
- **工作量上限要包含編碼。** 大 cone 光是編碼就可能要數秒。把子句 literal 數和求解步數都納入上限。
- **不要按層設 barrier。** 依 (level, ID) 排成一條佇列，編碼時不等尚未完成的較低配對。少了已證的等價只會讓題目變難：UNSAT 仍是證明，SAT 仍是真反例。撞到上限且當時跳過了未完成工作，才值得重試。
- **這種做法的結果不隨執行緒數改變，只在沒有配對撞到上限時成立。** 測試決定性時同時檢查未決數為 0。
- 在 CMake 啟用 C 語言來編 C 求解器時，C 編譯器可能被選成 clang。和 C++ 編譯器一起明確指定。

私人細節：用 qmd.sh --private 搜尋「fraig SAT 階段」

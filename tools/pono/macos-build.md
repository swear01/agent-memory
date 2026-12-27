---
title: 編譯 Pono／smt-switch 失敗：macOS 的 gmpxx.h 與 fmt、Ubuntu 22.04 的 __isoc23 符號與 GMP
scope: tools/pono
status: active
updated: 2026-12-28
tags: [pono, cvc5, smt-switch, bitwuzla, libpoly, gmp, glibc, bison, macos, ubuntu]
---

# 編譯 Pono 與 smt-switch

## macOS（Homebrew）

2026-05 編譯成功，`counter.btor` 得到 sat，`counter-true.btor` 得到 unsat。遇到的錯誤：

- **libpoly 因 `gmpxx.h` 的 `operator"" _mpf` 失敗。** 在 `FindPoly.cmake` 對 Apple 傳 `-Wno-error=deprecated-literal-operator`。
- **fmt 的 `char_traits` deprecated。** `CXXFLAGS` 加 `-Wno-deprecated-declarations`。

`ic3ia` 停用了 `predecessor_generalization`，掛在那裡的 hook 不會被呼叫；要攔所有 IC3 變體的 CTI，放在 `reaches_bad()`。

## Ubuntu 22.04：smt-switch 連結 Bitwuzla 失敗

- **症狀：** 建 Pono／smt-switch 的 CVC5＋Bitwuzla Python binding 時，連結缺 `__isoc23_*` 符號。
- **原因：** `deps/smt-switch` 裡現成的 Bitwuzla 靜態庫引用了本機 glibc 2.35 沒有的符號。
- **第二關：** 在本機重編同一份原始碼，又因要求 GMP ≥ 6.3 而停下；Ubuntu 22.04 只有 6.2.1。
- **做法：** 在獨立的 prefix 編 GMP 6.3，再編 Bitwuzla，最後重跑原本的 build。不必換 solver，也不必動系統套件。之後 smt-switch、Pono C++ 與 Python binding 測試都通過。
- 沒裝 `smt_switch` Python binding 時，Pono 的 `pytest tests` 會有 9 個 collection error。這是環境缺件，不是程式改壞。

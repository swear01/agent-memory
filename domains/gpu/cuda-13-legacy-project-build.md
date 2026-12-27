---
title: nvcc 搭配 GCC 16、GCC 11 的編譯錯誤，以及 nvcc 12.6 編錯位移
scope: domains/gpu
status: verified
updated: 2026-12-28
tags: [cuda, nvcc, gcc]
---

## 搭配 GCC 16

- nvcc 13.3 加 `-allow-unsupported-compiler` 強用 g++-16，只要 include 到 `<string>` 就編不過。CUDA 13.4 起正式支援；實測 nvcc 13.5.37 配 g++-16.2 能編 `<expected>`、`<ranges>`、`<print>`，driver 595 不必更新。
- 不能升級時：`.cu` 用 nvcc 配 g++-15，其他 `.cpp` 用 g++-16，最後用 g++-16 連結。兩邊之間只傳 `extern "C"` 函式、定寬整數、指標和 POD，不傳 `std::` 型別。

## GCC 11

- **`std::atomic<std::shared_ptr<T>>` 編不過。** GCC 11 的 libstdc++ 沒有這個特化，改用 mutex 保護指標交換。
- **CUDA 11.5 配 GCC 11，`std_function.h` 報 parameter pack 錯誤。** `.cu` 只留 kernel，對外開 C 介面；host 邏輯放 `.cpp` 用 g++ 編，最後連結。

## nvcc 12.6 編錯位移

換用 nvcc 12.6 後才出現 illegal memory access：曾確認它把 32 位的 `lit << 1` 再右移時的遮罩丟掉。換版本對照，不能換時改寫該式。

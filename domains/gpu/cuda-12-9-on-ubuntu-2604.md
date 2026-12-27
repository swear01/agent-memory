---
title: Ubuntu 26.04 安裝 CUDA 12.9（Pascal 顯卡）：g++-14 與 glibc 2.43 標頭修補
scope: domains/gpu
status: active
updated: 2026-12-28
tags: [cuda, nvcc, gpu, pascal, runfile, glibc, gcc]
---

以 Ubuntu 26.04、glibc 2.43、系統 gcc 15、driver 580 實測。

- NVIDIA 的 ubuntu2604 repo 沒有 12.x 套件，要用 runfile；加 `--silent --toolkit --toolkitpath=/usr/local/cuda-12.9 --override` 只裝 toolkit，不動 driver。
- 12.9 不支援 gcc 15：設 `NVCC_PREPEND_FLAGS="-ccbin /usr/bin/g++-14"`。使用者自己再指定 `-ccbin` 時以使用者的為準，nvcc 只多一行 incompatible redefinition 警告。
- **連 g++-13、g++-14 都編譯失敗，錯在 `math_functions.h`**：glibc 2.43 把 `rsqrt`、`rsqrtf`、`sinpi`、`sinpif`、`cospi`、`cospif` 宣告成 `noexcept`，和 `targets/x86_64-linux/include/crt/math_functions.h` 衝突。備份原檔後，在這 6 行加上 `noexcept (true)`。重裝或更新 12.9 會覆蓋修補，要重新套用。

私人細節：用 qmd.sh --private 搜尋「本機軟體現況 CUDA 12.9」

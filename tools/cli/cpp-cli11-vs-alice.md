---
title: C++ 互動加批次 CLI：CLI11 配自寫命令迴圈，不用 alice
scope: tools/cli
status: active
updated: 2026-12-28
tags: [CLI11, alice, C++23, CUDA]
---

要做同時支援互動與批次、共用同一份指令表的 C++ 工具（類似 ABC 的 shell）時，用 CLI11 解析每條指令的參數，命令迴圈自己寫，約 100 行。

## alice（msoeken/alice）的問題

- 最後一次 push 在 2024-09，內綁舊版 CLI11 v1.3、fmt 6.2.1、nlohmann json 3.9.1，CMake 還會加入 pybind11。
- `-f` 批次模式的 `process_file` 忽略 `execute_line` 的失敗，最後回傳 0，自動化流程看不出失敗。
- `!cmd` 會直接執行 shell 指令，等於讓指令腳本能跑任意命令。

## CLI11

- v2.7.2，BSD-3，只用 header。FetchContent 固定版本時用 commit `cbd58a3`；tag 物件是另一個 hash（`919ce47`）。
- 已驗證可編譯：`g++-16 -std=c++23 -Wall -Wextra`；`nvcc --std=c++23 -ccbin g++-15`（CUDA 13.3），可搭配 `std::expected`、`std::print`。
- 檢查：批次檔中途放一條錯誤指令，程序應回非零。

## 行編輯

先用 `rlwrap <tool>`。真的要內建時選 linenoise（BSD-2、單一 C 檔）。GNU readline 是 GPL；replxx 在 2024-04 後沒有維護。

私人細節：用 `qmd.sh --private` 搜尋「CLI11 指令介面」

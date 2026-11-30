---
title: AIG GPU 專案的 CLI 用 CLI11 加自寫命令迴圈，不用 alice
scope: projects/aig-gpu
status: active
updated: 2026-11-30
tags: [AIG, CLI11, alice, CLI, C++23]
---

# CLI 選型

swear01/AIG（GPU AIG 最佳化器，C++23、GCC、nvcc、禁止 Python）的 `aig` 執行檔需要互動與批次兩種模式，並且共用同一份指令表。2026-11-30 決定改用 **CLI11 v2.7.2**（BSD-3，只用 header）解析每條指令的參數，命令迴圈則自己寫，大約 100 行。

## 為什麼不用 alice（msoeken/alice）

以下都是 2026-11-30 讀原始碼時確認的：

- 最後一次 push 在 2024-09。repo 內綁了 CLI11 v1.3、fmt 6.2.1、nlohmann json 3.9.1，`lib/CMakeLists.txt` 還會 `add_subdirectory(pybind11)`，和專案禁止 Python bindings 的規定衝突。
- `-f` 批次模式在 `include/alice/cli.hpp` 的 `process_file` 中忽略 `execute_line` 的失敗，最後回傳 0，自動化流程無法從 exit code 判斷失敗。
- `!cmd` 會直接執行 shell 指令，等於讓指令腳本能跑任意命令。
- 舊版 fmt 能否用 GCC 16 + C++23 編譯沒有驗證到：clone 外部 repo 的操作被 auto mode 擋下。

## 套用方式

- 規格寫在 AIG repo 的 `docs/architecture.md`「首版指令」一節。
- 不內建行編輯；需要時用 `rlwrap aig`。真的要內建時選 linenoise（BSD-2、單一 C 檔）。不要用 GNU readline（GPL）和 replxx（2024-04 後沒有維護）。
- 實作第一步：在 Linux 上用 `g++-16 -std=c++23` 試編 CLI11 加一個最小 REPL。

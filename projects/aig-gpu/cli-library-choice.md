---
title: AIG GPU 專案的 CLI 用 CLI11 加自寫命令迴圈，不用 alice
scope: projects/aig-gpu
status: active
updated: 2026-12-01
tags: [AIG, CLI11, alice, CLI, C++23]
---

# CLI 選型

swear01/AIG（GPU AIG 最佳化器，C++23、GCC、nvcc、禁止 Python）的 `aig` 執行檔需要互動與批次兩種模式，並且共用同一份指令表。2026-11-30 決定改用 **CLI11 v2.7.2**（BSD-3，只用 header）解析每條指令的參數，命令迴圈則自己寫，大約 100 行。

## 為什麼不用 alice（msoeken/alice）

以下都是 2026-11-30 讀原始碼時確認的：

- 最後一次 push 在 2024-09。repo 內綁了 CLI11 v1.3、fmt 6.2.1、nlohmann json 3.9.1，`lib/CMakeLists.txt` 還會 `add_subdirectory(pybind11)`，和專案禁止 Python bindings 的規定衝突。
- `-f` 批次模式在 `include/alice/cli.hpp` 的 `process_file` 中忽略 `execute_line` 的失敗，最後回傳 0，自動化流程無法從 exit code 判斷失敗。
- `!cmd` 會直接執行 shell 指令，等於讓指令腳本能跑任意命令。

## 套用方式

- 規格寫在 AIG repo 的 `docs/architecture.md`「首版指令」一節。
- 不內建行編輯；需要時用 `rlwrap aig`。真的要內建時選 linenoise（BSD-2、單一 C 檔）。不要用 GNU readline（GPL）和 replxx（2024-04 後沒有維護）。
- 2026-11-30 在 valkyrie 驗證 CLI11 v2.7.2（tag 物件 `919ce47`，commit `cbd58a3`；FetchContent 固定時用 commit）只用 header 可編譯。驗證了兩條路徑：`g++-16`（conda-forge 16.2.0，`/usr/local/bin`）`-std=c++23 -Wall -Wextra` 加 stdin REPL，解析錯誤時回傳非零；以及 `/usr/local/cuda-13.3/bin/nvcc --std=c++23 -ccbin /usr/bin/g++-15 -gencode arch=compute_89,code=sm_89` 加 `std::expected`、`std::print`，都沒有錯誤或警告。
- 2026-12-01 起開發主機改成 **athena**（RTX 4090、driver 595.91.07、CUDA 13.3、Ubuntu 26.04.1，與 valkyrie 同一套工具鏈；上面兩條路徑在 athena 也驗過）。實驗室主機的 `/home` 是同一個 NAS NFS，`~/AIG` 是同一份 clone，換主機不用重新 clone。athena 有[反覆 freeze](../../machines/athena/recurring-freeze-2026-11.md) 的紀錄，工作要常 commit/push，長時間的 benchmark 要能中斷後續跑。

## 相關：此 repo 的 PR review

- Gemini 只會留下 COMMENTED 評論，不會給出通過或不通過的最終判定，不能當作合併的通過依據。
- 合併依據用 Claude workflow：留言內容要**單獨一行** `@claude review`。寫成 `@claude review this PR` 只會被 bot 回覆用法提示，不會開始 review。
- 結果是 github-actions 的留言，格式為 `Claude review PASS|FINDINGS for commit <sha>`。（2026-11-30，PR #10）

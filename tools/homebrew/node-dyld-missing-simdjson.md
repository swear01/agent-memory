---
title: Homebrew 的 node 找不到 libsimdjson，所有 Node CLI 一起壞
scope: tools/homebrew
status: active
updated: 2026-12-28
tags: [homebrew, node, dyld, simdjson, bitwarden-cli, qmd]
---

# Homebrew 的 node 找不到 libsimdjson

- **症狀：** `dyld: Library not loaded: /opt/homebrew/opt/simdjson/lib/libsimdjson.<N>.dylib`，exit 134。外層工具的錯誤會誤導：包裝 `bw` 的密碼工具顯示「not logged in」，其實是 `bw` 啟動就 abort。
- **先查有沒有另一個 `brew upgrade` 正在跑**（推測的原因：升級到一半，node 與 simdjson 版本不一致），等它結束再試。
- **臨時繞法：** 舊版函式庫還在 Cellar 時，只對單一命令指定路徑（只補 simdjson 會接著缺 simdutf）：

  ```bash
  env DYLD_LIBRARY_PATH=/opt/homebrew/Cellar/simdjson/<舊版>/lib:/opt/homebrew/Cellar/simdutf/<舊版>/lib node --version
  ```

- 同一個變數對 `qmd` 無效，可能是經過 `/usr/bin/env` 或 `/bin/sh` 時被 macOS 清掉（推測）。這類工具改為直接用 `node <實際的 js 檔>` 執行。
- 不要把 `DYLD_LIBRARY_PATH` 寫進 shell 設定。

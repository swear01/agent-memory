---
title: ABC 改標頭後沒重編、Yosys 呼叫外部 ABC 到 synth 才失敗；mockturtle 預編譯標頭無效
scope: domains/eda
status: active
updated: 2026-12-28
tags: [ABC, Yosys, mockturtle, docker, incremental-build, PCH, CMake]
---

# 容器內增量重編 EDA 工具

情境：映像連同 object tree 與 build 目錄一起提供 ABC、Yosys、CMake 工具，改一個檔重編約 1–12 秒（映像多約 1 GB）。複製時用 `cp -a` 保留 mtime；CMake 的 build 目錄記著絕對路徑，要在使用時的同一路徑建置。否則會全部重編。

- ABC 用 `ABC_MAKE_NO_DEPS=1` 建置時不追蹤標頭相依。改了 `.h`，要 `touch` 引用它的 `.c`。
- Yosys 呼叫外部 ABC 要給絕對路徑。版本檢查會過，實際跑 `synth` 才失敗，所以自測要真的跑一次合成。

## mockturtle 的預編譯標頭（PCH）是死路

- 較重的程式在 `-O2` 要 8.4 s，解析標頭只占約 1.8 s，其餘是模板實例化與最佳化。PCH 和 ccache 對新程式幫不上忙。
- 整包 umbrella header 在 GCC 15 編不過；`bill`、`percy` 的標頭放進 PCH，會和一起編譯的 abcsat 原始碼衝突。
- 有用的只有調低最佳化等級：反覆試錯時用 `-O0`（3.9 s）。

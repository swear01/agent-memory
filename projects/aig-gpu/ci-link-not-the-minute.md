---
title: AIG CI 的暖跑分鐘不是連結器
scope: projects/aig-gpu
status: active
updated: 2026-12-15
tags: [AIG, CI, linker]
---

暖跑 CI 的 ninja 階段約 44 秒，不是 GNU ld。在與 runner docker volume 同一顆 NVMe 上，用映像內 conda g++ 16.2 對目前這棵樹重連（46 個連結產物、38 個執行檔，目的檔已經在），GNU ld 三次是 820、691、810 ms。Ubuntu LLD 21.1.8 經 `CMAKE_LINKER_TYPE=LLD` 走到 `ld.lld`，兩次是 447、393 ms。`toolchain_smoke` 通過。映像沒有預裝 lld。差距約 0.3 秒，不要為了換連結器重建 runner 映像。

量測時 main 是 `9c23a1c`。靜態庫仍走 ar，兩種連結器的連結步數相同。

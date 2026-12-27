---
title: "OpenRAM／OpenFinRAM：use_nix、dfflibmap 選到不同 flop、DEF 裡找不到 pin shape"
scope: domains/eda
status: active
updated: 2026-12-28
---

# OpenRAM／OpenFinRAM 整合的坑

- OpenRAM 原生環境需 `use_nix=False`，並先建 output directory。
- 同名 macro 可能尺寸不同，核對實際產生的 Verilog 宣告。改名或 padding 不會修 port 數或 write mask 行為。
- OpenFinRAM：Yosys 0.69+post 的 `dfflibmap` 要排除 `DFFHQx4_ASAP7_75t_R`、`DFFHQNx2_ASAP7_75t_R`、`DFFHQNx3_ASAP7_75t_R` 才得到 fixture 要求的 mapping。只有 pins 沒有 routed shapes 的 DEF 要讀 pin datatype 251（`40/251,50/251`），不是 `40/0,50/0`。散佈前確認 LICENSE。

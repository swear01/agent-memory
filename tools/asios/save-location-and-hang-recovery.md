---
title: ASIOS（Auto Snakes in Outer Space）Windows 存檔位置，與卡住時的排查
scope: tools/asios
status: active
updated: 2026-12-28
---

- 程序是 `asios.exe`（LÖVE runtime）。Steam 版存檔在 `%APPDATA%/Auto_Snakes_in_Outer_Space/save_v1.dat`，同目錄有 `steam_autocloud.vdf`。
- 沒有回應時，先複製整個存檔目錄並核對 SHA-256。還在記憶體裡的進度備份不到。
- OpenSpeedy 倍速顯示 `1.000` 時，ASIOS 仍顯示 `Speed Enabled` 和 `Injection Yes`，所以 1 倍速不代表加速掛鉤已停用。
- 關掉 ASIOS 自己的加速開關（顯示 `Speed Disabled`）後，遊戲仍沒有回應，存檔也沒更新。不能認定 OpenSpeedy 是原因；重啟後是否保住進度沒有紀錄。

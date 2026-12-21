---
title: NVIDIA 595 driver postinst 被重開截斷後的收尾與模組重載
scope: machines/hapi-fleet
project: hapi
status: active
confidence: high
created: 2026-11-19
updated: 2026-12-22
tags:
  - nvidia
  - dpkg
  - driver
  - cuda
  - reboot
---

# NVIDIA 595 driver postinst 被重開截斷

## 症狀與收尾

- Cthulhu、Valkyrie 排程重開截斷仍在跑的 driver postinst，`nvidia-compute-utils-595-server` 會停在 half-configured，本機 `nvidia-persistenced` 帳號也可能未建好。
- 回線後用 `dpkg --configure --pending` 完成 pending 和 triggers。
- 驗證：`nvidia-persistenced` 帳號與 service、dpkg audit、執行中 kernel 的 module、loaded driver，以及實際 CUDA 初始化。
- 不要只因為某個時間排程存在就認定安裝已完成。Transient timer 在重開後會消失，也可能仍指向舊 kernel。

## Mazu 模組重載（僅適用已清空 workload 的維護）

- 確認無 CUDA 或本機圖形工作後，短暫停 GDM 與 persistence。
- 正常 unload 舊模組，並載入對應執行中 kernel 的新模組。
- 保留 boot 與 SSH／編輯器程序，然後驗 HAPI 與 CUDA。

## 相關

- Ada 595 與 Zeus Pascal 580 的 modalias／Toolkit 區別見 [GPU 維護](ubuntu-gpu-maintenance-plan.md)。

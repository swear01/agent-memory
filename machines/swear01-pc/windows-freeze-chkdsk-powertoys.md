---
title: SWear01_PC 死機時的檔案系統檢查與 PowerToys 設定
scope: machine
machine: swear01-pc
status: active
created: 2026-12-21
updated: 2026-12-22
tags:
  - windows
  - chkdsk
  - smart
  - powertoys
---

# 死機時檢查檔案系統與背景工具

- 提升權限的 PowerShell 執行 `chkdsk.exe` 曾回傳 Access denied。維持系統 ACL，改用 `Repair-Volume -Scan`，再用 Chkdsk 26226 事件讀回結果，確認是非離線掃描。
- SMART 累計值要看是否持續增加，不能只根據歷史計數指認根因。
- 更新 PowerToys 後，依使用者設定保留 Awake 與 FancyZones，停用 LightSwitch。
- 查選項與實際 process，與 port 失敗是否改善分開報告。

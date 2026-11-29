---
title: swop 顯卡驅動更新後仍載入舊版
scope: machines/swop
status: active
updated: 2026-11-29
---

NVIDIA 安裝程式要求重開後，用 `nvidia-smi --query-gpu=name,driver_version --format=csv,noheader` 確認實際載入版本。如果仍是舊版，查 NVIDIA 安裝日誌的 Display.Driver 錯誤與 `%WINDIR%\INF\setupapi.dev.log` 的裝置原則檢查。

這台 RTX 3060 曾回報 `0x800F0248`。SetupAPI 指出的硬體 ID 與 `HKLM\SOFTWARE\Policies\Microsoft\Windows\DeviceInstall\Restrictions\DenyDeviceIDs` 的一筆值相符。再次遇到時，先核對當下的規則。解除鎖定會影響日後的驅動更新，須取得使用者對該變更的同意，再備份並移除相符的單一項目。

本次解除該項後，重跑已驗證 NVIDIA 簽章的 Studio 驅動安裝程式，nvidia-smi 才從 566.36 變為 621.40。

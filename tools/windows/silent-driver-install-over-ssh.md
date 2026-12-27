---
title: 經 SSH 靜默更新 Windows 驅動：NVIDIA、Intel 藍牙、AMD 晶片組、Realtek
scope: tools/windows
status: active
updated: 2026-12-28
tags: [windows, driver, nvidia, amd, realtek, pnputil, ssh]
---

# 經 SSH 靜默更新 Windows 驅動

需要系統管理員權限的 SSH。每個安裝檔先用 `Get-AuthenticodeSignature` 確認 `Valid` 且簽署者是該廠商。Windows Update 列出的驅動可能是多年前的版本，以廠商官網為準。

- **NVIDIA**：`<安裝檔> -s -noreboot -noeula -nofinish`。官方下載網址的檔名，Studio 含 `nsd-dch-whql`，Game Ready 是 `dch-whql`；先看原本是哪一種再選。
- **CUDA Toolkit 13.5**：`<安裝檔> -s -n`，實測不會動到顯示卡驅動；舊版會並存，`CUDA_PATH` 改指新版。
- **Intel 藍牙**：`<安裝檔> /quiet /norestart`。AX200 等停產型號用 Intel 專屬的最後版本，通用套件已不含它。
- **AMD 晶片組**：`/S` 回傳 2，「已安裝的程式」也出現新版本，但**裝置的驅動沒有變**（圖形介面在 SSH 下可能起不來，未證實）。套件已解壓到 `C:\AMD\Chipset_Software\Packages\IODriver`，挑符合本機硬體 ID 的 `W11x64` INF 自己裝：
  `pnputil /add-driver "<INF>" /install`
- **Realtek PCIe**：官網下載有驗證碼，要人工下載。安裝檔可用 7-Zip 解開，再用 `pnputil` 裝 `WIN11\64` 裡符合的 INF（RTL8168 系列是 `rt68cx21x64.inf`）。

**檢查：** 不要只看安裝程式的回傳值。前後都用 `Get-CimInstance Win32_PnPSignedDriver` 讀 `DriverVersion`，並用 `Get-PnpDevice -PresentOnly` 找狀態不是 `OK` 的裝置。回報需要重開機的，等使用者重開後再讀一次。

更新 Tailscale 時不要走 Tailscale 連線，改用區網位址。

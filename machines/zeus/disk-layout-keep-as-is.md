---
title: zeus 系統碟分割維持現狀，/home.bak 3.2T 是空的，擴大 / 會動到 GRUB
scope: machines/zeus
tags: [storage, partition, grub, bios, home-bak, smart]
status: active
created: 2026-12-21
updated: 2026-12-21
---

使用者 2026-12-21 決定：**先不動分割表**，也還沒做 SMART 檢查或開 scratch 目錄。沒有新的指示就不要重提或執行重切。

## 現況（2026-12-21，只讀查證）

- 只有一顆 3.6T HDD（TOSHIBA MD04ACA400），GPT + 傳統 BIOS 開機，順序是 sda1 1M BIOS boot、sda2 100G `/`、sda3 40G `/boot`（用 487M）、sda4 3.2T `/home.bak`（空的），尾端約 309G 未分配。`/home` 在 NAS。
- `/` 用 59G、剩 35G。`/tmp` 是 tmpfs，不占 `/`。可先清的是 `/var/cache/apt`（約 5G）；最可能塞滿的是 `/var/tmp` 的 EDA 暫存，見 [[machines/hapi-fleet/disk-usage-scratch-cleanup]]。
- 主機板 X10DAi，沒看到 IPMI 裝置，開不了機要到現場處理。DMI 回報 BIOS 2.0（2016-02-02），官網為 3.4；使用者記得最近更新過，但 DMI 沒有反映。

## 空間不足或硬碟出問題時

1. 先清 apt 快取與舊暫存。
2. 還不夠就把 `/var/tmp` 或 Docker／containerd 資料移到 `/home.bak`，不必改分割表。
3. SMART 有壞軌跡象就換 SSD 重裝，不要在舊碟上重切。SMART 要用 `ssh su_zeus` 查，2026-12-21 還沒查過。

## 若仍決定擴大 /

- sda3 緊貼 sda2，必須先把 `/boot` 併入 `/` 並重裝 GRUB。保留 sda3，重開確認能從 sda2 開機後，才刪 sda3、sda4 並擴大 sda2。要有人帶 live USB 在現場。重開依 [[machines/hapi-fleet/ubuntu-upgrade-recovery-runbook]] 的 `zeus-safe-reboot`。
- `/` 的結尾要在 2 TiB 以內：GRUB i386-pc 會把 LBA 截成 32 位元，開機檔落在後面就讀不到。這是 GRUB 的限制（[LP #1970236](https://bugs.launchpad.net/ubuntu/+source/grub2/+bug/1970236)，Won't Fix），更新 BIOS 不一定能解決。未在 zeus 的 GRUB 2.14 實測。

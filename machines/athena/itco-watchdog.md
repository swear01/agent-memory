---
title: Athena iTCO watchdog 載入與 systemd 接手
scope: machines/athena
machine: athena
status: investigating
confidence: medium
created: 2026-11-24
updated: 2026-12-22
tags: [watchdog, itco, systemd, freeze, athena]
---

# Athena iTCO watchdog 沒有作用時怎麼處理

- 2026-12-07 之後的開機，watchdog 其實沒有作用。
- athena 無 ACPI WDAT，Ubuntu 自動載入 iTCO 可能被 blacklist。`/etc/modules-load.d/iTCO_wdt.conf` 會被 kernel 套件的 blacklist 擋下（journal：`Module 'iTCO_wdt' is deny-listed`），不能只靠它載入。
- 現由 `athena-itco-watchdog.service` 執行 `modprobe iTCO_wdt`，並以 `/etc/sysctl.d/90-athena-hardlockup.conf` 設 `kernel.hardlockup_panic=1`。

## 較早的設定與回復

- 早先設定 `/etc/systemd/system.conf.d/watchdog.conf`，`RuntimeWatchdogSec=5min`、`RebootWatchdogSec=10min`，目的是避免 30 秒在 kdump capture kernel 不餵 watchdog 時提前 reset。同時寫的 `/etc/modules-load.d/iTCO_wdt.conf` 即上一節被擋下的檔案。
- 回復時只移除當次加入的這兩個設定，保留後續改動，並檢查 watchdog ownership。

## 每次重開後驗證

- 查 `systemctl show -p WatchdogDevice`，應為 `/dev/watchdog0`。也可用 `wdctl` 確認。
- 若空白，用 `busctl set-property org.freedesktop.systemd1 /org/freedesktop/systemd1 org.freedesktop.systemd1.Manager RuntimeWatchdogUSec t 300000000` 讓 systemd 接手。
- 未驗證：開機自動接手，以及真卡死後自動 reset。

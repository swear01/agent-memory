---
title: iTCO watchdog 模組載入了 systemd 卻沒接手，以及 kdump 時的逾時
scope: tools/systemd
status: active
updated: 2026-12-28
tags: [watchdog, itco, systemd, kdump, ubuntu]
---

`iTCO_wdt` 被 Ubuntu 的 blacklist 擋下（journal：`Module 'iTCO_wdt' is deny-listed`），改由 service 執行 `modprobe iTCO_wdt` 之後：

- `RuntimeWatchdogSec` 設在 `/etc/systemd/system.conf.d/`。啟用 kdump 時不要設太短：capture kernel 不餵 watchdog，30 秒可能在 dump 完成前就 reset。曾用 `RuntimeWatchdogSec=5min`、`RebootWatchdogSec=10min`。
- 模組比 systemd 晚載入時，讓 systemd 重新接手：

```sh
busctl set-property org.freedesktop.systemd1 /org/freedesktop/systemd1 \
  org.freedesktop.systemd1.Manager RuntimeWatchdogUSec t 300000000
```

檢查：每次重開後看 `systemctl show -p WatchdogDevice`，應為 `/dev/watchdog0`，空白就是沒接手。

限制：真正卡死後會不會自動 reset，這裡沒有實測。

---
title: "Linux 主機反覆沉默卡死：比對同型機差異、netconsole 啟動失敗、POST 停在 76"
scope: tools/observability
status: active
updated: 2026-12-28
tags: [hang, 卡死, netconsole, POST 76, BIOS, rsyslog]
---

# Linux 主機反覆沉默卡死（ping 有回應、SSH 無 banner、日誌突然中斷）

記憶體耗盡後 `systemd-journald` 掛掉也會讓日誌停更，但通常留有 OOM 紀錄，見 [shared host memory limits and sssd](../systemd/shared-host-memory-limits-and-sssd.md)。

有同型而沒卡死的機器時，逐項比對 BIOS 版本、系統碟型號與接在哪個控制器、kernel、tuned profile、SATA LPM、PCIe ASPM、`vm.dirty_ratio`。另查網卡有沒有 PCIe completion timeout，見 [nic tx offload silent corruption](../network/nic-tx-offload-silent-corruption.md)。

## netconsole

- **RHEL 系故障機：** 在 `/etc/sysconfig/netconsole` 設 `SYSLOGADDR=`、`SYSLOGPORT=`，啟用 `netconsole-service`。
- **Ubuntu 故障機：** 用一個 systemd service 載入 `netconsole` 模組，排在網路介面和位址就緒之後。改了目的端位址後，只重跑 `modprobe` 不會重讀參數，要先卸載模組再載入。
- `kernel.printk = 7 4 1 7`（放 `/etc/sysctl.d/`）讓 INFO 也送出。
- 故障機開機時收集端若沒開，netconsole 會因查不到 MAC 而啟動失敗，要 `systemctl restart netconsole`。
- 限制：網卡停止後和韌體 POST 期間的訊息收不到。沒有收到訊息不能證明核心沒有報錯。

## 復原

reset 後主機板 debug 碼停在 76（AMI：PCH/chipset 初始化）且沒畫面時，完全斷電再開；熱重開可能一直停在那裡。

私人細節：用 qmd.sh --private 搜尋「反覆卡死 netconsole」、「GPU Recovery Action」。

---
title: valkyrie GPU 重置失敗與 NVIDIA UVM 程序卡死
scope: machines/hapi-fleet
tags: [gpu, nvidia, xid, sudo, reboot, valkyrie]
status: active
created: 2026-11-12
updated: 2026-12-11
---

valkyrie 的 RTX 4090 若顯示 `GPU Recovery Action: Reset`，且 CUDA 程序同時卡在 `uvm_tracker_wait` 並有待處理的 SIGKILL，先停止派新 GPU 工作，由管理員保留故障日誌和程序堆疊。若官方單卡重置回 `Not Supported`，安排能看現場主控台、能切整機電源的維護時段。以新 boot ID、GPU `Recovery Action: None`、小型 CUDA 運算和 HAPI runner 狀態驗證復原。

2026-11-11 valkyrie（RTX 4090）上一個 CULS 實驗程式（swear01 的 `g7`）觸發 `Xid 119`（GSP RPC timeout）接著 `Xid 154`（GPU Reset Required）。之後那個 process 卡在 `nvidia_uvm` 的 `uvm_tracker_wait` 自旋，CPU 100%、狀態 `R`，campaign 的 `gpu.lock` 被它佔住超過 30 小時。

辨識：

- 查 `nvidia-smi -q` 的 `GPU Recovery Action`。2026-12-11 即使需要重置，pstate 仍回 `P0`。
- `/proc/<pid>/status` 的 `SigPnd` 顯示 SIGKILL 已送達但一直待處理；`sudo cat /proc/<pid>/stack` 停在 `uvm_*`。
- 本機核心日誌曾出現 Xid 119/154（2026-11-11）與 175/154（2026-12-11）。注意：swear01 不在 `adm`/`systemd-journal` 群組，`journalctl -k` 只會顯示自己的訊息（有 "not seeing messages from other users and the system" 提示），`dmesg` 也被 `dmesg_restrict=1` 擋住，所以用一般權限查到「0 Xid」不代表真的沒有。要看 Xid 用 `ssh su_<host>` 跑 `journalctl -k`；一般權限下可查 `nvidia-smi` 的 `GPU Recovery Action` 和 job 是否照常結束。

處理：

- 需要 root 時用 `ssh su_<host>`（見 [[machines/hapi-fleet/system-install-via-admin]]），不要因為 swear01 沒有 sudo 就停下來等使用者。
- 在 valkyrie 這類 UVM 卡住的案例中，root SIGKILL 也無法讓程序退出。2026-12-11 經 SwairM5 的 `ssh su_valkyrie` 和 `sudo -n` 確認，驅動 620.70.10 的 `nvidia-smi --gpu-reset -i 0000:01:00.0` 與 `nvidia-smi -r bus -i 0000:01:00.0` 都回 `Not Supported`。
- 重開前先看 `who` 和 `ps -eo user | sort | uniq -c`，有其他使用者的 process 就先問使用者。
- 2026-11-12 15:57 在 valkyrie 下 `sudo systemctl reboot` 後，10 分鐘以上 ping 和 SSH 都沒有回應（同網段其他主機正常）。同日 17:16 經現場人工斷電後開機，GPU 回到 `P8`、本次開機 0 個 Xid、`gpu.lock` 沒有持有者、HAPI runner 自動起來。
- 2026-12-11 先完成同步寫回再執行一次 `systemctl reboot --force`，命令回 0 後逾 10 分鐘仍讀不到新 boot ID。重開命令被接受後，仍需靠新 boot ID 判定是否完成。
- 使用者規則（2026-11-12）：自己的 job 卡住太久就主動處理，不要一直排隊等 lock。

## 2026-12-11 後續交接

- 這次在 AIG 實驗版 `rewrite` 跑 `oski` 時，核心先報 Xid 175（GPU memory subsystem timeout），接著是 Xid 154。AIG 卡在 `uvm_tracker_wait` 並持有 GPU 鎖。尚未定位到觸發錯誤的特定 kernel。新 kernel 先檢查裝置端迴圈的終止條件及 warp 同步，再以小圖跑 `memcheck`、`synccheck`，對照原版結果後逐步放大。 [NVIDIA R620 錯誤說明](https://docs.nvidia.com/deploy/gpu-operational-events/620/event-catalog.html)
- ASUS PRIME Z790-A WIFI 的 4090 插槽實測為 `PwrCtrl-`、`HotPlug-`，ACPI 的 PEG1/PEGP 無 `_PR3`，也沒有板上 BMC/IPMI 介面。Linux 列出的 `flr bus` 是重置能力。PCIe `remove/rescan` 只改變核心的裝置辨識。Wake-on-LAN 已啟用 Magic Packet，仍需事先記下正確的網卡 MAC 並在維護時段驗證關機後能喚回。 [Linux PCIe 文件](https://docs.kernel.org/PCI/sysfs-pci.html)
- 05:16 下達軟體重啟後，日誌停在關機流程。14:28 由使用者手動重開。已核對新 boot、GPU Recovery Action 為 None 及 HAPI runner 運作。關機、韌體或下一輪開機究竟卡在哪一步仍未知。

## Valkyrie 核心日誌送往 Zeus

- Valkyrie 失聯或重開卡住時，從 Zeus 讀 `ssh su_zeus 'sudo -n tail -n 100 /var/log/netconsole-valkyrie.log'`，再與 Valkyrie 的上一輪 journal 對照。Netconsole 需要來源網卡仍能送出 UDP，韌體 POST 和網卡停止後的訊息仍可能缺失。
- Valkyrie 的 `netconsole-zeus.service` 等既有區網別名就緒再載入模組，`/etc/sysctl.d/90-netconsole-zeus.conf` 讓 INFO 級核心訊息也能送出。Zeus 的 `/etc/rsyslog.d/35-netconsole-valkyrie.conf` 在固定區網位址的 UDP 6666 收件，只寫入來自 Valkyrie 固定位址的訊息。獨立日誌由 `/etc/logrotate.d/netconsole-valkyrie` 每日輪替，保留 14 份。
- 已用 Valkyrie 的 `/dev/kmsg` INFO 測試訊息驗證 Zeus 寫檔，開機啟用設定已確認。尚未實測重開後收件或故障關機最後一段的涵蓋範圍。若日後調整靜態目的端，已載入的模組不會因重跑 `modprobe` 就重讀參數。

[Linux netconsole 文件](https://docs.kernel.org/networking/netconsole.html)

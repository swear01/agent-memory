---
title: 實驗室 Ubuntu、NVIDIA 與 CUDA 分階段維護計畫
scope: machines/hapi-fleet
project: hapi
status: active
confidence: high
created: 2026-08-22
updated: 2026-12-17
tags:
  - ubuntu
  - nvidia
  - cuda
  - bios
  - maintenance
---

# Ubuntu GPU 主機維護：driver mismatch、開機和 NFS

- `nvidia-smi` 的 CUDA 欄是 driver 能力。另看 `nvcc --version`、實際 Toolkit symlink 和專案 smoke。Zeus GTX 1080 Ti 是 Pascal `sm_61`，留 NVIDIA 580 和 CUDA 12.9。595 的 modalias 缺 PCI ID `10de:1B06`；Ada 主機 2026-12-01 起預設 CUDA 13.5（見下方）。Zeus 的 CUDA 12.9.1 是 runfile 安裝，Ubuntu 26.04 不在該 Toolkit 當時驗證矩陣，使用者接受這個例外。不要順便更新 Zeus BIOS。見 [Zeus Toolkit](../zeus/cuda-toolkit-system-install.md)。
- 硬體型號以目標機列舉和 PCI ID 核對。Driver 尚待重開或 `nvidia-smi` 失敗時保留 live CUDA／loaded version 為待查，不從另一機或已安裝套件補值。[先前型號與待重開誤填情境](https://github.com/swear01/agent-memory/blob/f4e2dfbea776667f5b468d76c07353fb4e0977a4/machines/hapi-fleet/reported-hardware-pending-driver.md)
- Codex 受限沙箱若看不到 `/dev/nvidia*`，`nvidia-smi` 可能顯示無法與 driver 通訊，即使 `nvcc` 能編譯。先用同一台主機核准的沙箱外唯讀 `nvidia-smi --query-gpu=name,driver_version --format=csv,noheader` 核對，再從同一執行環境跑 CUDA smoke 或 Compute Sanitizer。Athena 的 RTX 4090、driver 595.91.07 與 CUDA 13.5.37 已驗證。
- 若 `Driver/library version mismatch`，比對 loaded `/proc/driver/nvidia/version`、當前及預定 kernel 的 on-disk modinfo、userspace NVML/libcuda symlink、APT/DKMS 和 journal。未重開的舊模組可能與新 library 不合。Mazu 使用 Ubuntu 預編譯 `linux-modules-nvidia-*`，空 DKMS 清單不證明沒裝。Firmware package 版本也不證明 active driver。
- 先下載，核對維護窗口和工作負載，再靠近核准重開時安裝，縮短新 library 與舊模組並存時間。逐台保留已知可開 kernel 和本機管理入口。重開後驗 boot ID、loaded/on-disk driver、`nvidia-smi`、GPU smoke、SSH／NIS／NFS／HAPI／Docker。遠端無回覆不等於主機停機。Athena 復發時停止擴大變更，見 [近期 freeze](../athena/recurring-freeze-2026-11.md)。
- 該五台依使用者決定停 APT 自動更新。查 `APT::Periodic::Update-Package-Lists`、`Unattended-Upgrade` 均 0，兩個 apt-daily timers disabled/inactive。2026-11-18 使用者解除四台 Snap refresh hold；Zeus 沒有 Snap。APT 與 Snap 狀態分開核對。設定不適用 Oracle/Mac/Windows/NAS，也不阻止人工更新。原檔在各台 `/var/backups/disable-auto-updates-20260915-*`。

## 開機被 NFS 卡住

- 若 `snapd.apparmor.service` Starting 不結束，查 journal 是否觸發 `apps.automount`，及 `/etc/environment` 的 PATH 是否含 `/apps/bin`。NFS 等 network-online，Snap 在 sysinit 前，網路在 sysinit 後，形成等待環。早期 service PATH 只用本機，登入由 `/etc/profile.d/zz-dvlab-apps-path.sh` 加共享入口，batch SSH 明確 source 選版。Recovery 若暫時 mask Snap AppArmor，修後 unmask 並查 journal。保留實際 AppArmor 保護，Snap refresh hold 不等同停用保護。
- Athena/Mazu 曾以正常 reboot 驗證 PATH 修正。五台已修；Valkyrie/Cthulhu 當時在線部署且查 service，未同批重開；Zeus 無 Snap，網路查 systemd-networkd。相同 Docker tag 與不同 image ID 都不足以判斷內容，另看 RootFS layers 與 entrypoint。
- Mazu 的 fstab `/home` 保留原 export，`autofs.service` 不再管理。2026-10-22 已依 [開機卡住證據](../mazu/home-automount-boot-hang-2026-10-22.md) 移除 `/home` 的 `x-systemd.automount`，保留 `_netdev,nofail`；`/apps` 的 automount 維持。各機掛載選項仍不同。切換先以暫存 mount 對 device/inode/UID/GID，備份 fstab/auto maps，確認使用者 work 的停止授權，從本機 disk 執行正常卸載。Lazy/force unmount 可能遺留失效 cwd。用 `findmnt -rn -t nfs4 -T <home-user> -o SOURCE`，避免同時讀到 autofs 層而誤判。失敗還原原設定；成功由使用者實測 write/read/fsync，確認 NIS、SSH、GPU、Docker、Hub/Tunnel/Runner。
- Recovery 的 `sulogin` 密碼／Enter 提示可由 root 密碼狀態造成。先用 `passwd -S root` 核對，不輸出 hash。Valkyrie 曾有 root 密碼，後依授權鎖定並驗 sudo／隔離 PTY。提示不同無法單獨證明 boot mode 不同。另見 [升級復原與 NIS](ubuntu-upgrade-recovery-runbook.md)。

- 2026-11-19 Ada 四主機部署 R595 並採 Canonical 預編核心模組；換系列前用 `apt-cache show nvidia-driver-<ver>-server` 的 Modaliases 對照 `lspci -nn -d 10de:`。不要只排固定 reboot 時間，先確認 dpkg 無 pending 且已裝對應 kernel 模組。Cthulhu/Valkyrie 曾在排程重開時仍跑 postinst，修復見 [安裝收尾](firmware-notifier-snap-maintenance-20261118.md#2026-11-19-nvidia-安裝收尾)。

[整理前的完整證據與逐批紀錄](https://github.com/swear01/agent-memory/blob/54da0f0adfdb3dacb3bca59a729b12975d44ec9b/machines/hapi-fleet/ubuntu-gpu-maintenance-plan.md)
- 2026-12-01 Ada 四主機以 NVIDIA ubuntu2604 repo 只裝 `cuda-toolkit-13-5`（`--no-install-recommends`，模擬確認不拉 driver、免重開），alternatives 自動把 `/usr/local/cuda` 指到 13.5，`cuda-13.3` 保留作回退。Driver 仍是 595.91.07（CUDA 13.2），靠 minor-version 相容；`sm_89` cubin static／shared cudart smoke 四台皆過，但 13.5 PTX 的執行期 JIT 需更新 driver（repo 已有 620.x，需重開）。高負載主機上 apt 跑很久時 SSH 可能被 reset，apt 會繼續跑；用 `pgrep apt-get` 等它結束再 `dpkg --audit`，不要中途重跑。
- 2026-12-01 使用者決定 Ada 四主機改用 driver 620：Canonical 只到 615（CUDA 13.4；`cuda-compat-13-5` 對應 620），620 只有 NVIDIA repo 的 `nvidia-open`（DKMS），要拿掉 `/etc/apt/preferences.d/cuda-toolkit-only`。開 Secure Boot 的主機（當時只有 Mazu，`/var/lib/shim-signed/mok/MOK.der` 未登錄）DKMS 模組會被拒載，需現場 MOK 登錄或關 SB；使用者選擇關 Mazu SB。排程為各機 `nvidia620-upgrade.timer`（2026-12-06 06:00）＋`/usr/local/sbin/nvidia620-upgrade.sh`，SB 開／GPU 忙／dpkg 不乾淨時跳過，失敗回退 595 不重開，結果在 `/var/lib/nvidia620-upgrade/`。回退清單用 `dpkg-query` 萬用字元時要篩 `db:Status-Abbrev` 為 `ii`，否則 `un` 條目讓 apt 報 `Version '' ... not found`。
- 2026-12-06 四台 `nvidia620-upgrade.sh` 都在 06:00:00 以 `SKIP apt-running` 結束，沒動套件也沒重開。守門的 `pgrep '^(apt-get|apt|dpkg|unattended-upgr)$'` 永遠命中常駐的 `unattended-upgrade-shutdown --wait-for-signal`（comm 截斷成 `unattended-upgr`）。判斷 apt/dpkg 忙碌要測它們實際用的 fcntl 鎖：`python3 -c 'import fcntl,sys; fcntl.lockf(open(sys.argv[1],"a"), fcntl.LOCK_EX|fcntl.LOCK_NB)' /var/lib/dpkg/lock-frontend`（及 `/var/lib/dpkg/lock`）；`flock(1)` 是另一種鎖，看不到 apt 持有的鎖，不能用。apt 指令另加 `-o DPkg::Lock::Timeout=600` 吸收競態。
- 無人值守的重開維護腳本：守門條件不過只跳過這一輪（不寫終態），timer 在窗口內每 15 分鐘重試（`OnCalendar=<date> 05..07:00/15 Asia/Taipei`，用 `systemd-analyze calendar` 驗）；只有真的嘗試（重開／FAIL 回退）才寫終態。提供 `--check` 模式一次列出所有擋住的原因並用 `apt-get -s -o Dir::Etc::PreferencesParts=<空目錄>` 模擬實際安裝；排程前在每台跑 `--check`，並人為佔住 dpkg 鎖確認會 BLOCKED。2026-12-06 依此改寫並改排 2026-12-07 05:00–07:45，四台 `--check` 皆 READY。
- 2026-12-07 起 Ada 四主機（athena、cthulhu、valkyrie、mazu）改用 NVIDIA repo `nvidia-open=620.70.10-1ubuntu1` DKMS open module，不再用 Canonical 預編 `linux-modules-nvidia-*`；`/etc/apt/preferences.d/cuda-toolkit-only` 已移除（備份在各機 `/var/lib/nvidia620-upgrade/`）。新 kernel 要等 DKMS 編完才能重開（`dkms status` 核對）；Secure Boot 主機需登錄 MOK 或關閉（四台目前皆 disabled）。05:00 第一輪即過守門，重開後 loaded 620.70.10、`cudaDriverGetVersion` 13050、`sm_89` static／shared smoke 皆過。安裝後重開前 `nvidia-smi` 必然 `Driver/library version mismatch`，屬預期。四台同時重開時 hub（mazu）先下線，其他機重開前的第二次 `hapi-reboot-resume snapshot` 會 hub unreachable 而略過（沿用 05:00 的 snapshot）；要完整 snapshot 就讓 hub 主機最後重開。

## Nsight Compute 單一帳號授權

2026-12-17 在 athena、valkyrie、cthulhu、mazu（620.70.10）啟用 `/etc/systemd/system/nvidia-profiler-swear01.service`。遇到 `ERR_NVGPUCTRPERM` 或手動重載驅動後，用 su_ 管理入口執行 `sudo systemctl start nvidia-profiler-swear01.service`。服務檢查 swear01 的 UID 1058，動態取得 profiler-device minor，設定 DeviceFileModify 為 0 並給該 UID 讀取 ACL。保留 RmProfilingAdminOnly=1。四台已用一般帳號 ncu 實測 SM throughput、DRAM bytes/s 和 long scoreboard stall，重跑服務後 ACL 保留，尚未重開機驗證。Zeus 驅動 580 沒有此節點，維持原設定。見 [NVIDIA R610+ 權限說明](https://developer.nvidia.com/nvidia-development-tools-solutions-err_nvgpuctrperm-permission-issue-performance-counters)。

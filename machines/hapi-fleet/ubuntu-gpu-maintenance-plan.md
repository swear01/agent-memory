---
title: 實驗室 Ubuntu、NVIDIA 與 CUDA 分階段維護計畫
scope: machines/hapi-fleet
project: hapi
status: active
confidence: high
created: 2026-08-22
updated: 2026-12-27
tags:
  - ubuntu
  - nvidia
  - cuda
  - bios
  - maintenance
---

# Ubuntu GPU 主機維護：driver mismatch、開機和 NFS

## 版本核對

- `nvidia-smi` 的 CUDA 欄只代表 driver 能力。另看 `nvcc --version`、實際 Toolkit symlink 和專案 smoke。
- Zeus 是 GTX 1080 Ti（Pascal `sm_61`），留在 NVIDIA 580 和 CUDA 12.9。Zeus 的 CUDA 12.9.1 是 runfile 安裝，Ubuntu 26.04 不在該 Toolkit 當時的驗證矩陣內，使用者接受這個例外。595 的 modalias 缺 PCI ID `10de:1B06`。不要順便更新 Zeus BIOS。見 [Zeus Toolkit](../zeus/cuda-toolkit-system-install.md)。
- Ada 主機預設 CUDA 13.5，見下方 2026-12 段落。
- 硬體型號以目標機列舉和 PCI ID 核對。Driver 尚待重開或 `nvidia-smi` 失敗時，保留 live CUDA／loaded version 為待查，不從另一機或已安裝套件補值。
- Codex 受限沙箱若看不到 `/dev/nvidia*`，`nvidia-smi` 可能顯示無法與 driver 通訊，即使 `nvcc` 能編譯。先用同一台主機核准的沙箱外唯讀 `nvidia-smi --query-gpu=name,driver_version --format=csv,noheader` 核對，再從同一執行環境跑 CUDA smoke 或 Compute Sanitizer。
- Athena 的 RTX 4090 在 driver 595.91.07 與 CUDA 13.5.37 下已驗證。

## Driver/library version mismatch

- 若出現 `Driver/library version mismatch`，比對 loaded `/proc/driver/nvidia/version`、當前及預定 kernel 的 on-disk modinfo、userspace NVML/libcuda symlink、APT/DKMS 和 journal。未重開的舊模組可能與新 library 不合。
- Zeus 使用 Ubuntu 預編譯 `linux-modules-nvidia-*`，空 DKMS 清單不證明沒裝。新 kernel 的預編模組可能要求更新的 driver，而該 driver 沒有現役 kernel 的模組。先裝會讓 GPU 停用到重開，所以只先下載，重開前才一起安裝。Firmware package 版本也不證明 active driver。
- 2026-12-07 起 Ada 四主機改用 NVIDIA repo 的 DKMS 版（見下）。安裝後重開前 `nvidia-smi` 必然 `Driver/library version mismatch`，屬預期。新 kernel 要等 DKMS 編完才能重開，用 `dkms status` 核對。

## 維護與重開

- 先下載，核對維護窗口和工作負載，再靠近核准的重開時間安裝，縮短新 library 與舊模組並存的時間。
- 逐台保留已知可開的 kernel 和本機管理入口。
- 重開後驗 boot ID、loaded/on-disk driver、`nvidia-smi`、GPU smoke、SSH／NIS／NFS／HAPI／Docker。遠端無回覆不等於主機停機。
- Athena 復發時停止擴大變更，見 [近期 freeze](../athena/recurring-freeze-2026-11.md)。
- 五台依使用者決定停用 APT 自動更新。檢查 `APT::Periodic::Update-Package-Lists` 和 `Unattended-Upgrade` 均為 0，兩個 apt-daily timers disabled/inactive。APT 與 Snap 狀態分開核對：使用者 2026-11-18 解除四台的 Snap refresh hold，Zeus 沒有 Snap。設定不適用 Oracle/Mac/Windows/NAS，也不阻止人工更新。原檔在各台 `/var/backups/disable-auto-updates-20260915-*`。
- 2026-11-19 Ada 四主機部署 R595 並採 Canonical 預編核心模組。換系列前用 `apt-cache show nvidia-driver-<ver>-server` 的 Modaliases 對照 `lspci -nn -d 10de:`。不要只排固定 reboot 時間，先確認 dpkg 無 pending 且已裝對應 kernel 模組。Cthulhu/Valkyrie 曾在排程重開時仍跑 postinst，修復見 [安裝收尾](firmware-notifier-snap-maintenance-20261118.md#2026-11-19-nvidia-安裝收尾)。

## 2026-12 Ada 主機：CUDA 13.5 與 driver 620

- 只裝 Toolkit 時，用 NVIDIA ubuntu2604 repo 裝 `cuda-toolkit-13-5`，加 `--no-install-recommends`，這樣不會拉 driver、也不需重開。alternatives 會把 `/usr/local/cuda` 指到 13.5，`cuda-13.3` 保留作回退。
- 13.5 的 PTX 在執行期需要 JIT，需更新 driver（repo 有 620.x，需重開）。`sm_89` cubin 的 static／shared cudart smoke 四台皆過。
- 高負載主機上 apt 跑很久時 SSH 可能被 reset，但 apt 會繼續跑。用 `pgrep apt-get` 等它結束，再 `dpkg --audit`，不要中途重跑。
- 使用者決定 Ada 四主機改用 driver 620。Canonical 只到 615（CUDA 13.4；`cuda-compat-13-5` 對應 620），620 只有 NVIDIA repo 的 `nvidia-open`（DKMS）。要拿掉 `/etc/apt/preferences.d/cuda-toolkit-only`，備份在各機 `/var/lib/nvidia620-upgrade/`。
- Secure Boot 主機的 DKMS 模組會被拒載。若 `/var/lib/shim-signed/mok/MOK.der` 未登錄，需現場 MOK 登錄或關閉 SB。12/01 時只有 Mazu 開著 SB，使用者選擇關閉。
- 排程為各機 `nvidia620-upgrade.timer`（2026-12-06 06:00）加 `/usr/local/sbin/nvidia620-upgrade.sh`。SB 開、GPU 忙或 dpkg 不乾淨時跳過；失敗則回退 595 不重開。結果在 `/var/lib/nvidia620-upgrade/`。
- 用 `dpkg-query` 萬用字元列回退清單時，要篩 `db:Status-Abbrev` 為 `ii`。否則 `un` 條目會讓 apt 報 `Version '' ... not found`。
- 2026-12-07 起 Ada 四主機（athena、cthulhu、valkyrie、mazu）改用 `nvidia-open=620.70.10-1ubuntu1` DKMS open module，不再用 Canonical 預編的 `linux-modules-nvidia-*`。Secure Boot 主機需登錄 MOK 或關閉，四台目前皆 disabled。
- 四台同時重開時，hub（mazu）先下線。其他機重開前的第二次 `hapi-reboot-resume snapshot` 會因 hub unreachable 而略過，沿用 05:00 的 snapshot。要完整 snapshot，就讓 hub 主機最後重開。

## 無人值守的重開腳本

- 守門的 `pgrep '^(apt-get|apt|dpkg|unattended-upgr)$'` 永遠命中常駐的 `unattended-upgrade-shutdown --wait-for-signal`（comm 截斷成 `unattended-upgr`）。不要用它判斷 apt/dpkg 是否忙碌。
- 判斷忙碌要測它們實際用的 fcntl 鎖：`python3 -c 'import fcntl,sys; fcntl.lockf(open(sys.argv[1],"a"), fcntl.LOCK_EX|fcntl.LOCK_NB)' /var/lib/dpkg/lock-frontend`（及 `/var/lib/dpkg/lock`）。`flock(1)` 是另一種鎖，看不到 apt 持有的鎖，不能用。
- apt 指令另加 `-o DPkg::Lock::Timeout=600` 吸收競態。
- 守門條件不過只跳過這一輪，不寫終態。timer 在窗口內每 15 分鐘重試（`OnCalendar=<date> 05..07:00/15 Asia/Taipei`，用 `systemd-analyze calendar` 驗）。只有真的嘗試（重開或 FAIL 回退）才寫終態。
- `--check` 模式一次列出所有擋住的原因，並用 `apt-get -s -o Dir::Etc::PreferencesParts=<空目錄>` 模擬實際安裝。排程前在每台跑 `--check`，並人為佔住 dpkg 鎖，確認會 BLOCKED。

## 開機被 NFS 卡住

- 若 `snapd.apparmor.service` Starting 不結束，查 journal 是否觸發 `apps.automount`，以及 `/etc/environment` 的 PATH 是否含 `/apps/bin`。NFS 等 network-online，Snap 在 sysinit 前，網路在 sysinit 後，形成等待環。
- 早期 service PATH 只用本機。登入由 `/etc/profile.d/zz-dvlab-apps-path.sh` 加入共享入口，batch SSH 明確 source 選版。
- Recovery 若暫時 mask Snap AppArmor，修後要 unmask 並查 journal。保留實際的 AppArmor 保護；Snap refresh hold 不等同停用保護。
- 五台已修。Valkyrie/Cthulhu 當時在線部署且查 service，未同批重開。Zeus 無 Snap，網路查 systemd-networkd。
- 相同 Docker tag 與不同 image ID 都不足以判斷內容，另看 RootFS layers 與 entrypoint。
- Mazu 的 fstab `/home` 保留原 export，`autofs.service` 不再管理。`/home` 已移除 `x-systemd.automount`，保留 `_netdev,nofail`，詳見 [開機卡住證據](../mazu/home-automount-boot-hang-2026-10-22.md)。`/apps` 的 automount 維持。各機掛載選項仍不同。
- 切換 `/home` 掛載時：先以暫存 mount 比對 device/inode/UID/GID；備份 fstab/auto maps；確認使用者 work 的停止授權；從本機 disk 執行正常卸載。Lazy/force unmount 可能遺留失效的 cwd。用 `findmnt -rn -t nfs4 -T <home-user> -o SOURCE` 查，避免同時讀到 autofs 層而誤判。失敗則還原原設定；成功後由使用者實測 write/read/fsync，並確認 NIS、SSH、GPU、Docker、Hub/Tunnel/Runner。
- Recovery 的 `sulogin` 密碼／Enter 提示可由 root 密碼狀態造成。先用 `passwd -S root` 核對，不輸出 hash。Valkyrie 曾有 root 密碼，後依授權鎖定並驗 sudo／隔離 PTY。提示不同無法單獨證明 boot mode 不同。另見 [升級復原](ubuntu-upgrade-recovery-runbook.md)。

## Nsight Compute 權限

- 單一帳號的 Nsight Compute 授權另見 [Nsight Compute 單一帳號授權](nsight-compute-profiler-access.md)。
